using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;

public partial class GuardiaFC
{
    static readonly float[] HorasRecorrido={11.5f,17.45f,22.3f};
    float horaRecorrido, relojCeleste;
    int faseRecorrido, modoClima;
    MeteorologiaFC climaRegional, climaActual, climaMeta;
    bool linternaActiva, climaEnLinea;
    Material materialLluvia;
    Mesh mallaLluvia;
    Transform precipitacion;

    void IniciarAmbiente(Vector2 coordenadas)
    {
        horaRecorrido=HorasRecorrido[0];
        faseRecorrido=modoClima=0;
        linternaActiva=false;climaEnLinea=false;
        climaRegional=MeteorologiaFC.Regional(habitat.region,habitat.semilla);
        climaActual=climaMeta=climaRegional;
        ActualizarAmbiente(0,false);
        if(misionGuiada==null)StartCoroutine(ConsultarClima(coordenadas,habitat));
    }

    [Serializable] sealed class ConsultaMeteo { public DatosMeteo current; }
    [Serializable] sealed class DatosMeteo
    {
        public string time;
        public float temperature_2m,relative_humidity_2m,precipitation,cloud_cover,wind_speed_10m,wind_direction_10m;
    }

    IEnumerator ConsultarClima(Vector2 coordenadas,PaisajeFC destino)
    {
        string url=FormattableString.Invariant($"https://api.open-meteo.com/v1/forecast?latitude={coordenadas.y:F4}&longitude={coordenadas.x:F4}&current=temperature_2m,relative_humidity_2m,precipitation,cloud_cover,wind_speed_10m,wind_direction_10m&wind_speed_unit=ms");
        using var req=UnityWebRequest.Get(url);
        req.timeout=7;
        yield return req.SendWebRequest();
        if(!destino||habitat!=destino||req.result!=UnityWebRequest.Result.Success||!LeerMeteo(req.downloadHandler.text,out var clima))yield break;
        climaRegional=clima;climaEnLinea=true;
        if(modoClima==0)climaMeta=clima;
    }

    static bool LeerMeteo(string json,out MeteorologiaFC clima)
    {
        clima=default;
        DatosMeteo d;
        try { d=JsonUtility.FromJson<ConsultaMeteo>(json)?.current; }
        catch(ArgumentException){return false;}
        if(d==null||string.IsNullOrEmpty(d.time)||d.relative_humidity_2m<0||d.relative_humidity_2m>100)return false;
        clima=new MeteorologiaFC {
            Temperatura=d.temperature_2m,Humedad=Mathf.Clamp01(d.relative_humidity_2m*.01f),
            Nubes=Mathf.Clamp01(d.cloud_cover*.01f),Lluvia=Mathf.Clamp01(d.precipitation*1.9f),
            Viento=MeteorologiaFC.VectorViento(d.wind_direction_10m,Mathf.Clamp(d.wind_speed_10m,0,27)),
            Etiqueta="Open-Meteo"
        };
        return true;
    }

    void SiguienteHora()
    {
        faseRecorrido=(faseRecorrido+1)%HorasRecorrido.Length;
        horaRecorrido=HorasRecorrido[faseRecorrido];
        linternaActiva=faseRecorrido==2;
    }

    void SiguienteClima()
    {
        modoClima=(modoClima+1)%4;
        climaMeta=modoClima==0?climaRegional:MeteorologiaFC.TiempoDePractica(modoClima);
    }

    void MandosAmbiente(Keyboard teclado)
    {
        if(teclado.tKey.wasPressedThisFrame)SiguienteHora();
        if(teclado.cKey.wasPressedThisFrame)SiguienteClima();
        if(teclado.fKey.wasPressedThisFrame)linternaActiva=!linternaActiva;
    }

    string TextoAmbiente()
    {
        int h=(int)horaRecorrido,m=(int)((horaRecorrido-h)*60);
        string viento="calma";
        if(climaActual.Viento.sqrMagnitude>.16f)
        {
            string[] rumbo={"N","NE","E","SE","S","SO","O","NO"};
            int sector=Mathf.RoundToInt(Mathf.Atan2(climaActual.Viento.x,climaActual.Viento.y)*Mathf.Rad2Deg/45+8)%8;
            viento=$"{climaActual.Viento.magnitude:F1} m/s hacia {rumbo[sector]}";
        }
        string tiempo=modoClima==0?(climaEnLinea?"Open-Meteo":"regional simulado"):climaActual.Etiqueta;
        return $"{h:00}:{m:00} · {tiempo} · {climaActual.Temperatura:F0} °C · humedad {climaActual.Humedad:P0} · viento {viento}";
    }

    void ActualizarAmbiente(float delta,bool vr)
    {
        if(!habitat)return;
        float antes=horaRecorrido;
        horaRecorrido=Mathf.Repeat(horaRecorrido+delta*.037f,24);
        if(antes<19.5f&&horaRecorrido>=19.5f)linternaActiva=true;
        if(antes<6&&horaRecorrido>=6)linternaActiva=false;
        climaActual=MeteorologiaFC.Mezclar(climaActual,climaMeta,1-Mathf.Exp(-delta*.66f));
        var p=sala.puesto.position-habitat.transform.position;
        // El ejercicio guiado da tiempo para leer y recorrer la ruta.
        float ritmoFuego=misionGuiada==null?1:habitat.SolicitudAerea||habitat.TramosCavados>0?.62f:.36f;
        habitat.SimularFuego(delta*ritmoFuego,climaActual,new Vector2(p.x,p.z));
        habitat.ActualizarApoyo(delta,new Vector2(p.x,p.z));
        ActualizarCondiciones(delta,p);
        relojCeleste-=delta;
        if(relojCeleste<=0||delta==0){AjustarCielo();relojCeleste=.12f;}
        ActualizarLluvia();
        AplicarLinterna(vr);
    }

    void AplicarLinterna(bool vr)
    {
        var visor=sala.vista.transform;
        Transform origen=vr&&manoDerecha!=null&&manoDerecha.raiz.gameObject.activeSelf?manoDerecha.raiz:visor;
        Vector3 pos=origen.position+(origen==visor?visor.right*.20f-visor.up*.16f:origen.forward*.17f);
        Vector3 dir=origen.forward;
        bool luz=linternaActiva&&habitat;
        biomaMat.SetVector("_Linterna",new Vector4(pos.x,pos.y,pos.z,luz?1:0));
        biomaMat.SetVector("_DireccionLinterna",new Vector4(dir.x,dir.y,dir.z,luz?1:0));
        if(manoDerecha?.linterna!=null)manoDerecha.linterna.SetActive(luz);
    }

    void ActualizarLluvia()
    {
        bool mostrar=climaActual.Lluvia>.035f&&!habitat.BajoTecho(sala.puesto.position-habitat.transform.position);
        if(mostrar&&!precipitacion)CrearLluvia();
        if(!precipitacion)return;
        precipitacion.gameObject.SetActive(mostrar);
        if(!mostrar)return;
        precipitacion.position=sala.vista.transform.position;
        materialLluvia.SetVector("_TiempoLluvia",new Vector4(climaActual.Viento.x,climaActual.Viento.y,climaActual.Lluvia,0));
    }

    void CrearLluvia()
    {
        var shader=Resources.Load<Shader>("LluviaFC");
        if(!shader)return;
        const int gotas=430;
        var posiciones=new Vector3[gotas*4];var uv=new Vector2[posiciones.Length];var indices=new int[gotas*6];
        var azar=new System.Random(49);
        for(int i=0;i<gotas;i++)
        {
            Vector3 p=new Vector3((float)azar.NextDouble()*24-12,(float)azar.NextDouble()*13,(float)azar.NextDouble()*24-12);
            int v=i*4,j=i*6;
            for(int a=0;a<4;a++){posiciones[v+a]=p;uv[v+a]=new Vector2(a%2,a/2);}
            indices[j]=v;indices[j+1]=v+2;indices[j+2]=v+1;indices[j+3]=v+1;indices[j+4]=v+2;indices[j+5]=v+3;
        }
        precipitacion=Nodo("Lluvia del sector",transform);
        mallaLluvia=new Mesh{name="Gotas movidas por el viento",vertices=posiciones,uv=uv,triangles=indices};
        mallaLluvia.bounds=new Bounds(Vector3.zero,Vector3.one*40);
        precipitacion.gameObject.AddComponent<MeshFilter>().sharedMesh=mallaLluvia;
        materialLluvia=new Material(shader);
        precipitacion.gameObject.AddComponent<MeshRenderer>().sharedMaterial=materialLluvia;
    }

    void OcultarAmbiente()
    {
        if(precipitacion)precipitacion.gameObject.SetActive(false);
        if(manoDerecha?.linterna!=null)manoDerecha.linterna.SetActive(false);
        biomaMat.SetFloat("_MapaIncendio",0);
        biomaMat.SetTexture("_Incendio",null);
    }
}

using System;
using System.Collections;
using UnityEngine;

public partial class GuardiaFC
{
    readonly Vector2[] referenciasRegion =
    {
        Vector2.zero,new Vector2(-80.44f,-1.19f),new Vector2(-78.60f,-.57f),
        new Vector2(-77.79f,-1.53f),new Vector2(-90.31f,-.747f)
    };
    DeteccionFC focoDelTerreno;
    RelieveLocalFC relieveDelTerreno;
    int varianteTerreno;
    int peticionTerreno;
    bool cargandoTerreno;
    string mensajeTerreno="";
    public string FuenteTerreno => relieveDelTerreno?.Fuente ?? "";

    void AbrirTerreno(int nivel,bool nueva,DeteccionFC foco=null)
    {
        if(habitat && nueva && relieveDelTerreno!=null)
        {
            varianteTerreno++;
            ConstruirTerreno(nivel,focoDelTerreno,relieveDelTerreno);
            return;
        }
        varianteTerreno=nueva?UnityEngine.Random.Range(1,1000000):0;
        int numero=++peticionTerreno;
        CancelarAvisoTerreno();
        var coordenadas=foco!=null?new Vector2(foco.longitude,foco.latitude):referenciasRegion[nivel];
        string clave=foco!=null?foco.id:"region-"+nivel;
        var demLocal=RelieveLocalFC.Empaquetado(clave);
        if(demLocal!=null)
        {
            ConstruirTerreno(nivel,foco,demLocal);
            return;
        }
        cargandoTerreno=true;
        mensajeTerreno="Cargando relieve del punto…";
        sala.lectura.gameObject.SetActive(true);
        sala.lectura.text=mensajeTerreno;
        StartCoroutine(CargarTerreno(nivel,foco,coordenadas,numero));
    }

    IEnumerator CargarTerreno(int nivel,DeteccionFC foco,Vector2 coordenadas,int numero)
    {
        RelieveLocalFC resultado=null;
        yield return RelieveLocalFC.Obtener(coordenadas.x,coordenadas.y,r=>resultado=r);
        if(numero!=peticionTerreno)yield break;
        CancelarAvisoTerreno();
        if(resultado==null)
            resultado=RelieveLocalFC.DelAtlas(coordenadas.x,coordenadas.y,dem[coordenadas.x< -85?1:0]);
        ConstruirTerreno(nivel,foco,resultado);
    }

    void CancelarAvisoTerreno()
    {
        if(cargandoTerreno)
        {
            sala.lectura.gameObject.SetActive(consultaAbierta);
            sala.lectura.text=seleccion==null?nombres[region]:detalle;
        }
        cargandoTerreno=false;
        mensajeTerreno="";
    }

    static int SemillaTerreno(int nivel,DeteccionFC foco,int variante)
    {
        string origen=foco!=null?FormattableString.Invariant($"{foco.id}:{foco.latitude:R}:{foco.longitude:R}"):"region-"+nivel;
        uint estado=2166136261;
        unchecked
        {
            foreach(char c in origen) estado=(estado^c)*16777619;
            estado=(estado^(uint)variante)*16777619;
        }
        return (int)(estado&0x7fffffff);
    }

    void ConstruirTerreno(int nivel,DeteccionFC foco,RelieveLocalFC datos)
        =>ConstruirEscenario(nivel,foco,datos,false);

    void ConstruirEscenario(int nivel,DeteccionFC foco,RelieveLocalFC datos,bool guiada)
    {
        if(habitat)
        {
            habitat.gameObject.SetActive(false);
            Destroy(habitat.gameObject);
            AplicarCielo(nivel);
        }
        else PrepararRecorrido(nivel);
        focoDelTerreno=foco;
        relieveDelTerreno=datos;
        habitat=new GameObject(guiada?"Misión · "+MisionGuiadaFC.Titulos[nivel]:"Entrenamiento "+nombres[nivel]).AddComponent<PaisajeFC>();
        habitat.transform.position=new Vector3(4000,0,4000);
        habitat.ConfigurarAudioFuego(sonidoFuego);
        habitat.Crear(nivel,SemillaTerreno(nivel,foco,varianteTerreno),biomaMat,datos,foco!=null,coordenadasFoco);
        Vector2? coordenadasFoco=foco!=null?new Vector2(foco.longitude,foco.latitude):null;
        Vector2 inicio=habitat.Inicio;
        sala.puesto.position=habitat.transform.position+new Vector3(inicio.x,habitat.Piso(inicio.x,inicio.y),inicio.y);
        yaw=habitat.RumboPanorama??habitat.OrientacionEntrada;
        if(guiada&&habitat.TieneBase)
        {
            Vector2 rumbo=habitat.PlanoDeBase-inicio;
            if(rumbo.sqrMagnitude>.2f)yaw=Mathf.Atan2(rumbo.x,rumbo.y)*Mathf.Rad2Deg;
        }
        sala.puesto.rotation=Quaternion.Euler(0,yaw,0);
        pitch=0;fasePasos=0;intensidadPasos=0;
        sala.vista.transform.localRotation=Quaternion.identity;
        sala.vista.clearFlags=CameraClearFlags.Skybox;
        sala.vista.farClipPlane=habitat.TienePanorama?PaisajeFC.RadioPanorama+1000:1500;
        sala.vista.backgroundColor=RenderSettings.fogColor;
        IniciarEjercicio();
        PrepararMisionGuiada(guiada);
        ModoLibre(true);ActualizarFichaVR();
        IniciarAmbiente(coordenadasFoco??referenciasRegion[nivel]);
    }
}


using System.Collections.Generic;
using UnityEngine;

public partial class PaisajeFC
{
    PropagacionFC propagacion;
    Texture2D mapaFuego, quemado;
    Color32[] pixelesFuego, pixelesQuemado;
    float relojFuego;
    float relojFrente;
    bool frenteSucio;
    const int LadoFrente=PropagacionFC.Lado*2+1;
    readonly List<(int indice,float prioridad)> llamasVisibles=new List<(int,float)>();
    public Texture2D MapaFuego=>mapaFuego;
    public int SectoresArdiendo=>propagacion?.Activas??0;
    public int SectoresAfectados=>propagacion?.Afectadas??0;

    void PrepararPropagacion(Material paisaje)
    {
        paisaje.SetFloat("_MapaIncendio",0);
        paisaje.SetTexture("_Incendio",null);
        if(formasFuego==null)return;
        propagacion=new PropagacionFC(claroFuego,p=>Piso(p.x,p.y),Combustible);
        const int n=PropagacionFC.Lado;
        pixelesFuego=new Color32[LadoFrente*LadoFrente];
        pixelesQuemado=new Color32[n*n];
        mapaFuego=new Texture2D(LadoFrente,LadoFrente,TextureFormat.RGBA32,false,true){name="Frente y zanjas",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        quemado=new Texture2D(n,n,TextureFormat.RGBA32,false,true){name="Suelo afectado",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        paisaje.SetTexture("_Incendio",quemado);
        paisaje.SetFloat("_MapaIncendio",1);
        DibujarFrente(Inicio);
    }

    float Combustible(Vector2 p,float h)
    {
        if(p.sqrMagnitude>=Radio*Radio||EnAgua(p.x,p.y,h)||EnEdificio(p.x,p.y)||EnResguardo(p,15f)||Glaciar(p.x,p.y)||
            (TieneBase&&(p-PlanoDeBase).sqrMagnitude<11*11)||h<.52f)return 0;
        float manchas=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.21f,.80f,Ruido(p.x,p.y,27f)));
        float carga=region==3?Mathf.Lerp(.32f,.89f,manchas):region==2?Mathf.Lerp(.20f,.79f,manchas):Mathf.Lerp(.14f,.75f,manchas);
        if(region==4 && geografia==null && CostaIsla(p.x,p.y)<16)carga*=.13f;
        if(region==1 && AguaOceano && h<3)carga*=.13f;
        if(CercaSenda(p.x,p.y,1.25f)||(p-puntoBarrio).sqrMagnitude<21*21)carga*=.20f;
        return carga;
    }

    internal void SimularFuego(float delta,MeteorologiaFC ambiente,Vector2 jugador)
    {
        if(propagacion==null)return;
        var viento=new Vector4(ambiente.Viento.x,ambiente.Viento.y,0,0);
        materialFuego.SetVector("_Viento",viento);
        materialHumo.SetVector("_Viento",viento);
        relojFuego+=delta;
        while(relojFuego>=PropagacionFC.Intervalo)
        {
            relojFuego-=PropagacionFC.Intervalo;
            propagacion.Avanzar(ambiente.Viento,ambiente.Humedad,ambiente.Lluvia,ambiente.Temperatura);
            frenteSucio=true;
        }
        relojFrente+=delta;
        if(frenteSucio&&relojFrente>=.27f)DibujarFrente(jugador);
        ActualizarAudioFuego(jugador);
    }

    void DibujarFrente(Vector2 jugador)
    {
        frenteSucio=false;relojFrente=0;
        llamasVisibles.Clear();
        for(int i=0;i<pixelesQuemado.Length;i++)
        {
            float dano=propagacion.Quemado(i);
            bool activa=propagacion.Arde(i);
            Color32 c=activa?new Color32(255,99,23,225):new Color32(46,29,24,(byte)(dano*145));
            int x=(i%PropagacionFC.Lado)*2,z=(i/PropagacionFC.Lado)*2;
            for(int dz=0;dz<2;dz++)
            for(int dx=0;dx<2;dx++)
                pixelesFuego[x+dx+(z+dz)*LadoFrente]=c;
            pixelesQuemado[i]=new Color32((byte)(dano*255),activa?(byte)240:(byte)0,0,255);
            if(!activa)continue;
            float prioridad=(PropagacionFC.Posicion(i)-jugador).sqrMagnitude;
            llamasVisibles.Add((i,prioridad));
        }
        foreach(var tramo in tramos.Values)
        for(int k=0;k<=2;k++)
        {
            int x=tramo.X*2+(tramo.Vertical?0:k),z=tramo.Z*2+(tramo.Vertical?k:0);
            pixelesFuego[x+z*LadoFrente]=new Color32(78,221,239,240);
        }
        DibujarFaunaEnMinimapa();
        llamasVisibles.Sort((a,b)=>a.prioridad.CompareTo(b.prioridad));
        int limite=Mathf.Min(llamasVisibles.Count,100);
        for(int j=0;j<limite;j++)
        {
            var item=llamasVisibles[j];
            bool origen=item.indice==propagacion.Origen;
            LlamasEnCelda(origen?claroFuego:PropagacionFC.Posicion(item.indice),propagacion.Intensidad(item.indice),
                item.indice,origen,item.prioridad<125*125);
        }
        formasFuego.Actualizar(mallaFuego);
        mapaFuego.SetPixels32(pixelesFuego);mapaFuego.Apply(false);
        quemado.SetPixels32(pixelesQuemado);quemado.Apply(false);
    }

    internal int SectorDeAgua(Vector3 local,bool soloFuego)
    {
        if(propagacion==null||local.x*local.x+local.z*local.z>Radio*Radio)return -1;
        var p=new Vector2(local.x,local.z);
        int i=PropagacionFC.Indice(p);
        if(!soloFuego)return i;
        if(!propagacion.Arde(i))return -1;
        bool origen=i==propagacion.Origen;
        Vector2 centro=origen?claroFuego:PropagacionFC.Posicion(i);
        float h=local.y-Piso(local.x,local.z);
        return h>=-.1f&&h<=(origen?7.2f:3.55f)&&(p-centro).sqrMagnitude<4.35f*4.35f?i:-1;
    }

    internal bool AplicarAgua(int sector,float dosis,Vector2 jugador)
    {
        if(propagacion==null||sector<0)return false;
        bool alcanza=propagacion.AplicarAgua(sector,dosis);
        frenteSucio|=alcanza;
        if(alcanza&&propagacion.Activas==0){DibujarFrente(jugador);ActualizarAudioFuego(jugador);}
        return alcanza;
    }

    void DestruirPropagacion()
    {
        if(mapaFuego)Destroy(mapaFuego);
        if(quemado)Destroy(quemado);
    }
}

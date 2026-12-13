using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class PaisajeFC
{
    enum Vuelo { Espera, Pasada, Regreso, Libre }
    Vuelo vueloApoyo=Vuelo.Libre;
    Transform helicoptero, rotor, rotorCola, baldeAereo;
    Mesh mallaBalde;
    ParticleSystem descargaAerea;
    LineRenderer columnaAerea;
    AudioSource motorAereo;
    Material aguaAerea;
    static AudioClip sonidoRotor;
    Vector2 blancoAereo, rumboApoyo;
    float esperaAerea, tiempoVuelo, alturaVuelo, relojDescarga;
    internal int DescargasAereas { get; private set; }
    internal bool SolicitudAerea { get; private set; }
    internal const float EsperaPrimeraPasada=19, EsperaEntrePasadas=38;
    internal string EstadoApoyo
    {
        get
        {
            if(!SolicitudAerea)return "911 · Sin aviso";
            if(SectoresArdiendo==0)return "911 · Incendio sin llamas activas";
            if(vueloApoyo==Vuelo.Espera)return $"Apoyo en {Mathf.CeilToInt(esperaAerea)} s";
            if(vueloApoyo==Vuelo.Regreso)return "Helicóptero en recarga";
            return "Helicóptero en el sector";
        }
    }

    internal bool SolicitarApoyo(bool aceptarAvisoSinLlamas=false)
    {
        if(SolicitudAerea||SectoresArdiendo==0&&!aceptarAvisoSinLlamas)return false;
        SolicitudAerea=true;
        if(SectoresArdiendo==0)return true;
        vueloApoyo=Vuelo.Espera;
        esperaAerea=Mathf.Max(EsperaPrimeraPasada,25-relojIncendio);
        return true;
    }

    float relojIncendio;
    internal void ActualizarApoyo(float delta,Vector2 jugador)
    {
        relojIncendio+=delta;
        if(vueloApoyo==Vuelo.Libre)return;
        if(vueloApoyo==Vuelo.Espera)
        {
            if(SectoresArdiendo==0)return;
            esperaAerea-=delta;
            if(esperaAerea<=0)IniciarPasada();
            return;
        }

        tiempoVuelo+=delta;
        rotor.Rotate(Vector3.up,810*delta,Space.Self);
        rotorCola.Rotate(Vector3.right,1120*delta,Space.Self);
        float avance=tiempoVuelo*17f-128f;
        Vector2 p=blancoAereo+rumboApoyo*avance;
        helicoptero.localPosition=new Vector3(p.x,alturaVuelo+Mathf.Sin(tiempoVuelo*.92f)*.63f,p.y);
        baldeAereo.localRotation=Quaternion.Euler(9+5*Mathf.Sin(tiempoVuelo*2.7f),0,4.2f*Mathf.Cos(tiempoVuelo*2.3f));
        bool caer=vueloApoyo==Vuelo.Pasada&&avance>-14&&avance<15&&SectoresArdiendo>0;
        columnaAerea.enabled=caer;
        if(caer)
        {
            float h=Piso(p.x,p.y);
            float fuerza=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(-17,17,avance));
            columnaAerea.startWidth=Mathf.Lerp(.56f,1.25f,fuerza);
            Vector3 boca=baldeAereo.TransformPoint(Vector3.down*4.48f);
            columnaAerea.SetPosition(0,boca);
            columnaAerea.SetPosition(1,boca-Vector3.up*3.8f-rumboVista*.78f);
            columnaAerea.SetPosition(2,boca-Vector3.up*9.2f-rumboVista*2.7f);
            relojDescarga+=delta*Mathf.Lerp(300,570,fuerza);
            int cantidad=Mathf.FloorToInt(relojDescarga);relojDescarga-=cantidad;
            for(int i=0;i<cantidad;i++)
            {
                var rad=Random.insideUnitSphere*1.2f;
                float velocidad=Random.Range(11f,16f);
                float distancia=Mathf.Max(0,boca.y-transform.position.y-h);
                var gota=new ParticleSystem.EmitParams {
                    position=boca+rad*.65f,velocity=Vector3.down*velocidad+rumboVista*Random.Range(1.8f,8.6f)+rad*.75f,
                    startSize=Random.Range(.32f,.96f),startLifetime=Mathf.Clamp((Mathf.Sqrt(velocidad*velocidad+19.62f*distancia)-velocidad)/9.81f,.75f,4f)};
                descargaAerea.Emit(gota,1);
            }
        }
        if(vueloApoyo==Vuelo.Pasada&&avance>=36)
        {
            if(SectoresArdiendo>0)DescargarAguaAerea(jugador);
            vueloApoyo=Vuelo.Regreso;
        }
        if(avance<180)return;
        helicoptero.gameObject.SetActive(false);
        vueloApoyo=Vuelo.Espera;esperaAerea=EsperaEntrePasadas;
    }

    Vector3 rumboVista=>new Vector3(rumboApoyo.x,0,rumboApoyo.y);
    void IniciarPasada()
    {
        if(!helicoptero&& !CrearHelicoptero()){vueloApoyo=Vuelo.Libre;return;}
        int origen=propagacion.Origen, elegido=origen;
        float mejor=float.NegativeInfinity;
        for(int i=0;i<PropagacionFC.Lado*PropagacionFC.Lado;i++)
        {
            if(!propagacion.Arde(i))continue;
            float valor=propagacion.Intensidad(i)+(i==origen&&DescargasAereas==0?.22f:0);
            if(valor>mejor){mejor=valor;elegido=i;}
        }
        blancoAereo=elegido==origen?claroFuego:PropagacionFC.Posicion(elegido);
        Vector2 desdeSeguro=blancoAereo-(TieneBase?PlanoDeBase:Inicio);
        if(desdeSeguro.sqrMagnitude<1)desdeSeguro=Vector2.up;
        rumboApoyo=RotarRumbo(desdeSeguro.normalized,72+35*(DescargasAereas%2));
        alturaVuelo=0;
        for(int i=-5;i<=6;i++)
        {
            var p=blancoAereo+rumboApoyo*i*26f;
            alturaVuelo=Mathf.Max(alturaVuelo,Piso(p.x,p.y));
        }
        alturaVuelo+=24;
        tiempoVuelo=relojDescarga=0;vueloApoyo=Vuelo.Pasada;
        helicoptero.localPosition=new Vector3(blancoAereo.x,alturaVuelo,blancoAereo.y)-rumboVista*128;
        helicoptero.localRotation=Quaternion.LookRotation(rumboVista)*Quaternion.Euler(2.5f,0,-4);
        helicoptero.gameObject.SetActive(true);motorAereo.Play();
    }

    void DescargarAguaAerea(Vector2 jugador)
    {
        DescargasAereas++;
        for(int i=0;i<PropagacionFC.Lado*PropagacionFC.Lado;i++)
        {
            Vector2 d=(i==propagacion.Origen?claroFuego:PropagacionFC.Posicion(i))-blancoAereo;
            float eje=Vector2.Dot(d,rumboApoyo),lateral=(d-rumboApoyo*eje).magnitude;
            float cobertura=1-Mathf.Sqrt(eje*eje/(23*23f)+lateral*lateral/(10*10f));
            if(cobertura>0)propagacion.AplicarAgua(i,.36f+cobertura*.92f,false);
        }
        DibujarFrente(jugador);
    }

    bool CrearHelicoptero()
    {
        helicoptero=EquipoOperativoFC.Modelo("Helicoptero",transform,Vector3.zero,Quaternion.identity);
        if(!helicoptero)return false;
        rotor=EquipoOperativoFC.Modelo("RotorPrincipal",helicoptero,new Vector3(0,4.356f,0),Quaternion.identity);
        rotorCola=EquipoOperativoFC.Modelo("RotorCola",helicoptero,new Vector3(.010f,4.214f,-6.926f),Quaternion.identity);
        if(!rotor||!rotorCola){Destroy(helicoptero.gameObject);return false;}
        rotorCola.localRotation=Quaternion.identity;
        CrearBalde();
        aguaAerea=new Material(Resources.Load<Shader>("TrazoHerramienta"));
        descargaAerea=CrearParticulasOperativas("Gotas del helicóptero",transform,aguaAerea,new Color(.76f,.92f,1,.78f),2150);
        columnaAerea=helicoptero.gameObject.AddComponent<LineRenderer>();
        columnaAerea.useWorldSpace=true;columnaAerea.positionCount=3;
        columnaAerea.sharedMaterial=aguaAerea;
        columnaAerea.startWidth=1.15f;columnaAerea.endWidth=4.7f;
        columnaAerea.startColor=new Color(.78f,.93f,1,.75f);columnaAerea.endColor=new Color(.74f,.88f,1,.015f);
        columnaAerea.enabled=false;
        motorAereo=helicoptero.gameObject.AddComponent<AudioSource>();
        motorAereo.clip=ClipRotor();motorAereo.loop=true;motorAereo.playOnAwake=false;motorAereo.spatialBlend=1;
        motorAereo.rolloffMode=AudioRolloffMode.Linear;motorAereo.minDistance=16;motorAereo.maxDistance=150;
        motorAereo.volume=.55f;motorAereo.dopplerLevel=.38f;
        return true;
    }

    void CrearBalde()
    {
        var pieza=new GameObject("Balde suspendido");
        baldeAereo=pieza.transform;baldeAereo.SetParent(helicoptero,false);
        baldeAereo.localPosition=new Vector3(0,.39f,.28f);
        float[] cotas={0,-3.15f,-3.34f,-3.49f,-4.30f,-4.48f,-4.49f};
        float[] radios={.037f,.037f,.73f,.76f,.55f,.36f,.012f};
        const int n=10;
        var vertices=new List<Vector3>();
        var colores=new List<Color>();
        var indices=new List<int>();
        for(int j=0;j<cotas.Length-1;j++)
        for(int i=0;i<n;i++)
        {
            float a=2*Mathf.PI*i/n,b=2*Mathf.PI*(i+1)/n;
            Vector3 u=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),v=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
            int k=vertices.Count;
            vertices.Add(u*radios[j]+Vector3.up*cotas[j]);
            vertices.Add(v*radios[j]+Vector3.up*cotas[j]);
            vertices.Add(u*radios[j+1]+Vector3.up*cotas[j+1]);
            vertices.Add(v*radios[j+1]+Vector3.up*cotas[j+1]);
            Color color=j<2?new Color(.17f,.18f,.19f):j==2?new Color(.94f,.66f,.25f):new Color(.87f,.29f,.10f);
            for(int l=0;l<4;l++)colores.Add(color*(i%2==0?1:.82f));
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            indices.Add(k+2);indices.Add(k+1);indices.Add(k+3);
        }
        mallaBalde=new Mesh{name="Balde y cable de suspensión"};
        mallaBalde.SetVertices(vertices);mallaBalde.SetColors(colores);mallaBalde.SetTriangles(indices,0);
        pieza.AddComponent<MeshFilter>().sharedMesh=mallaBalde;
        pieza.AddComponent<MeshRenderer>().sharedMaterial=MaterialDeSuministro();
    }

    static AudioClip ClipRotor()
    {
        if(sonidoRotor)return sonidoRotor;
        const int hz=22050;
        var s=new float[hz*2];
        var azar=new System.Random(281);
        float ruido=0;
        for(int i=0;i<s.Length;i++)
        {
            float t=i/(float)hz;
            ruido=Mathf.Lerp(ruido,(float)azar.NextDouble()*2-1,.16f);
            float pulso=Mathf.Pow(.5f+.5f*Mathf.Sin(t*8*2*Mathf.PI),3);
            s[i]=(.16f*Mathf.Sin(t*58*2*Mathf.PI)+.085f*Mathf.Sin(t*116*2*Mathf.PI)+ruido*.24f)*(.42f+pulso*.58f);
        }
        sonidoRotor=AudioClip.Create("Rotor de helicóptero",s.Length,1,hz,false);
        sonidoRotor.SetData(s,0);return sonidoRotor;
    }

    internal static ParticleSystem CrearParticulasOperativas(string nombre,Transform padre,Material material,Color color,int maximo)
    {
        var nodo=new GameObject(nombre);nodo.SetActive(false);nodo.transform.SetParent(padre,false);
        var ps=nodo.AddComponent<ParticleSystem>();
        var main=ps.main;main.playOnAwake=false;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.maxParticles=maximo;main.gravityModifier=1;main.startColor=color;main.startLifetime=.65f;
        var emision=ps.emission;emision.enabled=false;
        var forma=ps.shape;forma.enabled=false;
        var renderer=nodo.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial=material;renderer.renderMode=ParticleSystemRenderMode.Stretch;
        renderer.lengthScale=1.6f;renderer.velocityScale=.038f;renderer.shadowCastingMode=ShadowCastingMode.Off;
        nodo.SetActive(true);ps.Play();
        return ps;
    }
}

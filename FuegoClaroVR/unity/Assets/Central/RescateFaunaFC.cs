using System.Collections.Generic;
using UnityEngine;

public partial class PaisajeFC
{
    enum TrasladoFauna { Alzar, EnBrazos, Depositar }

    sealed class AnimalRescate
    {
        public AnimalVisualFC modelo;
        public AnimalFC tipo;
        public Vector2 origen,punto,destino;
        public float fase,alerta,exposicion,pausa,reaccion,velocidad,mirada;
        public bool rescatado,buscarRumbo;
        public TrasladoFauna traslado;
        public float relojTraslado,escalaInicial,cargaVisual;
        public Vector3 inicioTraslado,aterrizaje;
        public Quaternion giroInicial,giroAterrizaje;
        public string Nombre=>AnimalVisualFC.Nombre(tipo);
    }

    static readonly AnimalFC[,] FaunaRegional={
        { AnimalFC.Perro,AnimalFC.Ternero,AnimalFC.Iguana },
        { AnimalFC.Llama,AnimalFC.Oveja,AnimalFC.Conejo },
        { AnimalFC.Tapir,AnimalFC.Capibara,AnimalFC.Pecari },
        { AnimalFC.Tortuga,AnimalFC.Iguana,AnimalFC.Pinzon }
    };

    readonly List<AnimalRescate> animales=new List<AnimalRescate>();
    AnimalRescate aCargo;
    Vector2 centroResguardo;
    float radioResguardo;
    float relojFauna, relojRumboFauna;
    bool resguardoListo;
    public int AnimalesTotales=>animales.Count;
    public int AnimalesRescatados { get; private set; }
    public int AnimalesSinExposicion { get; private set; }
    internal bool LlevaAnimal=>aCargo!=null;
    internal AnimalVisualFC AnimalEnBrazos=>aCargo?.modelo;
    internal float ApoyoEnBrazos=>aCargo?.cargaVisual??0;
    internal bool BuscarRefugio(out Vector2 refugio)
    {
        refugio=centroResguardo;
        return resguardoListo;
    }

    bool EnResguardo(Vector2 p,float margen=0)=>resguardoListo&&(p-centroResguardo).sqrMagnitude<
        (radioResguardo+margen)*(radioResguardo+margen);

    void SituarResguardo()
    {
        if(!hayFuego)return;
        var viento=MeteorologiaFC.Regional(region,semilla).Viento.normalized;
        Vector2 lejos=(Inicio-claroFuego).normalized;
        float mejor=float.PositiveInfinity;
        for(int tamaño=0;tamaño<3&&!resguardoListo;tamaño++)
        {
            float radio=6.2f-tamaño*.75f;
            for(int anillo=0;anillo<12;anillo++)
            for(int i=0;i<24;i++)
            {
                Vector2 p=Inicio+RotarRumbo(lejos,i*15f)*(anillo*5f);
                Vector2 desdeFuego=p-claroFuego;
                if(desdeFuego.magnitude<43f+radio||(TieneBase&&(p-PlanoDeBase).magnitude<radio+4))continue;
                float h=Piso(p.x,p.y);
                if(!TierraParaAnimal(p,h))continue;
                bool sitio=true;
                for(int j=0;j<16;j++)
                {
                    float b=j*Mathf.PI/8;
                    Vector2 borde=p+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*(radio+.65f);
                    float y=Piso(borde.x,borde.y);
                    if(!TierraParaAnimal(borde,y)||Mathf.Abs(y-h)>1.95f){sitio=false;break;}
                }
                if(!sitio)continue;
                float aSotavento=Mathf.Max(0,Vector2.Dot(viento,desdeFuego.normalized));
                float coste=(p-Inicio).magnitude+aSotavento*33+Mathf.Abs(h-Piso(Inicio.x,Inicio.y))*2.6f;
                if(coste>=mejor)continue;
                mejor=coste;centroResguardo=p;radioResguardo=radio;resguardoListo=true;
            }
        }
    }

    bool TierraParaAnimal(Vector2 p,float suelo)
    {
        return p.sqrMagnitude<(Radio-2)*(Radio-2)&&suelo>.48f
            &&!EnAgua(p.x,p.y,suelo)&&!EnEdificio(p.x,p.y);
    }

    void ConstruirResguardo()
    {
        if(!resguardoListo)return;
        Color vivo=new Color(.23f,.86f,.66f),tierra=new Color(.45f,.43f,.31f);
        ManchaSuelo(centroResguardo.x,centroResguardo.y,radioResguardo,34,new Color(.40f,.46f,.39f),.12f);
        const int segmentos=42;
        for(int i=0;i<segmentos;i++)
        {
            float a=i*Mathf.PI*2/segmentos,b=(i+1)*Mathf.PI*2/segmentos;
            Vector2 u=new Vector2(Mathf.Cos(a),Mathf.Sin(a)),v=new Vector2(Mathf.Cos(b),Mathf.Sin(b));
            Vector3 borde=SueloVisual(centroResguardo+u*radioResguardo)+Vector3.up*.13f;
            Vector3 bordeS=SueloVisual(centroResguardo+v*radioResguardo)+Vector3.up*.13f;
            Vector3 dentro=SueloVisual(centroResguardo+u*(radioResguardo-.42f))+Vector3.up*.13f;
            Vector3 dentroS=SueloVisual(centroResguardo+v*(radioResguardo-.42f))+Vector3.up*.13f;
            Tri(dentro,dentroS,borde,i%2==0?vivo:tierra);
            Tri(dentroS,bordeS,borde,i%2==0?vivo:tierra);
            if(i%7!=0)continue;
            Bloque(borde+Vector3.up*.29f,new Vector3(.12f,.58f,.12f),Madera);
            Bloque(borde+Vector3.up*.64f,new Vector3(.21f,.18f,.21f),vivo);
        }
        var frente=(claroFuego-centroResguardo).normalized;
        Vector2 fondo=centroResguardo-frente*(radioResguardo*.64f);
        Vector3 baseCartel=SueloVisual(fondo);
        var letrero=new GameObject("Zona segura de animales").AddComponent<TextMesh>();
        letrero.transform.SetParent(transform,false);
        letrero.transform.localPosition=baseCartel+Vector3.up*1.40f;
        letrero.transform.localRotation=Quaternion.LookRotation(new Vector3(-frente.x,0,-frente.y),Vector3.up);
        letrero.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        letrero.GetComponent<MeshRenderer>().sharedMaterial=letrero.font.material;
        letrero.text="ZONA SEGURA";
        letrero.fontSize=56;letrero.characterSize=.065f*GuardiaFC.FactorEscalaActivo;letrero.anchor=TextAnchor.MiddleCenter;
        letrero.color=new Color(.58f,1,.77f);
    }

    void PoblarFauna(Material paisaje)
    {
        if(!resguardoListo)return;
        var azar=new System.Random(semilla^0x76C028);
        Vector2 tierra=centroResguardo-claroFuego;
        float orientacion=Mathf.Atan2(tierra.y,tierra.x);
        for(int i=0;i<3;i++)
        {
            float a=orientacion+(.92f*i-1.18f)+((float)azar.NextDouble()-.5f)*.49f;
            if(!UbicarAnimal(a,13.6f+i*5.4f,out Vector2 p))continue;
            AnimalFC tipo=FaunaRegional[region-1,i];
            var modelo=new GameObject(AnimalVisualFC.Nombre(tipo)).AddComponent<AnimalVisualFC>();
            modelo.transform.SetParent(transform,false);
            var ficha=new AnimalRescate{modelo=modelo,tipo=tipo,origen=p,punto=p,destino=p,
                fase=(float)azar.NextDouble()*32,pausa=.4f+(float)azar.NextDouble()*1.5f,buscarRumbo=true};
            float tinte=(float)azar.NextDouble();
            if(tipo==AnimalFC.Iguana)tinte=region==4?Mathf.Lerp(.76f,1,tinte):tinte*.65f;
            modelo.Crear(tipo,paisaje,tinte);
            modelo.transform.SetLocalPositionAndRotation(new Vector3(p.x,PisoCaminar(p.x,p.y),p.y),Quaternion.Euler(0,a*Mathf.Rad2Deg,0));
            animales.Add(ficha);
            modelo.Pose(0,0,false,0,false);
        }
        frenteSucio=true;
    }

    bool UbicarAnimal(float angulo,float alcance,out Vector2 sitio)
    {
        for(int banda=0;banda<7;banda++)
        for(int j=0;j<27;j++)
        {
            float a=angulo+(j==0?0:(j%2==0?-1:1)*(j+1)/2)*.235f;
            Vector2 p=claroFuego+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(alcance+banda*4.4f);
            float h=Piso(p.x,p.y);
            if(!TierraParaAnimal(p,h)||EnResguardo(p,3.8f)||CercaSenda(p.x,p.y,.85f))continue;
            if(Mathf.Abs(Piso(p.x+2,p.y)-h)+Mathf.Abs(Piso(p.x,p.y+2)-h)>2.25f)continue;
            bool separado=true;
            foreach(var otro in animales)if((otro.punto-p).sqrMagnitude<7*7){separado=false;break;}
            if(!separado)continue;
            sitio=p;return true;
        }
        sitio=default;
        return false;
    }

    AnimalRescate AnimalAlAlcance(Ray rayo)
    {
        AnimalRescate elegido=null;
        float costo=float.MaxValue;
        foreach(var a in animales)
        {
            if(a.rescatado||a==aCargo)continue;
            Vector3 objetivo=a.modelo.transform.position+Vector3.up*(a.modelo.Estatura*.58f);
            float distancia=Vector3.Distance(rayo.origin,objetivo);
            if(distancia>3.1f)continue;
            float angulo=Vector3.Dot(rayo.direction,(objetivo-rayo.origin).normalized);
            if(angulo<.43f&&distancia>1.3f)continue;
            float puntuacion=distancia+(1-angulo)*2.8f;
            if(puntuacion>=costo)continue;
            elegido=a;costo=puntuacion;
        }
        return elegido;
    }

    internal string InstruccionRescate(Ray rayo,Vector3 jugador)
    {
        if(animales.Count==0)return "";
        if(aCargo!=null)
        {
            if(aCargo.traslado==TrasladoFauna.Alzar)return $"Recogiendo · {aCargo.Nombre}";
            if(aCargo.traslado==TrasladoFauna.Depositar)return $"Dejando a salvo · {aCargo.Nombre}";
            var p=jugador-transform.position;
            return EnResguardo(new Vector2(p.x,p.z))
                ? $"Entregar · {aCargo.Nombre}" : $"Lleva a zona segura · {aCargo.Nombre}";
        }
        var elegido=AnimalAlAlcance(rayo);
        return elegido!=null?$"Recoger · {elegido.Nombre}":$"Animales a salvo {AnimalesRescatados}/{AnimalesTotales}";
    }

    internal bool IntentarRescate(Ray rayo,Vector3 jugador)
    {
        if(aCargo==null)
        {
            aCargo=AnimalAlAlcance(rayo);
            if(aCargo==null)return false;
            EmpezarAnimacion(aCargo,TrasladoFauna.Alzar);
            return true;
        }
        if(aCargo.traslado!=TrasladoFauna.EnBrazos)return false;
        Vector3 local=jugador-transform.position;
        var pie=new Vector2(local.x,local.z);
        if(!EnResguardo(pie))return false;
        var mirada=new Vector2(rayo.direction.x,rayo.direction.z).normalized;
        if(mirada.sqrMagnitude<.5f)mirada=(centroResguardo-pie).normalized;
        Vector2 tierra=ElegirDesembarco(pie,mirada);
        EmpezarAnimacion(aCargo,TrasladoFauna.Depositar);
        aCargo.aterrizaje=transform.position+new Vector3(tierra.x,PisoCaminar(tierra.x,tierra.y),tierra.y);
        aCargo.giroAterrizaje=mirada.sqrMagnitude>.2f
            ?Quaternion.LookRotation(new Vector3(mirada.x,0,mirada.y))
            :Quaternion.Euler(0,aCargo.modelo.transform.eulerAngles.y,0);
        return true;
    }

    internal void ActualizarRescate(float delta,Vector3 jugador,Transform soporte,bool vr,Transform manoDeApoyo=null)
    {
        if(animales.Count==0)return;
        relojFauna+=delta;relojRumboFauna+=delta;
        bool recalcular=relojRumboFauna>.21f;
        if(recalcular)relojRumboFauna=0;
        Vector3 local=jugador-transform.position;
        foreach(var a in animales)
        {
            if(a==aCargo)
            {
                ActualizarTraslado(a,delta,new Vector2(local.x,local.z),soporte,vr,manoDeApoyo);
                continue;
            }
            ActualizarAnimalLibre(a,delta,recalcular);
        }
    }

    bool FrenteCercano(Vector2 p,float radio,out Vector2 centro)
    {
        centro=p;
        if(propagacion==null||propagacion.Activas==0)return false;
        int i=PropagacionFC.Indice(p), x=i%PropagacionFC.Lado,z=i/PropagacionFC.Lado;
        float menor=radio*radio;
        bool cerca=false;
        for(int b=Mathf.Max(0,z-3);b<=Mathf.Min(PropagacionFC.Lado-1,z+3);b++)
        for(int a=Mathf.Max(0,x-3);a<=Mathf.Min(PropagacionFC.Lado-1,x+3);a++)
        {
            int celda=a+b*PropagacionFC.Lado;
            if(!propagacion.Arde(celda))continue;
            Vector2 f=celda==propagacion.Origen?claroFuego:PropagacionFC.Posicion(celda);
            float d=(p-f).sqrMagnitude;
            if(d>=menor)continue;
            centro=f;menor=d;cerca=true;
        }
        return cerca;
    }

    void DibujarFaunaEnMinimapa()
    {
        if(!resguardoListo)return;
        MarcarRescate(centroResguardo,new Color32(78,239,147,255),2,true);
        foreach(var a in animales)
        {
            if(a.rescatado)continue;
            MarcarRescate(a.punto,a==aCargo?new Color32(216,255,255,255):new Color32(255,218,85,255),1,false);
        }
    }

    void MarcarRescate(Vector2 p,Color32 color,int radio,bool borde)
    {
        float paso=(LadoFrente-1)/(Radio*2);
        int x=Mathf.RoundToInt((p.x+Radio)*paso),z=Mathf.RoundToInt((p.y+Radio)*paso);
        for(int j=-radio;j<=radio;j++)
        for(int i=-radio;i<=radio;i++)
        {
            if(Mathf.Abs(i)+Mathf.Abs(j)>radio||(borde&&Mathf.Abs(i)+Mathf.Abs(j)<radio))continue;
            int u=x+i,v=z+j;
            if(u>=0&&v>=0&&u<LadoFrente&&v<LadoFrente)pixelesFuego[u+v*LadoFrente]=color;
        }
    }
}

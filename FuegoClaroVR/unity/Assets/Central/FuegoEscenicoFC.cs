using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class PaisajeFC
{
    Vector2 claroFuego;
    bool hayFuego;
    Mesh mallaFuego;
    Material materialFuego, materialHumo;
    GeometriaFuego formasFuego;
    AudioSource fuenteFuego;
    const float DistanciaMinimaAudioFuego=2.5f;
    const float DistanciaMaximaAudioFuego=42f;

    void PrepararFuegoEscenico()
    {
        Vector2 rumbo=(puntoBarrio-Inicio).normalized;
        var lado=new Vector2(rumbo.y,-rumbo.x);
        float mejor=float.MaxValue;
        for(int tramo=0;tramo<7;tramo++)
        for(int ancho=0;ancho<5;ancho++)
        for(int orilla=-1;orilla<=1;orilla+=2)
        {
            var p=Senda(.26f+tramo*.085f)+lado*(orilla*(12+ancho*4f));
            float distancia=Vector2.Distance(p,Inicio);
            if(distancia<23||p.sqrMagnitude>(Radio-12)*(Radio-12)||(p-puntoBarrio).sqrMagnitude<21*21)continue;
            if(CercaSenda(p.x,p.y,10f)||!ClaroSeco(p))continue;
            float diferencia=Piso(p.x,p.y)-Piso(Inicio.x,Inicio.y);
            float costo=Mathf.Abs(distancia-31)+Mathf.Abs(diferencia)*1.9f+.4f*ancho+R(0,2);
            if(costo>=mejor)continue;
            mejor=costo;claroFuego=p;hayFuego=true;
        }
        if(hayFuego)return;

        for(int anillo=0;anillo<8;anillo++)
        for(int i=0;i<24;i++)
        {
            float a=i*Mathf.PI/12;
            var p=Inicio+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(34+anillo*13);
            if(p.sqrMagnitude>(Radio-12)*(Radio-12)||(p-puntoBarrio).sqrMagnitude<21*21
                ||CercaSenda(p.x,p.y,10f)||!ClaroSeco(p))continue;
            claroFuego=p;hayFuego=true;
            return;
        }
    }

    bool ClaroSeco(Vector2 p)
    {
        float h=Piso(p.x,p.y);
        if(h<1.2f||EnAgua(p.x,p.y,h)||EnEdificio(p.x,p.y)||Glaciar(p.x,p.y))return false;
        for(int j=0;j<8;j++)
        {
            float a=j*Mathf.PI/4, x=p.x+Mathf.Cos(a)*6, z=p.y+Mathf.Sin(a)*6;
            float y=Piso(x,z);
            if(y<.8f||Mathf.Abs(y-h)>2.8f||EnAgua(x,z,y)||EnEdificio(x,z)||Glaciar(x,z))return false;
        }
        return true;
    }

    bool EnClaroFuego(Vector2 punto,float margen)=>
        hayFuego&&(claroFuego-punto).sqrMagnitude<margen*margen;

    void DibujarFuegoEscenico()
    {
        if(!hayFuego)return;
        var shader=Resources.Load<Shader>("FuegoFacetas");
        if(!shader)return;
        formasFuego=new GeometriaFuego();
        PintarCeniza();
        var nodo=new GameObject("Fuego animado del ejercicio");
        nodo.transform.SetParent(transform,false);
        mallaFuego=new Mesh{name="Llamas, brasas y humo animados",indexFormat=IndexFormat.UInt32};
        mallaFuego.MarkDynamic();
        nodo.AddComponent<MeshFilter>().sharedMesh=mallaFuego;
        materialFuego=new Material(shader){name="Llamas y brasas"};
        materialHumo=new Material(shader){name="Humo facetado",renderQueue=(int)RenderQueue.Transparent};
        materialHumo.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
        materialHumo.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        materialHumo.SetFloat("_ZWrite",0);
        var renderer=nodo.AddComponent<MeshRenderer>();
        renderer.sharedMaterials=new[]{materialFuego,materialHumo};
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
    }

    internal void ConfigurarAudioFuego(AudioClip clip)
    {
        if(!hayFuego||!clip)return;
        if(!fuenteFuego)
        {
            var nodoAudio=new GameObject("Audio del fuego");
            nodoAudio.transform.SetParent(transform,false);
            fuenteFuego=nodoAudio.AddComponent<AudioSource>();
        }
        fuenteFuego.clip=clip;
        fuenteFuego.loop=true;
        fuenteFuego.playOnAwake=false;
        fuenteFuego.spatialBlend=1f;
        fuenteFuego.rolloffMode=AudioRolloffMode.Linear;
        fuenteFuego.minDistance=DistanciaMinimaAudioFuego;
        fuenteFuego.maxDistance=DistanciaMaximaAudioFuego;
        fuenteFuego.dopplerLevel=0f;
        fuenteFuego.spread=45f;
        fuenteFuego.volume=0f;
        fuenteFuego.transform.localPosition=SueloVisual(claroFuego)+Vector3.up*1.2f;
    }

    void ActualizarAudioFuego(Vector2 jugador)
    {
        if(!fuenteFuego)return;
        if(propagacion==null||propagacion.Activas<=0)
        {
            fuenteFuego.volume=0f;
            if(fuenteFuego.isPlaying)fuenteFuego.Stop();
            return;
        }
        int total=PropagacionFC.Lado*PropagacionFC.Lado;
        float minSqrDist=float.MaxValue;
        Vector2 masCercana=claroFuego;
        float intensidad=0f;
        for(int i=0;i<total;i++)
        {
            if(!propagacion.Arde(i))continue;
            Vector2 pos=i==propagacion.Origen?claroFuego:PropagacionFC.Posicion(i);
            float sqrDist=(pos-jugador).sqrMagnitude;
            if(sqrDist>=minSqrDist)continue;
            minSqrDist=sqrDist;
            masCercana=pos;
            intensidad=propagacion.Intensidad(i);
        }
        if(minSqrDist==float.MaxValue)
        {
            fuenteFuego.volume=0f;
            if(fuenteFuego.isPlaying)fuenteFuego.Stop();
            return;
        }
        float dist=Mathf.Sqrt(minSqrDist);
        fuenteFuego.transform.localPosition=SueloVisual(masCercana)+Vector3.up*1.2f;
        float proximidad=1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(DistanciaMinimaAudioFuego,DistanciaMaximaAudioFuego,dist));
        float volumen=proximidad*Mathf.Lerp(.35f,.95f,intensidad);
        fuenteFuego.volume=volumen;
        if(volumen>.001f)
        {
            if(!fuenteFuego.isPlaying)fuenteFuego.Play();
        }
        else if(fuenteFuego.isPlaying)
        {
            fuenteFuego.Pause();
        }
    }

    void LlamasEnCelda(Vector2 centro,float potencia,int indice,bool principal,bool cerca)
    {
        int copas=principal?9:cerca?5:3;
        int particulas=cerca?8:3;
        int humareda=principal?12:cerca?5:2;
        particulas=Mathf.Max(particulas,humareda);
        float calorEscala=Mathf.Lerp(.42f,1f,potencia);
        for(int i=0;i<copas;i++)
        {
            float a=i*2.39996f+VariacionFuego(indice,2*i)*.9f;
            float r=i==0?0:Mathf.Lerp(1.28f,3.5f,VariacionFuego(indice,2*i+1));
            float x=centro.x+Mathf.Cos(a)*r,z=centro.y+Mathf.Sin(a)*r;
            var p=SueloVisual(x,z);
            if(EnAgua(x,z,p.y)||EnEdificio(x,z))continue;
            float h=Mathf.Lerp(.92f,principal?3.4f:2.7f,VariacionFuego(indice,i+16))*calorEscala;
            formasFuego.Lengua(p,h,Mathf.Min(.83f,h*.43f),a,a*2.1f);
            if(cerca)
                formasFuego.Lengua(p+new Vector3(Mathf.Cos(a)*.44f,0,Mathf.Sin(a)*.48f),
                    h*.67f,.31f,a+1.2f,a*2.1f+2,true);
        }
        Vector3 baseP=SueloVisual(centro);
        if(principal)
        {
            for(int i=0;i<3;i++)
            {
                float a=i*2.39996f+VariacionFuego(indice,83)*Mathf.PI;
                float x=centro.x+Mathf.Cos(a)*(i==0?.18f:1.42f);
                float z=centro.y+Mathf.Sin(a)*(i==0?.18f:1.42f);
                Vector3 pie=SueloVisual(x,z);
                if(EnAgua(x,z,pie.y)||EnEdificio(x,z))continue;
                float h=(i==0?6.4f:(i==1?5.2f:4.7f))*Mathf.Lerp(.36f,1,potencia);
                formasFuego.Lengua(pie,h,i==0?1.21f:.96f,a,a*1.8f);
                formasFuego.Lengua(pie+new Vector3(Mathf.Sin(a)*.44f,0,Mathf.Cos(a)*.44f),
                    h*.61f,.54f,a+.83f,a*1.8f+1.9f,true);
            }
        }
        for(int i=0;i<particulas;i++)
        {
            float f=VariacionFuego(indice,i+41);
            var p=baseP+new Vector3((f-.5f)*5,calorEscala*1.8f,(VariacionFuego(indice,i+61)-.5f)*4);
            formasFuego.Particula(p,.055f+f*.053f,f,3.4f+f*5,false);
            if(i<humareda)
                formasFuego.Particula(p+Vector3.up,.48f+f*.52f,Mathf.Repeat(i/(float)humareda+f*.24f,1),10+f*12,true);
        }
    }

    static float VariacionFuego(int i,int j)
    {
        unchecked
        {
            uint hash=(uint)(i*609003+j*109247+28513);
            hash=(hash^(hash>>16))*0x7feb352du;
            return (hash&65535)/65535f;
        }
    }

    void PintarCeniza()
    {
        Vector2 centro=claroFuego;
        ManchaSuelo(centro.x,centro.y,7.2f,18,new Color(.17f,.088f,.043f,.77f),.19f);
        ManchaSuelo(centro.x-.6f,centro.y+.4f,4.1f,13,new Color(.105f,.065f,.049f,.69f),.21f);
        for(int i=0;i<38;i++)
        {
            float a=i*2.39996f, r=R(.58f,5.35f);
            Vector3 brasa=SueloVisual(centro.x+Mathf.Cos(a)*r,centro.y+Mathf.Sin(a)*r)+Vector3.up*.11f;
            Color carbon=Color.Lerp(new Color(.12f,.076f,.06f),new Color(.38f,.19f,.12f),R(0,1));
            Volumen(brasa,R(.09f,.32f),R(.06f,.22f),a,carbon);
        }
    }

    sealed class GeometriaFuego
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector3> centros=new List<Vector3>();
        readonly List<Color> colores=new List<Color>();
        readonly List<Vector4> parametros=new List<Vector4>();
        readonly List<int> fuego=new List<int>(), humo=new List<int>();
        static readonly float[] Alturas={0,.26f,.60f,1f};
        static readonly float[] Radios={.78f,1f,.52f,.025f};

        public void Lengua(Vector3 p,float h,float r,float angulo,float fase,bool dorada=false)
        {
            const int lados=6;
            int inicio=vertices.Count;
            for(int nivel=0;nivel<Alturas.Length;nivel++)
            {
                float y=Alturas[nivel];
                for(int i=0;i<lados;i++)
                {
                    float a=angulo+i*2*Mathf.PI/lados+nivel*.22f;
                    float radio=r*Radios[nivel]*(1+.17f*Mathf.Cos(5*a+fase));
                    Vector3 v=p+new Vector3(Mathf.Cos(a)*radio+.22f*h*y*y,h*y,Mathf.Sin(a)*radio);
                    Color color=Color.Lerp(new Color(.79f,.040f,.009f),new Color(1f,.57f,.075f),Mathf.Clamp01(.09f+y*.87f));
                    if(dorada) color=Color.Lerp(new Color(1f,.39f,.025f),new Color(1f,.92f,.36f),.2f+y*.75f);
                    color*=i%2==0?1:.87f;
                    Vertice(v,p,color,new Vector4(0,y,fase,h));
                    if(nivel==0)continue;
                    int v0=inicio+(nivel-1)*lados+i, v1=inicio+(nivel-1)*lados+(i+1)%lados;
                    Indices(fuego,v0,v0+lados,v1);
                    Indices(fuego,v1,v0+lados,v1+lados);
                }
            }
        }

        public void Particula(Vector3 centro,float r,float fase,float ascenso,bool esHumo)
        {
            const int lados=6;
            int inicio=vertices.Count;
            Color color=esHumo?Color.Lerp(new Color(.24f,.16f,.135f),new Color(.63f,.375f,.24f),fase):new Color(1f,.62f,.12f);
            var dato=new Vector4(esHumo?1:2,0,fase,ascenso);
            var lista=esHumo?humo:fuego;
            Vector3 arriba=centro+new Vector3(r*.12f,r*(esHumo?.82f:1.68f),0);
            Vertice(arriba,centro,color*1.12f,dato);
            Vertice(centro-Vector3.up*(r*.63f),centro,color*.71f,dato);
            for(int i=0;i<lados;i++)
            {
                float a=(i/(float)lados+fase)*2*Mathf.PI;
                Vector3 v=centro+new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a*2)*r*.24f,Mathf.Sin(a)*r);
                Vertice(v,centro,color*(i%2==0?1:.80f),dato);
                int anillo=inicio+2+i,siguiente=inicio+2+(i+1)%lados;
                Indices(lista,anillo,inicio,siguiente);
                Indices(lista,siguiente,inicio+1,anillo);
            }
        }

        void Vertice(Vector3 p,Vector3 centro,Color color,Vector4 control)
        {
            vertices.Add(p);centros.Add(centro);colores.Add(color);parametros.Add(control);
        }

        static void Indices(List<int> destino,int a,int b,int c)
        {
            destino.Add(a);destino.Add(b);destino.Add(c);
        }

        public void Actualizar(Mesh mesh)
        {
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colores);
            mesh.SetUVs(0,parametros);
            mesh.SetUVs(1,centros);
            mesh.subMeshCount=2;
            mesh.SetTriangles(fuego,0);
            mesh.SetTriangles(humo,1);
            var limites=mesh.bounds;
            limites.Expand(new Vector3(80,48,80));
            mesh.bounds=limites;
            vertices.Clear();centros.Clear();colores.Clear();parametros.Clear();fuego.Clear();humo.Clear();
        }
    }
}

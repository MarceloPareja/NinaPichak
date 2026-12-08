using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class PaisajeFC
{
    const int TexturaZanjas=1024;
    const float AnchoCorte=.98f, ProfundidadZanja=.34f;
    readonly Dictionary<int,TramoZanjaFC> tramos=new Dictionary<int,TramoZanjaFC>();
    readonly List<Vector3> verticesZanja=new List<Vector3>();
    readonly List<Color32> coloresZanja=new List<Color32>();
    readonly List<int> indicesZanja=new List<int>();
    Mesh mallaZanja;
    Texture2D tierraRetirada;
    byte[] cortesSuelo;
    Material materialRecorrido;

    public int TramosCavados=>tramos.Count;
    public int TramosQueFrenaron=>propagacion?.ZanjasConEfecto??0;
    public int SectoresApagados=>propagacion?.ApagadasPorJugador??0;
    internal bool PuedeIntervenir=>propagacion!=null;

    void PrepararZanjas(Material paisaje)
    {
        materialRecorrido=paisaje;
        paisaje.SetFloat("_TieneZanjas",0);
        paisaje.SetTexture("_Zanjas",null);
    }

    internal bool PuedeCavar(TramoZanjaFC tramo)
    {
        if(propagacion==null||tramos.ContainsKey(tramo.Clave)||!propagacion.ZanjaPuedeCortar(tramo))return false;
        Vector2 a=tramo.Inicio,b=tramo.Fin;
        Vector2 margen=tramo.Vertical?Vector2.right*.96f:Vector2.up*.96f;
        float anterior=Piso(a.x,a.y);
        for(int i=0;i<=8;i++)
        {
            Vector2 p=Vector2.Lerp(a,b,i/8f);
            float y=Piso(p.x,p.y);
            if((p.sqrMagnitude>(Radio-2)*(Radio-2))||Mathf.Abs(y-anterior)>1.3f
                ||CercaSenda(p.x,p.y,1.9f)||EnResguardo(p,1f)||(p-puntoBarrio).sqrMagnitude<12*12)return false;
            if(!Excavable(p)||!Excavable(p+margen)||!Excavable(p-margen))return false;
            anterior=y;
        }
        return true;
    }

    bool Excavable(Vector2 p)
    {
        float h=Piso(p.x,p.y);
        return h>.72f&&!EnEdificio(p.x,p.y)&&!EnAgua(p.x,p.y,h)&&!propagacion.Arde(PropagacionFC.Indice(p));
    }

    internal bool CavarTramo(TramoZanjaFC tramo)
    {
        if(!PuedeCavar(tramo)||propagacion.AñadirZanja(tramo)==0)return false;
        tramos.Add(tramo.Clave,tramo);
        if(!mallaZanja)CrearMallaZanja();
        CortarSuelo(tramo);
        AñadirTierra(tramo);
        frenteSucio=true;
        return true;
    }

    void CrearMallaZanja()
    {
        var objeto=new GameObject("Zanjas del ejercicio");
        objeto.transform.SetParent(transform,false);
        mallaZanja=new Mesh{name="Taludes y fondo de las zanjas",indexFormat=IndexFormat.UInt32};
        mallaZanja.MarkDynamic();
        objeto.AddComponent<MeshFilter>().sharedMesh=mallaZanja;
        objeto.AddComponent<MeshRenderer>().sharedMaterial=materialRecorrido;
        tierraRetirada=new Texture2D(TexturaZanjas,TexturaZanjas,TextureFormat.R8,false,true)
            {name="Terreno excavado",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        cortesSuelo=new byte[TexturaZanjas*TexturaZanjas];
        materialRecorrido.SetTexture("_Zanjas",tierraRetirada);
        materialRecorrido.SetFloat("_TieneZanjas",1);
    }

    void CortarSuelo(TramoZanjaFC tramo)
    {
        Vector2 a=tramo.Inicio,b=tramo.Fin,eje=(b-a).normalized;
        Vector2 bajo=Vector2.Min(a,b)-Vector2.one*1.15f,alto=Vector2.Max(a,b)+Vector2.one*1.15f;
        const float paso=2*Radio/TexturaZanjas;
        int x0=Mathf.Max(0,Mathf.FloorToInt((bajo.x+Radio)/paso)),z0=Mathf.Max(0,Mathf.FloorToInt((bajo.y+Radio)/paso));
        int x1=Mathf.Min(TexturaZanjas-1,Mathf.CeilToInt((alto.x+Radio)/paso)),z1=Mathf.Min(TexturaZanjas-1,Mathf.CeilToInt((alto.y+Radio)/paso));
        for(int j=z0;j<=z1;j++)
        for(int i=x0;i<=x1;i++)
        {
            var p=new Vector2((i+.5f)*paso-Radio,(j+.5f)*paso-Radio);
            float t=Vector2.Dot(p-a,eje);
            float ancho=Mathf.Abs(Vector2.Dot(p-a,new Vector2(-eje.y,eje.x)));
            if(t>=-.30f&&t<=PropagacionFC.Paso+.30f&&ancho<=AnchoCorte)cortesSuelo[i+j*TexturaZanjas]=255;
        }
        tierraRetirada.SetPixelData(cortesSuelo,0);
        tierraRetirada.Apply(false);
    }

    static readonly float[] AnchosZanja={-1.24f,-1.05f,-.53f,.53f,1.05f,1.24f};
    static readonly Color32[] TierraZanja={
        new Color32(112,78,45,0),new Color32(127,85,48,0),new Color32(63,42,28,0),
        new Color32(68,46,30,0),new Color32(118,77,43,0),new Color32(104,73,42,0)
    };

    void AñadirTierra(TramoZanjaFC tramo)
    {
        const int pasos=32;
        int baseVertice=verticesZanja.Count,n=AnchosZanja.Length;
        Vector2 a=tramo.Inicio,dir=(tramo.Fin-a).normalized,lateral=new Vector2(dir.y,-dir.x);
        for(int i=0;i<=pasos;i++)
        {
            float largo=Mathf.Lerp(-.61f,PropagacionFC.Paso+.61f,i/(float)pasos);
            float entrada=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.61f,-.18f,Mathf.Min(largo,PropagacionFC.Paso-largo)));
            for(int j=0;j<n;j++)
            {
                Vector2 p=a+dir*largo+lateral*AnchosZanja[j];
                float rebaje=(j==2||j==3)?entrada*ProfundidadZanja:j==1||j==4?-.071f:0;
                verticesZanja.Add(new Vector3(p.x,Piso(p.x,p.y)-rebaje+.023f,p.y));
                coloresZanja.Add(TierraZanja[j]);
                if(i==pasos||j==n-1)continue;
                int k=baseVertice+i*n+j;
                indicesZanja.Add(k);indicesZanja.Add(k+n);indicesZanja.Add(k+1);
                indicesZanja.Add(k+1);indicesZanja.Add(k+n);indicesZanja.Add(k+n+1);
            }
        }
        mallaZanja.Clear();
        mallaZanja.SetVertices(verticesZanja);
        mallaZanja.SetColors(coloresZanja);
        mallaZanja.SetTriangles(indicesZanja,0);
    }

    float RebajeAlCaminar(float x,float z)
    {
        if(tramos.Count==0)return 0;
        var p=new Vector2(x,z);
        var tramo=TramoZanjaFC.Desde(p);
        if(!tramos.ContainsKey(tramo.Clave))return 0;
        Vector2 a=tramo.Inicio;
        float distancia=tramo.Vertical?Mathf.Abs(x-a.x):Mathf.Abs(z-a.y);
        return ProfundidadZanja*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.50f,1.1f,distancia)));
    }

    internal int MayorLineaDeZanjas()
    {
        var pendientes=new HashSet<int>(tramos.Keys);
        var cola=new Queue<TramoZanjaFC>();
        var extremos=new Dictionary<Vector2Int,List<TramoZanjaFC>>();
        foreach(var tramo in tramos.Values)
        {
            if(!extremos.TryGetValue(tramo.A,out var a))extremos[tramo.A]=a=new List<TramoZanjaFC>();
            if(!extremos.TryGetValue(tramo.B,out var b))extremos[tramo.B]=b=new List<TramoZanjaFC>();
            a.Add(tramo);b.Add(tramo);
        }
        int mayor=0;
        foreach(var tramo in tramos.Values)
        {
            if(!pendientes.Remove(tramo.Clave))continue;
            int cuenta=0;
            cola.Enqueue(tramo);
            while(cola.Count>0)
            {
                var t=cola.Dequeue();cuenta++;
                foreach(var n in extremos[t.A])if(pendientes.Remove(n.Clave))cola.Enqueue(n);
                foreach(var n in extremos[t.B])if(pendientes.Remove(n.Clave))cola.Enqueue(n);
            }
            mayor=Mathf.Max(cuenta,mayor);
        }
        return mayor;
    }

    void DestruirZanjas()
    {
        if(mallaZanja)Destroy(mallaZanja);
        if(tierraRetirada)Destroy(tierraRetirada);
    }
}

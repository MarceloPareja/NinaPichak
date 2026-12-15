using System;
using System.Collections.Generic;
using UnityEngine;

public partial class PaisajeFC : MonoBehaviour {
    public int region,semilla;
    public const float Radio=205;
    float ox,oz;
    readonly List<Vector3> vs=new List<Vector3>();readonly List<Color> colores=new List<Color>();readonly List<int> tris=new List<int>();
    readonly List<Vector4> anclasVegetales=new List<Vector4>();
    Vector4 vegetalActual;
    System.Random rnd;
    float R(float min,float max)=>min+(float)rnd.NextDouble()*(max-min);
    float Ruido(float x,float z,float escala)=>Mathf.PerlinNoise(ox+x/escala,oz+z/escala);
    float baseClaro;
    public float Altura(float x,float z)=>AdaptarEntorno(x,z,Perfil(x,z));
    void Tri(Vector3 a,Vector3 b,Vector3 c,Color col,Vector3 viento=default){
        int i=vs.Count;vs.Add(a);vs.Add(b);vs.Add(c);tris.Add(i);tris.Add(i+1);tris.Add(i+2);
        Vector3 normal=Vector3.Cross(b-a,c-a).normalized;
        float shade=.62f+.43f*Mathf.Clamp01(Vector3.Dot(normal,new Vector3(-.42f,.74f,-.52f))*.75f+.27f);
        for(int k=0;k<3;k++){Color tono=col*shade; tono.a=viento[k]; colores.Add(tono);}
        anclasVegetales.Add(vegetalActual);anclasVegetales.Add(vegetalActual);anclasVegetales.Add(vegetalActual);
    }
    void Pico(Vector3 basePos,float radio,float altura,int lados,Color col,float giro){
        Vector3 top=basePos+Vector3.up*altura;
        for(int k=0;k<lados;k++){
            float a=giro+Mathf.PI*2*k/lados,b=giro+Mathf.PI*2*(k+1)/lados;
            var p=basePos+new Vector3(Mathf.Cos(a)*radio,0,Mathf.Sin(a)*radio);
            var q=basePos+new Vector3(Mathf.Cos(b)*radio,0,Mathf.Sin(b)*radio);
            Tri(q,p,top,col);Tri(basePos,p,q,col);
        }
    }
    public void Crear(int tipo,int seed,Material material,RelieveLocalFC datos,bool porFoco=false,Vector2? coordenadas=null){
        region=tipo;semilla=seed;entradaPorFoco=porFoco;rnd=new System.Random(seed);ox=R(5,900);oz=R(5,900);
        geografia=coordenadas.HasValue?GeografiaFocoFC.Para(coordenadas.Value):null;
        PrepararVarianteFoco();
        PrepararGeografia(datos);
        const int n=ResolucionSuelo;const float paso=2*RadioVisual/n;
        var grid=new Vector3[(n+1)*(n+1)];
        for(int j=0;j<=n;j++)for(int i=0;i<=n;i++){float x=-RadioVisual+i*paso,z=-RadioVisual+j*paso;grid[j*(n+1)+i]=new Vector3(x,Altura(x,z),z);}
        Color[] baseCol={Color.gray,new Color(.30f,.59f,.14f),new Color(.29f,.53f,.13f),new Color(.065f,.35f,.12f),new Color(.165f,.155f,.145f)};
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            int at=j*(n+1)+i;var p=grid[at];var b=grid[at+n+1];var c=grid[at+1];var d=grid[at+n+2];
            if((i+j)%2==0){
                TriTerreno(p,b,c,PaletaSuelo(p,b,c));TriTerreno(c,b,d,PaletaSuelo(c,b,d));
            }else{
                TriTerreno(p,b,d,PaletaSuelo(p,b,d));TriTerreno(p,d,c,PaletaSuelo(p,d,c));
            }
        }
                var colision=new Mesh{name="Suelo transitable",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        colision.SetVertices(vs);colision.SetTriangles(tris,0);colision.RecalculateBounds();gameObject.AddComponent<MeshCollider>().sharedMesh=colision;
        if(!ConstruirPanorama())HorizonteRegional(baseCol[tipo]);
        ConstruirAgua();
                // Hitos bajos dejan libre la parcela central para futuras herramientas.
        for(int k=0;k<8;k++){
            float a=k*Mathf.PI/4,x=Inicio.x+11f*Mathf.Cos(a),z=Inicio.y+11f*Mathf.Sin(a);
            if(EnAgua(x,z,Piso(x,z)) || CercaSenda(x,z,2.6f))continue;
            var hito=SueloVisual(x,z);
            Bloque(hito+Vector3.up*.19f,new Vector3(.21f,.38f,.21f),Madera);
            Bloque(hito+Vector3.up*.41f,new Vector3(.27f,.11f,.27f),new Color(.87f,.60f,.24f));
        }
        ConstruirRuta();
        Asentamiento();
        PrepararFuegoEscenico();
        ConstruirBaseIntervencion();
        SituarResguardo();
        ConstruirResguardo();
        PajonalCercano();
        VestirSuelo();
        VegetacionEscenica();

        PlantarBosque();
        DibujarFuegoEscenico();
        DibujarSombrasVegetacion();
        PrepararZanjas(material);
        PoblarFauna(material);
        PrepararPropagacion(material);
        var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.SetVertices(vs);mesh.SetColors(colores);mesh.SetTriangles(tris,0);mesh.RecalculateBounds();
        mesh.SetUVs(2,anclasVegetales);
        gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
        CrearPlanoMinimapa();
        vs.Clear();colores.Clear();tris.Clear();anclasVegetales.Clear();
    }
    public float Piso(float x,float z){
        const float paso=2*RadioVisual/ResolucionSuelo;
        int i=Mathf.FloorToInt((x+RadioVisual)/paso),j=Mathf.FloorToInt((z+RadioVisual)/paso);
        float a=i*paso-RadioVisual,b=j*paso-RadioVisual;
        float u=(x-a)/paso,v=(z-b)/paso,h=Altura(a,b),hx=Altura(a+paso,b),hz=Altura(a,b+paso),hd=Altura(a+paso,b+paso);
        float suelo=(i+j)%2==0
            ? (u+v<=1?h+(hx-h)*u+(hz-h)*v:hd+(hx-hd)*(1-v)+(hz-hd)*(1-u))
            : (u<=v?h+(hd-hz)*u+(hz-h)*v:h+(hx-h)*u+(hd-hx)*v);
        return Mathf.Max(suelo,0);
    }
        readonly Vector3[] recorte=new Vector3[6];
    void Borde(Vector3 a,Vector3 b,ref int n){
        var a2=new Vector2(a.x,a.z);var b2=new Vector2(b.x,b.z);
        bool dentro=a2.sqrMagnitude<=RadioVisual*RadioVisual;
        if(dentro)recorte[n++]=a;
        if(dentro==(b2.sqrMagnitude<=RadioVisual*RadioVisual))return;
        var v=b2-a2;float proj=Vector2.Dot(a2,v),disc=proj*proj-v.sqrMagnitude*(a2.sqrMagnitude-RadioVisual*RadioVisual);
        float t=(-proj+(dentro?1:-1)*Mathf.Sqrt(Mathf.Max(0,disc)))/v.sqrMagnitude;
        recorte[n++]=Vector3.Lerp(a,b,t);
    }
    void TriTerreno(Vector3 a,Vector3 b,Vector3 c,Color col){
        int n=0;Borde(a,b,ref n);Borde(b,c,ref n);Borde(c,a,ref n);
        for(int i=2;i<n;i++)Tri(recorte[0],recorte[i-1],recorte[i],col,-Vector3.one);
    }
}















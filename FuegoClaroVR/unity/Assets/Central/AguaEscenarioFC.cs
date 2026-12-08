using System.Collections.Generic;
using UnityEngine;

public partial class PaisajeFC
{
    readonly List<Vector3> verticesAgua=new List<Vector3>();
    readonly List<Vector2> uvAgua=new List<Vector2>();
    readonly List<int> carasAgua=new List<int>();
    Mesh mallaAgua;
    Material materialAgua;
    internal void AmbienteDelAgua(Color luz,Color horizonte)
    {
        if(!materialAgua)return;
        materialAgua.SetColor("_LuzAgua",luz);
        materialAgua.SetColor("_Horizonte",horizonte);
    }
    const float ZPuente=22;
    float puenteA,puenteB,puenteY;
    bool hayPuente;

    void ConstruirAgua()
    {
        if(!AguaOceano && region!=3)return;
        if(AguaOceano) MallaOceano();
        if(region==3)
        {
            MallaRio();
            PuenteRural();
        }
        mallaAgua=new Mesh{name=region==3?"Río vivo":"Mar vivo"};
        mallaAgua.SetVertices(verticesAgua);
        mallaAgua.SetUVs(0,uvAgua);
        mallaAgua.SetTriangles(carasAgua,0);
        mallaAgua.RecalculateBounds();
        var objeto=new GameObject(mallaAgua.name);
        objeto.transform.SetParent(transform,false);
        objeto.AddComponent<MeshFilter>().sharedMesh=mallaAgua;
        materialAgua=new Material(Resources.Load<Shader>("AguaRegional"));
        var cielo=RenderSettings.skybox;
        if(cielo&&cielo.HasProperty("_Horizonte"))materialAgua.SetColor("_Horizonte",cielo.GetColor("_Horizonte"));
        objeto.AddComponent<MeshRenderer>().sharedMaterial=materialAgua;
        verticesAgua.Clear();uvAgua.Clear();carasAgua.Clear();
    }

    int VerticeAgua(float x,float z,float y,float profundidad,bool corriente)
    {
        int i=verticesAgua.Count;
        verticesAgua.Add(new Vector3(x,y,z));
        uvAgua.Add(new Vector2(Mathf.Clamp01(profundidad),corriente?1:0));
        return i;
    }

    void CeldaAgua(int a,int b,int c,int d)
    {
        carasAgua.Add(a);carasAgua.Add(b);carasAgua.Add(c);
        carasAgua.Add(c);carasAgua.Add(b);carasAgua.Add(d);
    }

    void MallaOceano()
    {
        const int n=80;
        for(int j=0;j<=n;j++)
        for(int i=0;i<=n;i++)
        {
            float z=CoordenadaMar(j/(float)n),x=CoordenadaMar(i/(float)n);
            float dist=Mathf.Sqrt(x*x+z*z);
            float profundidad= dist>RadioVisual ? .92f : Mathf.InverseLerp(.36f,-2.15f,Altura(x,z));
            VerticeAgua(x,z,.025f,profundidad,false);
        }
        for(int j=0;j<n;j++)
        for(int i=0;i<n;i++)
        {
            int a=j*(n+1)+i;
            CeldaAgua(a,a+n+1,a+1,a+n+2);
        }
    }

    static float CoordenadaMar(float t)
    {
        float punto=2*t-1;
        return punto*(360+540*punto*punto*punto*punto);
    }

    void MallaRio()
    {
        const int largo=180, ancho=8;
        for(int j=0;j<=largo;j++)
        {
            float z=Mathf.Lerp(-297,297,j/(float)largo);
            float nivel=CotaRio(z);
            for(int i=0;i<=ancho;i++)
            {
                float lateral=Mathf.Lerp(-1f,1f,i/(float)ancho);
                float x=EjeRio(z)+(MitadRio(z)+2.4f)*lateral;
                VerticeAgua(x,z,nivel+.018f,Mathf.Clamp01(1-1.25f*Mathf.Abs(lateral)),true);
            }
        }
        for(int j=0;j<largo;j++)
        for(int i=0;i<ancho;i++)
        {
            int a=j*(ancho+1)+i;
            CeldaAgua(a,a+ancho+1,a+1,a+ancho+2);
        }
    }

    void PuenteRural()
    {
        float centro=EjeRio(ZPuente),mitad=MitadRio(ZPuente)+3.8f;
        puenteA=centro-mitad;puenteB=centro+mitad;puenteY=CotaRio(ZPuente)+1.25f;
        hayPuente=true;
        const float margen=5.5f;
        for(float x=puenteA-margen;x<puenteB+margen;x+=.47f)
        {
            float siguiente=x+.47f;
            Color tabla=Color.Lerp(new Color(.33f,.21f,.10f),new Color(.52f,.34f,.17f),R(0,1));
            Vector3 a=new Vector3(x,SuperficiePuente(x,ZPuente-1.35f),ZPuente-1.35f);
            Vector3 b=new Vector3(x,SuperficiePuente(x,ZPuente+1.35f),ZPuente+1.35f);
            Vector3 c=new Vector3(siguiente,SuperficiePuente(siguiente,ZPuente-1.35f),ZPuente-1.35f);
            Vector3 d=new Vector3(siguiente,SuperficiePuente(siguiente,ZPuente+1.35f),ZPuente+1.35f);
            Tri(a,b,c,tabla);Tri(c,b,d,tabla);
        }
        for(int lado=-1;lado<=1;lado+=2)
        {
            for(float x=puenteA;x<=puenteB;x+=2.4f)
                Bloque(new Vector3(x,puenteY+.46f,ZPuente+lado*1.33f),new Vector3(.14f,.96f,.15f),Madera);
            Bloque(new Vector3(centro,puenteY+.83f,ZPuente+lado*1.33f),new Vector3(2*mitad,.12f,.12f),Baranda);
        }
    }

    bool SobrePuente(float x,float z) => hayPuente && Mathf.Abs(z-ZPuente)<1.33f && x>puenteA-5.5f && x<puenteB+5.5f;

    float SuperficiePuente(float x,float z)
    {
        float fuerza=1-Mathf.SmoothStep(0,1,Mathf.Max(0,Mathf.Max(puenteA-x,x-puenteB))/5.5f);
        return Mathf.Lerp(Piso(x,z)+.036f,Mathf.Max(Piso(x,z)+.03f,puenteY),fuerza);
    }

    public float PisoCaminar(float x,float z)=>SobrePuente(x,z)?SuperficiePuente(x,z):Piso(x,z)-RebajeAlCaminar(x,z);
}

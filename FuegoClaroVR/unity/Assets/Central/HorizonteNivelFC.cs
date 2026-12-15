using UnityEngine;

public partial class PaisajeFC
{
    public const float RadioPanorama=48000;
    Mesh mallaPanorama;
    Material materialPanorama;
    public bool TienePanorama=>mallaPanorama;
    public float? RumboPanorama { get; private set; }

    bool ConstruirPanorama()
    {
        if(geografia==null)return false;
        var shader=Resources.Load<Shader>("HorizonteGeografico");
        if(!shader)return false;

        const int lados=320,anillos=80;
        const float borde=RadioVisual-2;
        var vertices=new Vector3[lados*(anillos+1)];
        var coloresPanorama=new Color32[vertices.Length];
        var caras=new int[lados*anillos*6];
        float nivel=tieneAgua?0:Altura(0,0)-ElevacionFoco;
        float ojo=Piso(Inicio.x,Inicio.y)+1.7f;
        float amplitud=Mathf.Log(RadioPanorama/borde);
        float mejorVista=0;
        for(int i=0;i<lados;i++)
        {
            float a=i*Mathf.PI*2/lados;
            var direccion=new Vector2(Mathf.Sin(a),Mathf.Cos(a));
            Vector2 entrada=direccion*borde;
            float local=Altura(entrada.x,entrada.y)-.14f;
            var puntoBorde=new Vector3(entrada.x,local,entrada.y);
            var tonoLocal=PaletaSuelo(puntoBorde,puntoBorde+Vector3.forward,puntoBorde+Vector3.right);
            float horizonte=-100;
            for(float paso=18;paso<borde;paso+=18)
            {
                Vector2 cercano=Inicio+direccion*paso;
                if(cercano.sqrMagnitude>=borde*borde)break;
                horizonte=Mathf.Max(horizonte,(Altura(cercano.x,cercano.y)-ojo)/paso);
            }
            for(int j=0;j<=anillos;j++)
            {
                float d=borde*Mathf.Exp(amplitud*j/anillos);
                Vector2 p=direccion*d;
                float elevacion=geografia.Elevacion(p.x,p.y);
                byte clase=geografia.Cobertura(p.x,p.y);
                float mezcla=Mathf.SmoothStep(0,1,Mathf.InverseLerp(borde,1200,d));
                // La caída respecto a la tangente local importa en los perfiles más lejanos.
                float y=Mathf.Lerp(local,nivel+elevacion-d*d/(2*6371000f),mezcla);
                int k=j*lados+i;
                vertices[k]=new Vector3(p.x,y,p.y);
                coloresPanorama[k]=Color.Lerp(tonoLocal,GeografiaFocoFC.Tono(clase,elevacion,region),mezcla);

                Vector2 visual=p-Inicio;
                float angulo=(y-ojo)/visual.magnitude;
                float vista=angulo*Mathf.Lerp(1,.45f,Mathf.InverseLerp(5000,32000,d));
                if(clase==GeografiaFocoFC.Nieve && d>=1200 && d<34000 && angulo>horizonte+.0015f && vista>mejorVista+.0001f)
                {
                    mejorVista=vista;
                    RumboPanorama=Mathf.Atan2(visual.x,visual.y)*Mathf.Rad2Deg;
                }
                horizonte=Mathf.Max(horizonte,angulo);

                if(j==anillos)continue;
                int siguiente=j*lados+(i+1)%lados,b=k+lados,c=siguiente+lados,t=k*6;
                caras[t]=k;caras[t+1]=b;caras[t+2]=siguiente;
                caras[t+3]=siguiente;caras[t+4]=b;caras[t+5]=c;
            }
        }
        mallaPanorama=new Mesh{name="Panorama geográfico · Mapzen y ESA"};
        mallaPanorama.vertices=vertices;
        mallaPanorama.colors32=coloresPanorama;
        mallaPanorama.triangles=caras;
        mallaPanorama.RecalculateNormals();
        mallaPanorama.RecalculateBounds();
        mallaPanorama.UploadMeshData(true);
        var objeto=new GameObject(mallaPanorama.name);
        objeto.transform.SetParent(transform,false);
        objeto.AddComponent<MeshFilter>().sharedMesh=mallaPanorama;
        materialPanorama=new Material(shader);
        objeto.AddComponent<MeshRenderer>().sharedMaterial=materialPanorama;
        return true;
    }

    internal void AmbienteDelPanorama(Color luz,Color cielo,Vector4 brumaLocal,float lluvia,float humo)
    {
        if(!materialPanorama)return;
        materialPanorama.SetColor("_Luz",luz);
        materialPanorama.SetColor("_Cielo",cielo);
        materialPanorama.SetVector("_BrumaLocal",brumaLocal);
        materialPanorama.SetFloat("_Visibilidad",Mathf.Lerp(Mathf.Lerp(42000,11000,lluvia),360,humo));
    }

    void HorizonteRegional(Color tierra)
    {
        const int lados=144, anillos=6;
        const float fondo=545;
        for(int i=0;i<lados;i++)
        {
            float a=i*Mathf.PI*2/lados,b=(i+1)*Mathf.PI*2/lados;
            var u=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            var v=new Vector2(Mathf.Cos(b),Mathf.Sin(b));
            float hu=Altura(u.x*(RadioVisual-1.2f),u.y*(RadioVisual-1.2f))-.08f;
            float hv=Altura(v.x*(RadioVisual-1.2f),v.y*(RadioVisual-1.2f))-.08f;
            float fondoU=hu>0?hu*.65f:hu,fondoV=hv>0?hv*.65f:hv;
            for(int j=0;j<anillos;j++)
            {
                float t=j/(float)anillos,s=(j+1f)/anillos;
                float ra=Mathf.Lerp(RadioVisual-2.2f,fondo,t),rb=Mathf.Lerp(RadioVisual-2.2f,fondo,s);
                var p=new Vector3(u.x*ra,Mathf.Lerp(hu,fondoU,t),u.y*ra);
                var q=new Vector3(v.x*ra,Mathf.Lerp(hv,fondoV,t),v.y*ra);
                var r=new Vector3(u.x*rb,Mathf.Lerp(hu,fondoU,s),u.y*rb);
                var w=new Vector3(v.x*rb,Mathf.Lerp(hv,fondoV,s),v.y*rb);
                Color col=AguaOceano&&Mathf.Min(hu,hv)<1.6f?new Color(.70f,.59f,.39f):tierra;
                Tri(p,q,r,col);Tri(q,w,r,col);
            }
        }
    }
}



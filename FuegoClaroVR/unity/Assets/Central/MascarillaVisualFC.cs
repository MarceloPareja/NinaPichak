using System.Collections.Generic;
using UnityEngine;

static class MascarillaVisualFC
{
    static readonly Color Caucho=new Color(.085f,.13f,.15f);
    static readonly Color Carcasa=new Color(.24f,.67f,.71f);
    static readonly Color Metal=new Color(.63f,.77f,.80f);
    static readonly Color Naranja=new Color(.94f,.56f,.22f);

    public static Transform Crear(Transform padre,Vector3 posicion,Quaternion giro,Material material)
    {
        var objeto=new GameObject("Mascarilla filtrante");
        objeto.transform.SetParent(padre,false);
        objeto.transform.SetLocalPositionAndRotation(posicion,giro);
        objeto.transform.localScale=Vector3.one*1.18f;

        var malla=new Piezas();
        var forma=new[]{
            new Vector2(.170f,.020f),new Vector2(.158f,.073f),new Vector2(.106f,.106f),new Vector2(.050f,.130f),
            new Vector2(0,.151f),new Vector2(-.050f,.130f),new Vector2(-.106f,.106f),new Vector2(-.158f,.073f),
            new Vector2(-.170f,.020f),new Vector2(-.143f,-.063f),new Vector2(-.086f,-.118f),new Vector2(0,-.130f),
            new Vector2(.086f,-.118f),new Vector2(.143f,-.063f)
        };
        malla.Perfil(forma,Vector3.zero,Quaternion.identity,new[]{-.045f,-.016f,.012f,.070f,.124f},
            new[]{.91f,1.07f,1f,.85f,.58f},new[]{Caucho,Caucho,Carcasa,Carcasa});

        for(int lado=-1;lado<=1;lado+=2)
        {
            Vector3 centro=new Vector3(.145f*lado,-.046f,.067f);
            Quaternion orientacion=Quaternion.Euler(14,38*lado,0);
            malla.Circular(centro,orientacion,new[]{-.014f,.015f,.031f,.062f,.074f},
                new[]{.065f,.085f,.090f,.082f,.069f},new[]{Caucho,Metal,Naranja,Metal});
            Vector3 cara=centro+orientacion*new Vector3(0,0,.075f);
            malla.Circular(cara,orientacion,new[]{0,.008f,.013f},
                new[]{.063f,.061f,.051f},new[]{Caucho,Caucho});
            for(int i=0;i<6;i++)
            {
                float a=i*Mathf.PI/3;
                Vector3 ranura=cara+orientacion*new Vector3(Mathf.Cos(a)*.031f,Mathf.Sin(a)*.031f,.015f);
                malla.Circular(ranura,orientacion,new[]{0,.002f},new[]{.0065f,.0065f},new[]{Metal});
            }
        }
        var frontal=new Vector3(0,-.028f,.128f);
        malla.Circular(frontal,Quaternion.identity,new[]{0,.012f,.024f},
            new[]{.051f,.048f,.039f},new[]{Metal,Caucho});
        for(int i=-1;i<=1;i++)
        {
            Vector3 centro=frontal+new Vector3(0,i*.014f,.025f);
            malla.Cinta(new[]{centro+Vector3.left*.025f,centro+Vector3.right*.025f},.007f,.004f,Metal*.72f);
        }
        malla.Cinta(new[]{new Vector3(-.177f,.065f,-.025f),new Vector3(-.226f,.086f,-.122f),
            new Vector3(-.148f,.097f,-.208f),new Vector3(0,.106f,-.240f),new Vector3(.148f,.097f,-.208f),
            new Vector3(.226f,.086f,-.122f),new Vector3(.177f,.065f,-.025f)},.023f,.010f,Caucho);
        malla.Cinta(new[]{new Vector3(-.166f,-.050f,-.031f),new Vector3(-.209f,-.077f,-.126f),
            new Vector3(-.130f,-.095f,-.217f),new Vector3(0,-.104f,-.249f),new Vector3(.130f,-.095f,-.217f),
            new Vector3(.209f,-.077f,-.126f),new Vector3(.166f,-.050f,-.031f)},.026f,.012f,Caucho);
        objeto.AddComponent<MeshFilter>().sharedMesh=malla.Terminar();
        objeto.AddComponent<MeshRenderer>().sharedMaterial=material;
        return objeto.transform;
    }

    sealed class Piezas
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Color> colores=new List<Color>();
        readonly List<int> indices=new List<int>();

        void Tri(Vector3 a,Vector3 b,Vector3 c,Color color)
        {
            float luz=Vector3.Dot(Vector3.Cross(b-a,c-a).normalized,new Vector3(-.30f,.74f,.60f));
            color*=Mathf.Lerp(.68f,1,Mathf.Clamp01(.54f+luz*.54f));
            int inicio=vertices.Count;
            vertices.Add(a);vertices.Add(b);vertices.Add(c);
            colores.Add(color);colores.Add(color);colores.Add(color);
            indices.Add(inicio);indices.Add(inicio+1);indices.Add(inicio+2);
        }

        public void Circular(Vector3 centro,Quaternion giro,float[] profundidades,float[] radios,Color[] tonos)
        {
            var forma=new Vector2[12];
            for(int i=0;i<forma.Length;i++)
            {
                float a=i*Mathf.PI*2/forma.Length;
                forma[i]=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            }
            Perfil(forma,centro,giro,profundidades,radios,tonos);
        }

        public void Perfil(Vector2[] forma,Vector3 centro,Quaternion giro,float[] profundidades,float[] radios,Color[] tonos)
        {
            Vector3 Vertice(int lado,int anillo)
            {
                Vector2 p=forma[lado]*radios[anillo];
                return centro+giro*new Vector3(p.x,p.y,profundidades[anillo]);
            }
            int ultimo=radios.Length-1;
            for(int i=0;i<forma.Length;i++)
            {
                int siguiente=(i+1)%forma.Length;
                for(int j=0;j<ultimo;j++)
                {
                    Vector3 a=Vertice(i,j),b=Vertice(siguiente,j),c=Vertice(i,j+1),d=Vertice(siguiente,j+1);
                    Tri(a,b,c,tonos[j]);Tri(b,d,c,tonos[j]);
                }
                Tri(centro+giro*Vector3.forward*profundidades[0],Vertice(siguiente,0),Vertice(i,0),tonos[0]);
                Tri(centro+giro*Vector3.forward*profundidades[ultimo],Vertice(i,ultimo),Vertice(siguiente,ultimo),tonos[ultimo-1]);
            }
        }

        public void Cinta(Vector3[] puntos,float ancho,float espesor,Color tono)
        {
            var forma=new[]{new Vector2(-.5f,-.5f),new Vector2(.5f,-.5f),new Vector2(.5f,.5f),new Vector2(-.5f,.5f)};
            for(int i=0;i<forma.Length;i++)forma[i]=new Vector2(forma[i].x*espesor,forma[i].y*ancho);
            for(int i=0;i<puntos.Length-1;i++)
            {
                Vector3 eje=puntos[i+1]-puntos[i];
                Perfil(forma,puntos[i],Quaternion.LookRotation(eje,Vector3.up),new[]{0,eje.magnitude},
                    new[]{1f,1f},new[]{tono});
            }
        }

        public Mesh Terminar()
        {
            var mesh=new Mesh{name="Respirador con filtros, válvula y correas"};
            mesh.SetVertices(vertices);mesh.SetColors(colores);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
            return mesh;
        }
    }
}

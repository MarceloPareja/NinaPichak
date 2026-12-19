using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class GuardiaFC
{
    Material placaMaterial,materialBaliza;
    Mesh mallaBaliza,mallaGrupo;
    const float TamanoBaliza=.034f;
    Transform placaAtlas;
    MaterialPropertyBlock tonoBaliza;

    void AjustarPlacaAtlas()
    {
        if(!placaAtlas)
        {
            var placa=GameObject.CreatePrimitive(PrimitiveType.Quad);
            placa.name="Plano opaco de proyección";
            placa.GetComponent<Collider>().enabled=false;
            placaAtlas=placa.transform;placaAtlas.SetParent(contenido,false);
            placaAtlas.localRotation=Quaternion.Euler(90,0,0);
            placaMaterial=new Material(Resources.Load<Shader>("ProyeccionAtlas"));
            placaMaterial.SetFloat("_Placa",1);
            var r=placa.GetComponent<Renderer>();r.sharedMaterial=placaMaterial;r.shadowCastingMode=ShadowCastingMode.Off;
        }
        Vector3 centroPlaca=limitesAtlas.center;
        centroPlaca.y=limitesAtlas.min.y-.040f/escala;
        placaAtlas.localPosition=centroPlaca;
        placaAtlas.localScale=new Vector3(limitesAtlas.size.x+.32f/escala,limitesAtlas.size.z+.31f/escala,1);
    }

    GameObject CrearBaliza(DeteccionFC deteccion,Vector3 posicion)
    {
        if(!materialBaliza)materialBaliza=new Material(Resources.Load<Shader>("BalizaAtlas"));
        if(!mallaBaliza)mallaBaliza=GeometriaBaliza(false);
        var go=Nodo("Señal FIRMS "+deteccion.id,contenido).gameObject;
        go.transform.localPosition=posicion;
        var volumen=go.AddComponent<BoxCollider>();
        volumen.center=new Vector3(0,.55f,0);volumen.size=new Vector3(1.72f,1.60f,1.72f);
        go.AddComponent<MeshFilter>().sharedMesh=mallaBaliza;
        var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=materialBaliza;r.shadowCastingMode=ShadowCastingMode.Off;
        IluminarBaliza(go,deteccion,false);
        return go;
    }

    void MostrarAgrupacion(GameObject baliza)
    {
        if(!mallaGrupo)mallaGrupo=GeometriaBaliza(true);
        baliza.GetComponent<MeshFilter>().sharedMesh=mallaGrupo;
    }

    void IluminarBaliza(GameObject nodo,DeteccionFC de,bool seleccionada)
    {
        if(!nodo||de==null)return;
        tonoBaliza??=new MaterialPropertyBlock();
        Color tono=de.sensor=="MODIS"?new Color(1,.76f,.26f):new Color(1,.38f,.32f);
        if(seleccionada)tono=new Color(.31f,1,.89f);
        tonoBaliza.SetColor("_ColorSenal",tono);
        nodo.GetComponent<Renderer>().SetPropertyBlock(tonoBaliza);
        nodo.transform.localScale=Vector3.one*((seleccionada?.047f:TamanoBaliza)/(escala*Mathf.Pow(1.5f,NivelAgrupacion)));
    }

    void DestruirProyectorAtlas()
    {
        if(placaMaterial)Destroy(placaMaterial);
        if(materialBaliza)Destroy(materialBaliza);
        if(mallaBaliza)Destroy(mallaBaliza);
        if(mallaGrupo)Destroy(mallaGrupo);
    }

    static Mesh GeometriaBaliza(bool agrupada)
    {
        var vertices=new List<Vector3>();var color=new List<Color>();var tris=new List<int>();
        var sombra=new Color(.07f,0,0);
        var luz=new Color(1,0,0);
        var punta=new Color(1,.47f,0);
        void Cara(Vector3 a,Vector3 b,Vector3 c,Color col)
        {
            int i=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);
            color.Add(col);color.Add(col);color.Add(col);tris.Add(i);tris.Add(i+1);tris.Add(i+2);
        }
        Vector3 Polo(int i,float radio,float alto,int lados)
        {
            float a=(i+.5f)*2*Mathf.PI/lados;
            return new Vector3(Mathf.Cos(a)*radio,alto,Mathf.Sin(a)*radio);
        }
        void Aro(float borde,float interior,float alto,int segmentos,Color tono,bool abierto=false)
        {
            for(int i=0;i<segmentos;i++)
            {
                if(abierto&&i%4==3)continue;
                Vector3 a=Polo(i,borde,alto,segmentos),b=Polo(i+1,borde,alto,segmentos);
                Vector3 c=Polo(i,interior,alto,segmentos),d=Polo(i+1,interior,alto,segmentos);
                Cara(a,c,b,tono);Cara(b,c,d,tono);
            }
        }
        Aro(.76f,.43f,0,16,sombra);
        Aro(.69f,.58f,.022f,16,luz,true);
        if(agrupada)Aro(.92f,.83f,.029f,16,luz,true);
        Aro(.20f,.10f,.027f,8,punta);
        for(int i=0;i<4;i++)
        {
            Vector3 a=Polo(i,.38f,.66f,4),b=Polo(i+1,.38f,.66f,4);
            Cara(a,b,Vector3.up*1.06f,punta);
            Cara(b,a,Vector3.up*.24f,i%2==0?luz:new Color(.66f,0,0));
            Vector3 t=Polo(i,.063f,.28f,4),v=Polo(i+1,.063f,.28f,4);
            Vector3 p=Polo(i,.052f,.02f,4),q=Polo(i+1,.052f,.02f,4);
            Cara(t,v,p,luz);Cara(v,q,p,luz);
        }
        var mesh=new Mesh{name=agrupada?"Baliza de grupo":"Baliza de detección"};
        mesh.SetVertices(vertices);mesh.SetColors(color);mesh.SetTriangles(tris,0);mesh.RecalculateBounds();
        return mesh;
    }
}

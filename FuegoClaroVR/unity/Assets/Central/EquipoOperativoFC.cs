using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

static class EquipoOperativoFC
{
    static readonly Dictionary<string,Mesh> Mallas=new Dictionary<string,Mesh>();
    static Material material;

    public static Transform Modelo(string nombre,Transform padre,Vector3 posicion,Quaternion giro,float escala=1)
    {
        if(!Mallas.TryGetValue(nombre,out var mesh)||!mesh)
        {
            var fuente=Resources.Load<TextAsset>("EquipoOperativo/"+nombre);
            if(!fuente)return null;
            using var lector=new BinaryReader(new MemoryStream(fuente.bytes));
            int n=lector.ReadInt32()*3;
            var vertices=new Vector3[n];
            var colores=new Color[n];
            var indices=new int[n];
            bool pala=nombre=="Pala";
            for(int i=0;i<n;i+=3)
            {
                var color=new Color(lector.ReadSingle(),lector.ReadSingle(),lector.ReadSingle(),1);
                for(int j=i;j<i+3;j++)
                {
                    vertices[j]=new Vector3(lector.ReadSingle(),lector.ReadSingle(),lector.ReadSingle());
                    indices[j]=j;
                }
                if(pala)
                {
                    float altura=(vertices[i].y+vertices[i+1].y+vertices[i+2].y)/3;
                    color=altura>.805f?new Color(.49f,.65f,.72f):altura>.729f?new Color(.24f,.33f,.38f):
                        altura<.135f?new Color(.97f,.56f,.19f):new Color(.65f,.38f,.19f);
                    for(int j=i;j<i+3;j++)vertices[j]=new Vector3(-vertices[j].x,1-vertices[j].y,vertices[j].z);
                }
                var normal=Vector3.Cross(vertices[i+1]-vertices[i],vertices[i+2]-vertices[i]).normalized;
                color*=.67f+.33f*Mathf.Clamp01(.52f+Vector3.Dot(normal,new Vector3(.22f,.84f,-.44f))*.50f);
                for(int j=i;j<i+3;j++)colores[j]=color;
            }
            mesh=new Mesh{name=nombre,vertices=vertices,colors=colores,triangles=indices};
            mesh.RecalculateBounds();
            Mallas[nombre]=mesh;
        }
        if(!material)material=new Material(Resources.Load<Shader>("EquipoFacetado"));
        var obj=new GameObject(nombre);
        obj.transform.SetParent(padre,false);
        obj.transform.SetLocalPositionAndRotation(posicion,giro);
        obj.transform.localScale=Vector3.one*escala;
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        return obj.transform;
    }
}

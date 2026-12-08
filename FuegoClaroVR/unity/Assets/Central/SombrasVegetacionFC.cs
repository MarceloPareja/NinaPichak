using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public partial class PaisajeFC
{
    readonly List<Vector3> apoyosSombra=new List<Vector3>();
    readonly List<Color> tonosSombra=new List<Color>();
    readonly List<int> carasSombra=new List<int>();
    Mesh mallaSombra;
    Material materialSombra;

    void SombraVegetal(Vector3 p,float radio)
    {
        if((new Vector2(p.x,p.z)-Inicio).sqrMagnitude>134*134)return;
        float x=p.x+radio*.24f,z=p.z+radio*.19f;
        ManchaSuelo(x,z,radio,10,new Color(.052f,.085f,.064f,.30f),0);
    }

    void ManchaSuelo(float x,float z,float radio,int lados,Color sombra,float irregular)
    {
        int centro=apoyosSombra.Count;
        apoyosSombra.Add(SueloVisual(x,z)+Vector3.up*.11f);
        tonosSombra.Add(sombra);
        sombra.a=0;
        for(int i=0;i<lados;i++)
        {
            float a=i*2*Mathf.PI/lados;
            float forma=radio*(1+irregular*Mathf.Sin(3*a+faseAgua));
            var borde=SueloVisual(x+Mathf.Cos(a)*forma*1.18f,z+Mathf.Sin(a)*forma*.86f);
            apoyosSombra.Add(borde+Vector3.up*.12f);
            tonosSombra.Add(sombra);
            carasSombra.Add(centro);carasSombra.Add(centro+1+(i+1)%lados);carasSombra.Add(centro+1+i);
        }
    }

    void DibujarSombrasVegetacion()
    {
        if(apoyosSombra.Count==0)return;
        var shader=Resources.Load<Shader>("SombraVegetacion");
        if(!shader)return;
        mallaSombra=new Mesh{name="Sombras del follaje"};
        mallaSombra.SetVertices(apoyosSombra);
        mallaSombra.SetColors(tonosSombra);
        mallaSombra.SetTriangles(carasSombra,0);
        var objeto=new GameObject(mallaSombra.name);
        objeto.transform.SetParent(transform,false);
        objeto.AddComponent<MeshFilter>().sharedMesh=mallaSombra;
        var renderer=objeto.AddComponent<MeshRenderer>();
        materialSombra=new Material(shader);
        renderer.sharedMaterial=materialSombra;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        apoyosSombra.Clear();tonosSombra.Clear();carasSombra.Clear();
    }
}

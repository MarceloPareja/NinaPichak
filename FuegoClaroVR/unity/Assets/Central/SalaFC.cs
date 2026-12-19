using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable] public class ProvinciaFC { public string region; public float[] vertices; }
[Serializable] public class TerritorioFC { public ProvinciaFC[] shapes; }
[Serializable] public class DeteccionFC { public string id, province, sensor, region_id, acq_date, confidence_level, acq_time_local; public float longitude, latitude; }
[Serializable] public class DatosFC { public DeteccionFC[] data; public MetaFC meta; public PaginacionFC pagination; }
[Serializable] public class MetaFC { public string data_mode; public PeriodoFC period; }
[Serializable] public class PeriodoFC { public string start,end; }
[Serializable] public class PaginacionFC { public int offset; public bool truncated; }

public class SalaFC : MonoBehaviour {
    public TextMesh lectura, fuente;
    public Transform puesto;
    public Camera vista;
    public Material punto, seleccionado;
    readonly Dictionary<string,Material> materiales = new Dictionary<string,Material>();
    public static Vector3 Lugar(float lon,float lat) {
        if(lon < -85) return new Vector3((lon+90.2f)*.38f-1.4f,1.027f,(lat+.6f)*.38f+.12f);
        return new Vector3((lon+78.4f)*.36f+.4f,1.027f,(lat+1.8f)*.36f);
    }
    public Material Tinta(string hex) {
        if(materiales.TryGetValue(hex,out var m)) return m;
        ColorUtility.TryParseHtmlString("#"+hex,out var color);
        m=new Material(Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Standard"));
        m.color=color; m.name="FC_"+hex; materiales[hex]=m;
        return m;
    }
    GameObject Forma(string n,PrimitiveType tipo,Vector3 pos,Vector3 tam,string color) {
        var go=GameObject.CreatePrimitive(tipo); go.name=n; go.transform.SetParent(transform);
        go.transform.position=pos; go.transform.localScale=tam; go.GetComponent<Renderer>().sharedMaterial=Tinta(color);
        return go;
    }
    GameObject Caja(string n,float x,float y,float z,float w,float h,float d,string c) =>
        Forma(n,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),c);
    TextMesh Texto(string t,Vector3 pos,float altura,string c,bool horizontal=false) {
        var go=new GameObject("Rotulo "+t); go.transform.SetParent(transform); go.transform.position=pos;
        if(horizontal) go.transform.rotation=Quaternion.Euler(90,0,0);
        var txt=go.AddComponent<TextMesh>(); txt.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); txt.GetComponent<MeshRenderer>().sharedMaterial=txt.font.material; txt.text=t; txt.characterSize=altura*.20f; txt.fontSize=72;
        txt.anchor=TextAnchor.MiddleCenter; txt.alignment=TextAlignment.Center;
        ColorUtility.TryParseHtmlString("#"+c,out Color col); txt.color=col;
        return txt;
    }
    void Mapa() {
        var regiones=JsonUtility.FromJson<TerritorioFC>(Resources.Load<TextAsset>("territorio").text);
        int indice=0;
        foreach(var p in regiones.shapes) {
            var v=new List<Vector3>(); var tr=new List<int>();
            for(int i=0;i<p.vertices.Length;i+=8) {
                int n=v.Count;
                for(int j=0;j<8;j+=2) v.Add(new Vector3(p.vertices[i+j],1.02f,p.vertices[i+j+1]));
                tr.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
            }
            var mesh=new Mesh {name="Provincia"+indice++}; mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(v); mesh.SetTriangles(tr,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var go=new GameObject(mesh.name); go.transform.SetParent(transform); go.AddComponent<MeshFilter>().sharedMesh=mesh;
            string c=p.region=="sierra"?"99B992":p.region=="costa"?"4CAEA4":p.region=="amazonia"?"518C78":"A9C6AB";
            go.AddComponent<MeshRenderer>().sharedMaterial=Tinta(c);
        }
    }
    public void Construir() {
        Caja("Suelo",0,-.1f,0,12,.2f,11,"26353C");
        Caja("Muro norte",0,2.5f,5,12,5,.25f,"36494E");
        Caja("Muro sur",0,2.5f,-5,12,5,.25f,"39494B");
        for(int s=-1;s<=1;s+=2) {
            Caja("Muro lateral",5.9f*s,2.5f,0,.2f,5,10,"34434A");
            Caja("Franja de guardia",5.77f*s,1.4f,0,.04f,.22f,10,"CD4935");
            for(int z=-4;z<=4;z+=2) {
                Caja("Viga",5.64f*s,2.5f,z,.21f,5,.18f,"182A34");
                Caja("Banda de suelo",4.65f*s,.012f,z,.08f,.02f,1.5f,"E3AA52");
            }
        }
        Caja("Techo",0,5,0,12,.15f,10,"24333B");
        for(int z=-4;z<=4;z+=2) {
            Caja("Travesaño",0,4.75f,z,12,.22f,.18f,"162831");
            Caja("Luminaria",0,4.61f,z,3.6f,.04f,.13f,"E9F4E2");
        }
        Caja("Panel principal",0,2.85f,4.76f,6.8f,2.65f,.17f,"142730");
        Caja("Línea de mando",0,4.07f,4.63f,6.55f,.05f,.04f,"EA6748");
        Texto("FUEGO CLARO",new Vector3(0,3.5f,4.60f),.25f,"F0EFE3");
        Texto("CENTRAL DE OPERACIONES   /   ECUADOR",new Vector3(0,3.02f,4.60f),.080f,"8FCEBD");
        lectura=Texto("Seleccione una señal en la mesa",new Vector3(0,2.42f,4.60f),.09f,"FFE2AB");
        fuente=Texto("Archivo histórico   /   NASA FIRMS",new Vector3(0,1.87f,4.60f),.057f,"BBD6D5");
        for(int i=0;i<4;i++) {
            float x=-5.15f+i*.68f;
            Caja("Armario de dotación",x,1.15f,4.42f,.64f,2.3f,.75f,"9F4137");
            Caja("Puerta",x,1.16f,4.02f,.56f,2.12f,.05f,"C35342");
            for(int k=0;k<3;k++) Caja("Rejilla",x,1.91f-k*.08f,3.982f,.33f,.024f,.02f,"492F33");
            Caja("Tirador",x+.18f,1.1f,3.965f,.04f,.2f,.035f,"E2BB86");
        }
        for(int i=0;i<3;i++) {
            float x=3.65f+i*.64f;
            Forma("Botella de intervención",PrimitiveType.Cylinder,new Vector3(x,.65f,4.1f),new Vector3(.35f,.62f,.35f),"BB4537");
            Caja("Válvula",x,1.34f,4.1f,.22f,.13f,.1f,"EDB759");
            Caja("Etiqueta",x,.78f,3.925f,.2f,.25f,.03f,"E8DEBD");
        }
        Caja("Pie de mesa",0,.45f,0,3.4f,.88f,1.65f,"32474C");
        Caja("Canto de mesa",0,.915f,0,4.9f,.18f,3.12f,"C35D41");
        Caja("Océano Pacífico",0,1.006f,0,4.83f,.023f,3.06f,"193740");
        for(int i=-9;i<=9;i++) Caja("Meridiano",i*.25f,1.019f,0,.006f,.001f,2.95f,"294951");
        for(int i=-5;i<=5;i++) Caja("Paralelo",0,1.019f,i*.25f,4.76f,.001f,.006f,"294951");
        for(int i=0;i<2;i++){
            float z=-1.8f+i*2.6f;
            var rueda=Forma("Carrete de manguera",PrimitiveType.Cylinder,new Vector3(-5.43f,1.73f,z),new Vector3(1.1f,.14f,1.1f),"AD4538");
            rueda.transform.rotation=Quaternion.Euler(0,0,90);
            for(int k=0;k<4;k++){
                float diam=.93f-k*.18f;
                var aro=Forma("Espiral de manguera",PrimitiveType.Cylinder,new Vector3(-5.26f+k*.014f,1.73f,z),new Vector3(diam,.019f,diam),k%2==0?"CC9651":"6A573F");
                aro.transform.rotation=rueda.transform.rotation;
            }
        }
        for(int i=0;i<4;i++){
            float z=-2.8f+1.55f*i;
            Caja("Ventana interior",5.73f,2.73f,z,.1f,1.4f,1.47f,"172A35");
            Caja("Cristal",5.65f,2.73f,z,.045f,1.24f,1.32f,"59828B");
            Caja("Marco",5.60f,2.65f,z,.035f,.044f,1.32f,"29434A");
        }
        Mapa();
        Texto("GALÁPAGOS",new Vector3(-1.54f,1.03f,-.48f),.065f,"C6DDD4",true);
        Texto("ECUADOR   /   MESA DE ANÁLISIS",new Vector3(-1.20f,1.03f,-1.31f),.056f,"ECEDDE",true);
        string[] nombres={"TODOS","VIIRS","MODIS","ACTUALIZAR"};
        for(int i=0;i<nombres.Length;i++) {
            float x=-1.74f+i*1.16f;
            var b=Caja("Orden_"+nombres[i],x,.96f,-1.72f,1.09f,.10f,.28f,i==3?"984831":"29565A");
            Texto(nombres[i],new Vector3(x,1.013f,-1.72f),.064f,"FAF2D7",true);
        }
        punto=Tinta("FF9F42"); seleccionado=Tinta("FFF393");
        puesto=new GameObject("Origen de observación").transform; puesto.SetParent(transform); puesto.position=new Vector3(0,0,-4.15f);
        vista=new GameObject("Visor").AddComponent<Camera>(); vista.transform.SetParent(puesto,false);
        vista.transform.localPosition=new Vector3(0,1.72f,0); vista.transform.localRotation=Quaternion.Euler(8,0,0);
        vista.nearClipPlane=.025f; vista.tag="MainCamera"; vista.gameObject.AddComponent<AudioListener>();
        var luz=new GameObject("Luz de guardia").AddComponent<Light>(); luz.transform.SetParent(transform);
        luz.type=LightType.Directional; luz.intensity=1.1f; luz.transform.rotation=Quaternion.Euler(45,30,0);
    }
}




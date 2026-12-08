using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

[Serializable] public class CeldaFC { public float lon,lat,p; public string level,province; }
[Serializable] public class HorizonteFC { public int days; public string date,version; public CeldaFC[] cells; }
[Serializable] public class RiesgoFC { public HorizonteFC[] layers; }

public class RelieveFC {
    public int w,h; public float west,south,step; public short[] alturas; public byte[] regiones;
    public RelieveFC(string nombre){
        using(var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>(nombre).bytes))){
            w=r.ReadInt32();h=r.ReadInt32();west=r.ReadSingle();south=r.ReadSingle();step=r.ReadSingle();
            alturas=new short[w*h];regiones=new byte[w*h];
            for(int i=0;i<alturas.Length;i++){alturas[i]=r.ReadInt16();regiones[i]=r.ReadByte();}
        }
    }
    public static Vector3 Pos(float lon,float lat,float altura){
        var p=SalaFC.Lugar(lon,lat); p.y=altura*.000055f;return p;
    }
    public float Elev(float lon,float lat){
        var x=Mathf.Clamp((lon-west)/step,0,w-1.001f);var y=Mathf.Clamp((lat-south)/step,0,h-1.001f);
        int i=(int)x+w*(int)y;
        return Mathf.Lerp(Mathf.Lerp(alturas[i],alturas[i+1],x%1),Mathf.Lerp(alturas[i+w],alturas[i+w+1],x%1),y%1);
    }
    public static int Key(float lon,float lat)=>Mathf.FloorToInt((lon+100)*10+.0001f)*1000+Mathf.FloorToInt((lat+10)*10+.0001f);
    public static Color Nivel(string level){
        string s=level.ToLowerInvariant();
        if(s.Contains("extrem")||s.Contains("muy alto"))return new Color(.94f,.09f,.27f);
        if(s.Contains("alto"))return new Color(1,.32f,.08f);
        if(s.Contains("medi")||s.Contains("modera"))return new Color(.98f,.72f,.13f);
        return new Color(.07f,.52f,.48f);
    }
    public Mesh Malla(int region,Dictionary<int,CeldaFC> riesgo){
        var vs=new List<Vector3>();var cs=new List<Color>();var uv=new List<Vector2>();var tris=new List<int>();
        var index=new int[w*h];
        for(int i=0;i<w*h;i++){
            index[i]=-1; if(regiones[i]==0 || (region!=0&&regiones[i]!=region))continue;
            int x=i%w,y=i/w;float lon=west+x*step,lat=south+y*step,a=alturas[i];
            Color col=Color.Lerp(new Color(.025f,.38f,.39f),new Color(.49f,.89f,.69f),Mathf.Sqrt(a/5300f));
            if(a>3000)col=Color.Lerp(col,new Color(.86f,.95f,.91f),(a-3000)/2200f);
            if(riesgo!=null)col=riesgo.TryGetValue(Key(lon,lat),out var celda)?Nivel(celda.level):new Color(.16f,.21f,.25f);
            float slope=(alturas[Mathf.Max(0,i-1)]-alturas[Mathf.Min(i+1,w*h-1)]+alturas[Mathf.Min(i+w,w*h-1)]-alturas[Mathf.Max(0,i-w)])*.0012f;
            index[i]=vs.Count; vs.Add(Pos(lon,lat,a)); cs.Add(col*Mathf.Clamp(.82f+slope,.50f,1.17f));uv.Add(new Vector2(a,0));
        }
        for(int y=0;y<h-1;y++)for(int x=0;x<w-1;x++){
            int i=y*w+x;Tri(tris,index[i],index[i+w],index[i+1]);Tri(tris,index[i+1],index[i+w],index[i+w+1]);
        }
        var mesh=new Mesh();mesh.SetVertices(vs);mesh.SetColors(cs);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateBounds();return mesh;
    }
    static void Tri(List<int> t,int a,int b,int c){if(a>=0&&b>=0&&c>=0){t.Add(a);t.Add(b);t.Add(c);}}
}


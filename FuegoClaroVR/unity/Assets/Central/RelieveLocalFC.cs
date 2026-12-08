using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public sealed class RelieveLocalFC
{
    public const int Lado = 33;
    public const float RadioDatos = 340;
    public readonly float[] Alturas;
    public readonly string Fuente;
    const int Zoom = 12, Pixels = 256 << Zoom;
    const double RadioTierra = 6378137;
    static Dictionary<string,int> indice;
    static byte[] archivo;
    static readonly Dictionary<string,RelieveLocalFC> descargados = new Dictionary<string,RelieveLocalFC>();

    [Serializable] sealed class Indice { public string[] ids; }

    RelieveLocalFC(float[] alturas, string fuente)
    {
        Alturas = alturas;
        Fuente = fuente;
    }

    public float Elevacion(float x,float z)
    {
        float fx = Mathf.Clamp((x+RadioDatos)*(Lado-1)/(2*RadioDatos),0,Lado-1.001f);
        float fz = Mathf.Clamp((z+RadioDatos)*(Lado-1)/(2*RadioDatos),0,Lado-1.001f);
        int i=(int)fx, j=(int)fz;
        int a=j*Lado+i;
        return Mathf.Lerp(Mathf.Lerp(Alturas[a],Alturas[a+1],fx-i),
            Mathf.Lerp(Alturas[a+Lado],Alturas[a+Lado+1],fx-i),fz-j);
    }

    public static RelieveLocalFC Empaquetado(string id)
    {
        if(indice==null)
        {
            indice=new Dictionary<string,int>(StringComparer.Ordinal);
            var indices=Resources.Load<TextAsset>("relieveFocos");
            var bloques=Resources.Load<TextAsset>("alturasFocos");
            if(indices && bloques)
            {
                archivo=bloques.bytes;
                var ids=JsonUtility.FromJson<Indice>(indices.text).ids;
                int longitud=Lado*Lado*2;
                for(int i=0;i<ids.Length && (i+1)*longitud<=archivo.Length;i++)
                    indice[ids[i]]=i*longitud;
            }
        }
        if(string.IsNullOrEmpty(id)||!indice.TryGetValue(id,out int inicio))return null;
        var alturas=new float[Lado*Lado];
        for(int i=0;i<alturas.Length;i++)
        {
            int b=inicio+2*i;
            alturas[i]=(short)(archivo[b]|archivo[b+1]<<8);
        }
        return new RelieveLocalFC(alturas,"Relieve local · Mapzen");
    }

    static void Coordenadas(double lon,double lat,double x,double z,out double longitud,out double latitud)
    {
        longitud=lon+x/RadioTierra/Math.Cos(lat*Math.PI/180)*(180/Math.PI);
        latitud=lat+z/RadioTierra*(180/Math.PI);
    }

    static void Pixel(double lon,double lat,double x,double z,out double px,out double py)
    {
        Coordenadas(lon,lat,x,z,out double ll,out double la);
        px=(ll+180)/360*Pixels-.5;
        py=(1-Mercator(la)/Math.PI)*Pixels/2-.5;
    }

    static double Mercator(double lat)
    {
        double t=Math.Tan(lat*Math.PI/180);
        return Math.Log(t+Math.Sqrt(t*t+1));
    }

    public static RelieveLocalFC DelAtlas(float lon,float lat,RelieveFC dem)
    {
        var alturas=new float[Lado*Lado];
        for(int j=0;j<Lado;j++)
        for(int i=0;i<Lado;i++)
        {
            Coordenadas(lon,lat,2*RadioDatos*i/(Lado-1)-RadioDatos,2*RadioDatos*j/(Lado-1)-RadioDatos,out double ll,out double la);
            alturas[j*Lado+i]=dem.Elev((float)ll,(float)la);
        }
        return new RelieveLocalFC(alturas,"Relieve aproximado · atlas nacional");
    }

    public static IEnumerator Obtener(float lon,float lat,Action<RelieveLocalFC> terminar)
    {
        string clave=FormattableString.Invariant($"{lon:R}/{lat:R}");
        if(descargados.TryGetValue(clave,out var existente))
        {
            terminar(existente);yield break;
        }
        Pixel(lon,lat,-RadioDatos,RadioDatos,out double x0,out double y0);
        Pixel(lon,lat,RadioDatos,-RadioDatos,out double x1,out double y1);
        var peticiones=new Dictionary<Vector2Int,UnityWebRequest>();
        var teselas=new Dictionary<Vector2Int,Color32[]>();
        try
        {
            for(int x=(int)x0/256;x<=(int)(x1+1)/256;x++)
            for(int y=(int)y0/256;y<=(int)(y1+1)/256;y++)
            {
                var llave=new Vector2Int(x,y);
                var req=UnityWebRequest.Get($"https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{Zoom}/{x}/{y}.png");
                req.timeout=7;
                peticiones[llave]=req;
                req.SendWebRequest();
            }
            foreach(var req in peticiones.Values)
                while(!req.isDone)yield return null;

            foreach(var par in peticiones)
            {
                if(par.Value.result!=UnityWebRequest.Result.Success) break;
                var tex=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
                try
                {
                    if(ImageConversion.LoadImage(tex,par.Value.downloadHandler.data) && tex.width==256 && tex.height==256)
                        teselas[par.Key]=tex.GetPixels32();
                }
                finally { UnityEngine.Object.Destroy(tex); }
            }
            if(teselas.Count!=peticiones.Count) {terminar(null);yield break;}
            var alturas=new float[Lado*Lado];
            for(int j=0;j<Lado;j++)
            for(int i=0;i<Lado;i++)
            {
                Pixel(lon,lat,2*RadioDatos*i/(Lado-1)-RadioDatos,2*RadioDatos*j/(Lado-1)-RadioDatos,out double px,out double py);
                int x=(int)px,y=(int)py;
                float a=(float)(px-x),b=(float)(py-y);
                alturas[j*Lado+i]=Mathf.Lerp(Mathf.Lerp(Valor(teselas,x,y),Valor(teselas,x+1,y),a),
                    Mathf.Lerp(Valor(teselas,x,y+1),Valor(teselas,x+1,y+1),a),b);
            }
            var resultado=new RelieveLocalFC(alturas,"Relieve local · Mapzen");
            if(descargados.Count>=48)descargados.Clear();
            descargados[clave]=resultado;
            terminar(resultado);
        }
        finally
        {
            foreach(var req in peticiones.Values)req.Dispose();
        }
    }

    static float Valor(Dictionary<Vector2Int,Color32[]> teselas,int x,int y)
    {
        var c=teselas[new Vector2Int(x/256,y/256)][(255-y%256)*256+x%256];
        return c.r*256+c.g+c.b/256f-32768;
    }
}


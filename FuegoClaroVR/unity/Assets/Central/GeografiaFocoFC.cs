using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

sealed class GeografiaFocoFC
{
    public const byte Bosque=10, Matorral=20, Pastos=30, Cultivos=40, Urbano=50,
        SueloDesnudo=60, Nieve=70, Agua=80, Humedal=90, Manglar=95, Musgos=100;
    static readonly Lazy<Grilla> continente=new Lazy<Grilla>(()=>Grilla.Cargar("GeografiaContinente"));
    static readonly Lazy<Grilla> galapagos=new Lazy<Grilla>(()=>Grilla.Cargar("GeografiaGalapagos"));
    readonly Grilla grilla;
    readonly float centroX,centroZ,porMetroX,porMetroZ;

    GeografiaFocoFC(Grilla datos,Vector2 coordenadas)
    {
        grilla=datos;
        centroX=(coordenadas.x-datos.Oeste)/datos.Paso;
        centroZ=(coordenadas.y-datos.Sur)/datos.Paso;
        porMetroZ=1/(111319.49f*datos.Paso);
        porMetroX=porMetroZ/Mathf.Cos(coordenadas.y*Mathf.Deg2Rad);
    }

    public static GeografiaFocoFC Para(Vector2 coordenadas)
    {
        var datos=coordenadas.x < -85 ? galapagos.Value : continente.Value;
        return datos!=null && datos.Contiene(coordenadas) ? new GeografiaFocoFC(datos,coordenadas) : null;
    }

    public byte Cobertura(float x,float z)
    {
        int i=Mathf.RoundToInt(centroX+x*porMetroX),j=Mathf.RoundToInt(centroZ+z*porMetroZ);
        return i>=0 && i<grilla.Ancho && j>=0 && j<grilla.Alto ? grilla.Cobertura[j*grilla.Ancho+i] : (byte)0;
    }

    public float Elevacion(float x,float z)
    {
        float fx=Mathf.Clamp(centroX+x*porMetroX,0,grilla.Ancho-1.001f);
        float fz=Mathf.Clamp(centroZ+z*porMetroZ,0,grilla.Alto-1.001f);
        int i=(int)fx,j=(int)fz,a=j*grilla.Ancho+i;
        var e=grilla.Elevacion;
        return Mathf.Lerp(Mathf.Lerp(e[a],e[a+1],fx-i),
            Mathf.Lerp(e[a+grilla.Ancho],e[a+grilla.Ancho+1],fx-i),fz-j);
    }

    public static Color Tono(byte clase,float altura,int region)
    {
        switch(clase)
        {
            case Nieve:return new Color(.89f,.95f,1f);
            case Agua:return new Color(.115f,.415f,.555f);
            case Bosque:return region==3 ? new Color(.13f,.37f,.22f) : new Color(.26f,.46f,.24f);
            case Matorral:return new Color(.47f,.52f,.28f);
            case Pastos:return altura>=3150 ? new Color(.52f,.55f,.29f) : new Color(.46f,.60f,.28f);
            case Cultivos:return new Color(.58f,.64f,.33f);
            case Urbano:return new Color(.59f,.49f,.41f);
            case SueloDesnudo:return region==4 ? new Color(.28f,.27f,.27f) : new Color(.49f,.45f,.40f);
            case Humedal:return new Color(.37f,.54f,.34f);
            case Manglar:return new Color(.23f,.40f,.24f);
            case Musgos:return new Color(.56f,.58f,.39f);
            default:
                if(altura<.7f)return new Color(.095f,.41f,.54f);
                return Color.Lerp(new Color(.42f,.55f,.29f),new Color(.50f,.47f,.41f),
                    Mathf.InverseLerp(2450,4850,altura));
        }
    }

    sealed class Grilla
    {
        public int Ancho,Alto;
        public float Oeste,Sur,Paso;
        public short[] Elevacion;
        public byte[] Cobertura;

        public bool Contiene(Vector2 p)=>p.x>=Oeste && p.y>=Sur
            && p.x<=Oeste+(Ancho-1)*Paso && p.y<=Sur+(Alto-1)*Paso;

        public static Grilla Cargar(string nombre)
        {
            var recurso=Resources.Load<TextAsset>(nombre);
            if(!recurso)return null;
            try
            {
                using var comprimido=new MemoryStream(recurso.bytes,false);
                using var datos=new GZipStream(comprimido,CompressionMode.Decompress);
                using var lector=new BinaryReader(datos);
                if(lector.ReadUInt32()!=0x31474346)throw new InvalidDataException("Formato geográfico inválido.");
                var resultado=new Grilla
                {
                    Ancho=lector.ReadInt32(),Alto=lector.ReadInt32(),Oeste=lector.ReadSingle(),
                    Sur=lector.ReadSingle(),Paso=lector.ReadSingle()
                };
                if(resultado.Ancho<2 || resultado.Ancho>4000 || resultado.Alto<2 || resultado.Alto>4000 || resultado.Paso<=0)
                    throw new InvalidDataException("Dimensiones geográficas inválidas.");
                int n=resultado.Ancho*resultado.Alto;
                var elevacion=lector.ReadBytes(n*2);
                resultado.Cobertura=lector.ReadBytes(n);
                if(elevacion.Length!=n*2 || resultado.Cobertura.Length!=n)
                    throw new EndOfStreamException("Cobertura geográfica incompleta.");
                resultado.Elevacion=new short[n];
                Buffer.BlockCopy(elevacion,0,resultado.Elevacion,0,elevacion.Length);
                return resultado;
            }
            catch(Exception error) when(error is IOException || error is InvalidDataException)
            {
                Debug.LogWarning($"No se pudo cargar {nombre}: {error.Message}");
                return null;
            }
            finally { Resources.UnloadAsset(recurso); }
        }
    }
}


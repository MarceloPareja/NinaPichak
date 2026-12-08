using UnityEngine;

struct MeteorologiaFC
{
    public Vector2 Viento;
    public float Humedad, Lluvia, Nubes, Temperatura;
    public string Etiqueta;

    public static Vector2 VectorViento(float desde,float rapidez)
    {
        float a=desde*Mathf.Deg2Rad;
        return -new Vector2(Mathf.Sin(a),Mathf.Cos(a))*rapidez;
    }

    public static MeteorologiaFC Regional(int region,int semilla)
    {
        float giro=(semilla%180)+50;
        return new MeteorologiaFC {
            Viento=VectorViento(giro,region==1?8.5f:region==3?4.8f:6.5f),
            Humedad=region==3?.65f:region==4?.37f:region==1?.44f:.43f,
            Lluvia=0,Nubes=region==3?.53f:.31f,
            Temperatura=region==2?14:region==3?27:25,Etiqueta="Regional"
        };
    }

    public static MeteorologiaFC TiempoDePractica(int modo)=>modo==1
        ?new MeteorologiaFC{Viento=VectorViento(240,12),Humedad=.25f,Nubes=.18f,Temperatura=29,Etiqueta="Seco"}
        :modo==2
            ?new MeteorologiaFC{Viento=VectorViento(305,10),Humedad=.50f,Nubes=.65f,Temperatura=22,Etiqueta="Nublado"}
            :new MeteorologiaFC{Viento=VectorViento(210,5.3f),Humedad=.85f,Lluvia=.92f,Nubes=.99f,Temperatura=17,Etiqueta="Lluvia"};

    public static MeteorologiaFC Mezclar(MeteorologiaFC a,MeteorologiaFC b,float t)
    {
        return new MeteorologiaFC{Viento=Vector2.Lerp(a.Viento,b.Viento,t),Humedad=Mathf.Lerp(a.Humedad,b.Humedad,t),
            Lluvia=Mathf.Lerp(a.Lluvia,b.Lluvia,t),Nubes=Mathf.Lerp(a.Nubes,b.Nubes,t),
            Temperatura=Mathf.Lerp(a.Temperatura,b.Temperatura,t),Etiqueta=b.Etiqueta};
    }
}

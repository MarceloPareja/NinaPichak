using System.Collections.Generic;
using UnityEngine;

// Llamadas y pasos sintetizados para la escena, reproducidos desde cada animal.
sealed class AudioFaunaFC
{
    enum Timbre { Ladrido, Mugido, Siseo, Murmullo, Balido, Aliento, Resuello, Silbido, Gruñido, Trino }
    static readonly Timbre[] Voces={Timbre.Ladrido,Timbre.Mugido,Timbre.Siseo,Timbre.Murmullo,Timbre.Balido,
        Timbre.Aliento,Timbre.Resuello,Timbre.Silbido,Timbre.Gruñido,Timbre.Aliento,Timbre.Trino};
    const int Frecuencia=24000;
    static readonly Dictionary<int,AudioClip> Banco=new Dictionary<int,AudioClip>();
    readonly AudioSource fuente;
    readonly AnimalFC especie;
    readonly System.Random azar;
    float proximaVoz,reloj;
    int ultimoPaso;
    bool alertaAnterior;

    internal AudioFaunaFC(GameObject nodo,AnimalFC tipo,float variacion)
    {
        especie=tipo;azar=new System.Random(619+(int)tipo*87+Mathf.RoundToInt(variacion*661));
        fuente=nodo.AddComponent<AudioSource>();
        fuente.playOnAwake=false;fuente.spatialBlend=1;
        fuente.rolloffMode=AudioRolloffMode.Linear;
        fuente.minDistance=1.4f;fuente.maxDistance=32;
        fuente.dopplerLevel=.12f;fuente.spread=35;
        proximaVoz=2.2f+(float)azar.NextDouble()*3.7f;
    }

    internal void Actualizar(float delta,bool alerta,float carga,float velocidad,float ciclo)
    {
        reloj+=delta;
        if(alerta&&!alertaAnterior&&carga<.25f)Llamada(true);
        else if(reloj>=proximaVoz)
        {
            Llamada(alerta&&carga<.25f);
            if(carga>.25f)proximaVoz+=3;
        }
        alertaAnterior=alerta;
        int pisada=Mathf.FloorToInt(ciclo/Mathf.PI);
        if(pisada!=ultimoPaso&&velocidad>.12f&&carga<.32f)
        {
            bool pezuña=especie==AnimalFC.Ternero||especie==AnimalFC.Oveja||especie==AnimalFC.Llama||especie==AnimalFC.Pecari;
            fuente.pitch=Mathf.Lerp(.85f,1.19f,(float)azar.NextDouble());
            fuente.PlayOneShot(Obtener(pezuña?101:100),alerta?.32f:.20f);
        }
        ultimoPaso=pisada;
    }

    internal void AlMoverEnBrazos()
    {
        fuente.pitch=Mathf.Lerp(.91f,1.12f,(float)azar.NextDouble());
        fuente.PlayOneShot(Obtener(102),.39f);
        proximaVoz=Mathf.Max(proximaVoz,reloj+1.1f);
    }

    void Llamada(bool alerta)
    {
        int variante=azar.Next(2);
        fuente.pitch=Mathf.Lerp(.91f,1.12f,(float)azar.NextDouble());
        int clave=(int)especie*4+(alerta?2:0)+variante;
        float volumen=especie==AnimalFC.Conejo||especie==AnimalFC.Tortuga?.46f:.71f;
        fuente.PlayOneShot(Obtener(clave),volumen);
        proximaVoz=reloj+(alerta?2.8f:6.4f)+(float)azar.NextDouble()*(alerta?1.6f:4.1f);
    }

    static AudioClip Obtener(int clave)
    {
        if(Banco.TryGetValue(clave,out var clip)&&clip)return clip;
        float[] muestra=clave>=100?FormarPaso(clave):FormarVoz(clave);
        string nombre=clave>=100?(clave==102?"Roce al recoger":"Pasos de fauna")
            :AnimalVisualFC.Nombre((AnimalFC)(clave/4))+((clave&2)!=0?" · llamada de alerta":" · llamada");
        clip=AudioClip.Create(nombre,muestra.Length,1,Frecuencia,false);
        clip.SetData(muestra,0);
        Banco[clave]=clip;
        return clip;
    }

    static float[] FormarPaso(int clave)
    {
        float duracion=clave==102?.34f:clave==101?.17f:.15f;
        var datos=new float[Mathf.CeilToInt(duracion*Frecuencia)];
        var ruido=new System.Random(21+clave);
        float grave=0;
        for(int i=0;i<datos.Length;i++)
        {
            float t=i/(float)Frecuencia;
            float n=(float)ruido.NextDouble()*2-1;
            grave=Mathf.Lerp(grave,n,.092f);
            float golpe=Mathf.Exp(-t*(clave==101?41f:32f))*Mathf.Sin((clave==101?135:82)*t*2*Mathf.PI);
            float tela=clave==102?Mathf.Exp(-t*12)*(1-Mathf.Exp(-t*155))*(grave*.78f+(n-grave)*.15f):0;
            datos[i]=(clave==102?tela*.46f:(grave*Mathf.Exp(-t*45)*.34f+golpe*.31f))*
                Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.006f))*Mathf.SmoothStep(1,0,Mathf.InverseLerp(duracion*.65f,duracion,t));
        }
        return datos;
    }

    static float[] FormarVoz(int clave)
    {
        Timbre timbre=Voces[clave/4];
        bool alerta=(clave&2)!=0;
        int variante=clave&1;
        float fundamental=220,duracion=.46f,aire=.10f,formante=730,caida=.90f;
        int pulsos=1;
        switch(timbre)
        {
            case Timbre.Ladrido: fundamental=179;duracion=.50f;aire=.44f;formante=830;caida=.64f;pulsos=alerta?3:2;break;
            case Timbre.Mugido: fundamental=117;duracion=1.20f;aire=.14f;formante=530;caida=.66f;break;
            case Timbre.Siseo: fundamental=63;duracion=.57f;aire=.94f;formante=2330;caida=.76f;break;
            case Timbre.Murmullo: fundamental=149;duracion=.78f;aire=.25f;formante=550;caida=.72f;pulsos=2;break;
            case Timbre.Balido: fundamental=245;duracion=.96f;aire=.16f;formante=1030;caida=.67f;break;
            case Timbre.Aliento: fundamental=101;duracion=.31f;aire=.79f;formante=1550;caida=.89f;pulsos=alerta?2:1;break;
            case Timbre.Resuello: fundamental=123;duracion=.66f;aire=.57f;formante=530;caida=.62f;pulsos=2;break;
            case Timbre.Silbido: fundamental=978;duracion=.43f;aire=.19f;formante=1460;caida=.67f;pulsos=2;break;
            case Timbre.Gruñido: fundamental=89;duracion=.59f;aire=.43f;formante=470;caida=.66f;pulsos=2;break;
            case Timbre.Trino: fundamental=2370;duracion=.66f;aire=.075f;formante=2990;caida=.55f;pulsos=alerta?6:4;break;
        }
        fundamental*=variante==0?.91f:1.08f;
        if(alerta){fundamental*=1.20f;duracion*=.89f;}
        var datos=new float[Mathf.CeilToInt(duracion*Frecuencia)];
        var azar=new System.Random(71+clave*139);
        float acum=0,ga=0,br=0;
        float dosPi=2*Mathf.PI;
        for(int i=0;i<datos.Length;i++)
        {
            float tiempo=i/(float)Frecuencia,t=tiempo/duracion;
            float frase=t*pulsos, parte=frase-Mathf.Floor(frase);
            float activo=pulsos>1?Mathf.InverseLerp(0,.78f,parte):parte;
            float tono=fundamental*Mathf.Lerp(1,caida,activo)*(1+.057f*Mathf.Sin(tiempo*dosPi*(timbre==Timbre.Balido?8.4f:5.3f)));
            if(timbre==Timbre.Trino||timbre==Timbre.Silbido)tono*=.81f+.54f*Mathf.Sin(activo*Mathf.PI);
            acum+=tono*dosPi/Frecuencia;
            float n=(float)azar.NextDouble()*2-1;
            ga=Mathf.Lerp(ga,n,.075f);br=Mathf.Lerp(br,n,Mathf.Clamp(formante/Frecuencia*3.2f,.07f,.42f));
            float soplo=(br-ga)*.83f+ga*.28f;
            float voz=Mathf.Sin(acum)*.52f+Mathf.Sin(acum*2.011f)*.20f+Mathf.Sin(acum*3.002f)*.107f
                +Mathf.Sin(acum*4.03f)*.053f;
            if(timbre==Timbre.Trino||timbre==Timbre.Silbido)voz=Mathf.Sin(acum)*.74f+Mathf.Sin(acum*2.01f)*.10f;
            if(timbre==Timbre.Balido)voz*=.71f+.23f*Mathf.Sin(dosPi*8.8f*tiempo);
            if(timbre==Timbre.Ladrido||timbre==Timbre.Gruñido)voz*=.65f+.30f*Mathf.Sin(acum*.42f);
            float ventana=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.15f,activo))*
                (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.49f,.98f,activo)));
            if(pulsos>1&&parte>=.78f)ventana=0;
            datos[i]=Mathf.Clamp((voz*(1-aire)+soplo*aire)*ventana*(1-.32f*t),-.8f,.8f);
        }
        return datos;
    }
}

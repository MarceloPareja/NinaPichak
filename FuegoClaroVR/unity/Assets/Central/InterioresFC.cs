using System.Collections.Generic;
using UnityEngine;

public partial class PaisajeFC
{
    sealed class Interior
    {
        public Vector3 pie;
        public Quaternion giro,inverso;
        public float ancho,fondo,acceso;
        public readonly List<Rect> obstaculos=new List<Rect>();
        public Vector3 Mundo(Vector3 p)=>pie+giro*p;
        public Vector3 Local(Vector3 p)=>inverso*(p-pie);
        public bool Dentro(Vector3 p)=>Mathf.Abs(p.x)<ancho*.5f&&Mathf.Abs(p.z)<fondo*.5f;
    }

    readonly List<Interior> interiores=new List<Interior>();
    public int EdificiosTransitables=>interiores.Count;

    void ConstruirInterior(Vector3 pie,float ancho,float fondo,float altura,float giro,int pisos)
    {
        bool urbano=pisos>1;
        var rot=Quaternion.Euler(0,giro,0);
        // La plataforma apoya la casa aun cuando cambian las pendientes de la variante.
        for(int a=-1;a<=1;a++)
        for(int b=-1;b<=1;b++)
        {
            Vector3 borde=pie+rot*new Vector3(a*ancho*.5f,0,b*fondo*.5f);
            pie.y=Mathf.Max(pie.y,Piso(borde.x,borde.z)+.14f);
        }
        var casa=new Interior{pie=pie,giro=rot,inverso=Quaternion.Inverse(rot),ancho=ancho,fondo=fondo,acceso=Mathf.Clamp(ancho*.27f,1.40f,1.95f)};
        interiores.Add(casa);
        float x=ancho*.5f,z=fondo*.5f,frente=-z;
        Color exterior=urbano?new Color(.72f,.73f,.64f):Fachadas[region];
        Color madera=region==3?new Color(.47f,.29f,.13f):new Color(.34f,.235f,.17f);
        Color zocalo=new Color(.29f,.30f,.30f),cortina=new Color(.19f,.46f,.55f);
        Color suelo=urbano?new Color(.49f,.56f,.55f):new Color(.54f,.36f,.20f);
        float baseTerreno=Piso(pie.x,pie.z);
        float baseFondo=Mathf.Max(.40f,pie.y-baseTerreno+.35f);
        Pieza(casa,new Vector3(0,-baseFondo*.5f,0),new Vector3(ancho+.12f,baseFondo,fondo+.13f),zocalo);
        Pieza(casa,new Vector3(0,-.024f,0),new Vector3(ancho-.02f,.072f,fondo-.02f),suelo);
        Pavimentar(casa,suelo,urbano);
        float abertura=casa.acceso;
        float puerta=Mathf.Min(altura-.26f,2.23f);
        for(int lado=-1;lado<=1;lado+=2)
        {
            if(lado==-1)VentanaLateral(casa,altura,exterior,madera);
            else Pieza(casa,new Vector3(x-.1f,altura*.5f,0),new Vector3(EspesorPared,altura,fondo),exterior*.92f,true);
            float letra=(x-abertura*.5f), centro=lado*(x+abertura*.5f)*.5f;
            FrenteConVentana(casa,centro,frente,letra,altura,exterior,madera,cortina);
            Pieza(casa,new Vector3(lado*(abertura*.5f+.037f),puerta*.49f,frente-.07f),
                new Vector3(.10f,puerta,.34f),madera);
        }
        Pieza(casa,new Vector3(0,(altura+puerta)*.5f,frente),new Vector3(abertura,altura-puerta,EspesorPared),exterior);
        Pieza(casa,new Vector3(0,puerta,frente-.065f),new Vector3(abertura+.22f,.14f,.34f),madera);
        Pieza(casa,new Vector3(0,altura*.50f,z-.11f),new Vector3(ancho,altura,EspesorPared),exterior*.84f,true);
        Pieza(casa,new Vector3(0,altura-.035f,0),new Vector3(ancho+.05f,.17f,fondo+.08f),madera*.86f);

        // Peldaño largo y accesible que acompaña la pendiente del terreno.
        for(int i=0;i<7;i++)
        {
            float inicio=1f-i/7f, fin=1f-(i+1)/7f;
            var a=SueloAcceso(casa,-abertura*.50f,inicio);
            var b=SueloAcceso(casa,-abertura*.50f,fin);
            var c=SueloAcceso(casa,abertura*.50f,inicio);
            var d=SueloAcceso(casa,abertura*.50f,fin);
            Tri(a,b,c,suelo);Tri(c,b,d,suelo*.94f);
        }

        if(urbano)FachadaAlta(casa,altura,pisos,exterior,madera,cortina);
        else TechoRural(casa,altura,madera);
        Amueblar(casa,altura,urbano,madera);
    }

    const float EspesorPared=.22f;

    Vector3 SueloAcceso(Interior casa,float x,float t)
    {
        Vector3 p=casa.Mundo(new Vector3(x,0,-casa.fondo*.5f-t*2.8f));
        p.y=Mathf.Lerp(casa.pie.y,Piso(p.x,p.z)+.07f,t);
        return p;
    }

    void FrenteConVentana(Interior casa,float x,float z,float ancho,float alto,Color pared,Color marco,Color vidrio)
    {
        float luz=ancho*.55f,baseV=.88f,tope=Mathf.Min(2.06f,alto-.25f),costado=(ancho-luz)*.5f;
        Pieza(casa,new Vector3(x,baseV*.5f,z),new Vector3(ancho,baseV,EspesorPared),pared,true);
        Pieza(casa,new Vector3(x,(alto+tope)*.5f,z),new Vector3(ancho,alto-tope,EspesorPared),pared);
        for(int s=-1;s<=1;s+=2)
            Pieza(casa,new Vector3(x+s*(luz+costado)*.5f,(baseV+tope)*.5f,z),new Vector3(costado,tope-baseV,EspesorPared),pared);
        Pieza(casa,new Vector3(x,(baseV+tope)*.5f,z),new Vector3(luz,tope-baseV,.056f),vidrio,true);
        Pieza(casa,new Vector3(x,(baseV+tope)*.5f,z-.102f),new Vector3(.075f,tope-baseV+.07f,.13f),marco);
        Pieza(casa,new Vector3(x,baseV-.068f,z-.04f),new Vector3(luz+.20f,.13f,.34f),marco);
        Pieza(casa,new Vector3(x,tope,z-.045f),new Vector3(luz+.13f,.092f,.27f),marco);
    }

    void Pavimentar(Interior casa,Color suelo,bool urbano)
    {
        int n=urbano?9:13, piezas=urbano?8:3;
        float ancho=(casa.ancho-.30f)/n,largo=(casa.fondo-.28f)/piezas;
        for(int i=0;i<n;i++)
        for(int j=0;j<piezas;j++)
        {
            float x=(i+.5f-n*.5f)*ancho,z=(j+.5f-piezas*.5f)*largo;
            float v=urbano?.87f+.10f*((i+j)%2):.96f+.12f*Mathf.Sin(i*6.2f+j*2.15f);
            Pieza(casa,new Vector3(x,.018f,z),new Vector3(ancho-.013f,.021f,largo-.014f),suelo*v);
        }
    }

    void VentanaLateral(Interior casa,float alto,Color exterior,Color madera)
    {
        float x=-casa.ancho*.5f+.11f, centro=-casa.fondo*.14f, hueco=1.48f;
        const float minimo=.92f,maximo=2.15f;
        Pieza(casa,new Vector3(x,minimo*.5f,0),new Vector3(EspesorPared,minimo,casa.fondo),exterior,true);
        Pieza(casa,new Vector3(x,(alto+maximo)*.5f,0),new Vector3(EspesorPared,alto-maximo,casa.fondo),exterior);
        float izquierda=centro-hueco*.5f+casa.fondo*.5f,derecha=casa.fondo*.5f-centro-hueco*.5f;
        Pieza(casa,new Vector3(x,(minimo+maximo)*.5f,-casa.fondo*.5f+izquierda*.5f),new Vector3(EspesorPared,maximo-minimo,izquierda),exterior);
        Pieza(casa,new Vector3(x,(minimo+maximo)*.5f,casa.fondo*.5f-derecha*.5f),new Vector3(EspesorPared,maximo-minimo,derecha),exterior);
        Pieza(casa,new Vector3(x,minimo-.02f,centro),new Vector3(.39f,.13f,hueco+.20f),madera);
        Pieza(casa,new Vector3(x,maximo-.015f,centro),new Vector3(.31f,.12f,hueco+.20f),madera);
        for(int i=-1;i<=1;i++)
            Pieza(casa,new Vector3(x,(minimo+maximo)*.5f,centro+i*hueco*.49f),new Vector3(.27f,maximo-minimo,.072f),madera);
        Pieza(casa,new Vector3(x,(minimo+maximo)*.5f,centro),new Vector3(.25f,.072f,hueco),madera);
    }

    void TechoRural(Interior casa,float alto,Color madera)
    {
        float ancho=casa.ancho*.5f+.36f,fondo=casa.fondo*.5f+.38f,subida=1.24f;
        Color color=Cubiertas[region];
        foreach(int s in new[]{-1,1})
        {
            float frente=s*fondo;
            var a=casa.Mundo(new Vector3(-ancho,alto,frente));
            var b=casa.Mundo(new Vector3(0,alto+subida,frente));
            var c=casa.Mundo(new Vector3(ancho,alto,frente));
            Tri(a,b,c,madera*.94f);Tri(c,b,a,madera*.94f);
        }
        for(int lado=-1;lado<=1;lado+=2)
        for(int teja=0;teja<7;teja++)
        {
            float a=teja/7f,b=(teja+1)/7f;
            for(int i=0;i<12;i++)
            {
                float z0=-fondo+fondo*2*i/12,z1=-fondo+fondo*2*(i+1)/12;
                Vector3 p=casa.Mundo(new Vector3(lado*ancho*a,alto+subida*(1-a)+.025f,z0));
                Vector3 q=casa.Mundo(new Vector3(lado*ancho*b,alto+subida*(1-b)+.025f,z0));
                Vector3 r=casa.Mundo(new Vector3(lado*ancho*b,alto+subida*(1-b)+.025f,z1));
                Vector3 t=casa.Mundo(new Vector3(lado*ancho*a,alto+subida*(1-a)+.025f,z1));
                Color tinta=color*(.87f+.17f*Mathf.Sin(teja*12.9f+i*4f)+.09f*(teja%2));
                if(lado<0)Tejar(t,r,q,p,tinta);else Tejar(p,q,r,t,tinta);
            }
        }
        Pieza(casa,new Vector3(-.85f,alto+.89f,.92f),new Vector3(.46f,1.06f,.47f),new Color(.29f,.28f,.25f));
    }

    void FachadaAlta(Interior c,float planta,int pisos,Color exterior,Color marco,Color vidrio)
    {
        float h=(pisos-1)*2.45f, z=c.fondo*.5f;
        Pieza(c,new Vector3(0,planta+h*.50f,0),new Vector3(c.ancho,h,c.fondo),exterior*.94f);
        for(int j=1;j<pisos;j++)
        {
            float y=planta+(j-1)*2.45f;
            Pieza(c,new Vector3(0,y+.13f,-z-.065f),new Vector3(c.ancho+.26f,.21f,.38f),marco);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*c.ancho*.255f;
                Pieza(c,new Vector3(x,y+1.38f,-z-.08f),new Vector3(1.51f,1.17f,.13f),marco);
                Pieza(c,new Vector3(x,y+1.38f,-z-.17f),new Vector3(1.31f,.97f,.063f),vidrio);
                Pieza(c,new Vector3(x,y+1.38f,-z-.215f),new Vector3(.060f,.97f,.057f),marco);
            }
        }
        Pieza(c,new Vector3(0,planta+h+.09f,0),new Vector3(c.ancho+.40f,.23f,c.fondo+.42f),marco);
    }

    void Amueblar(Interior casa,float techo,bool urbano,Color madera)
    {
        float x=casa.ancho*.5f,z=casa.fondo*.5f;
        Color turquesa=new Color(.16f,.43f,.42f),crema=new Color(.87f,.77f,.55f);
        Color encalado=urbano?new Color(.76f,.84f,.79f):new Color(.90f,.80f,.61f);
        Pieza(casa,new Vector3(0,(techo+.86f)*.5f,z-.233f),new Vector3(casa.ancho-.40f,techo-.88f,.045f),encalado);
        Pieza(casa,new Vector3(x-.234f,(techo+.86f)*.5f,0),new Vector3(.042f,techo-.88f,casa.fondo-.48f),encalado*.96f);
        Pieza(casa,new Vector3(0,.83f,z-.247f),new Vector3(casa.ancho-.40f,.11f,.080f),madera);
        Pieza(casa,new Vector3(x-.247f,.83f,0),new Vector3(.084f,.11f,casa.fondo-.44f),madera);
        for(int ala=-1;ala<=1;ala+=2)
            Pieza(casa,new Vector3(x*.64f*ala,techo-.15f,0),new Vector3(.15f,.19f,casa.fondo-.18f),madera);
        var lado=new Vector3(x-.66f,0,z-.71f);
        Pieza(casa,lado+new Vector3(.35f,.76f,0),new Vector3(.115f,1.50f,1.02f),madera*.75f);
        for(int s=-1;s<=1;s+=2)
            Pieza(casa,lado+new Vector3(0,.76f,s*.475f),new Vector3(.83f,1.50f,.10f),madera,true);
        for(int estante=0;estante<3;estante++)
        {
            float h=.34f+estante*.43f;
            Pieza(casa,lado+new Vector3(-.12f,h,0),new Vector3(.68f,.07f,1.05f),madera*.76f);
            for(int i=0;i<5;i++)
                Pieza(casa,lado+new Vector3(-.22f,h+.14f,-.35f+i*.17f),
                    new Vector3(.21f,.19f+.045f*(i%3),.135f),i%3==0?turquesa:i%3==1?crema*.81f:new Color(.71f,.29f,.17f));
        }
        Pieza(casa,new Vector3(-x*.49f,.75f,z*.61f),new Vector3(x*.79f,.10f,.89f),madera*1.24f,true);
        for(int s=-1;s<=1;s+=2)
            Pieza(casa,new Vector3(-x*.49f+s*x*.32f,.36f,z*.61f),new Vector3(.10f,.72f,.62f),madera*.86f);
        Pieza(casa,new Vector3(-x*.49f,.83f,z*.62f),new Vector3(x*.45f,.03f,.48f),crema);
        Pieza(casa,new Vector3(-x*.49f,.87f,z*.62f),new Vector3(.21f,.048f,.28f),turquesa);
        Pieza(casa,new Vector3(-x*.50f,.28f,z*.22f),new Vector3(.52f,.12f,.50f),madera);
        Pieza(casa,new Vector3(-x*.50f,.50f,z*.15f),new Vector3(.48f,.52f,.08f),madera);
        Pieza(casa,new Vector3(0,.037f,.15f),new Vector3(1.08f,.025f,2.43f),turquesa*.91f);
        for(int fila=0;fila<4;fila++)
            Pieza(casa,new Vector3(0,.054f,-.78f+fila*.63f),new Vector3(.95f,.012f,.10f),crema*.72f);

        // Tablero de operaciones o estante de cocina según el edificio.
        Pieza(casa,new Vector3(-x*.46f,1.66f,z-.28f),new Vector3(x*.82f,.76f,.085f),madera*.72f);
        Pieza(casa,new Vector3(-x*.46f,1.66f,z-.334f),new Vector3(x*.74f,.62f,.035f),urbano?turquesa:crema);
        for(int i=0;i<4;i++)
            Pieza(casa,new Vector3(-x*.73f+i*x*.16f,1.49f+.1f*(i%2),z-.355f),
                new Vector3(x*.10f,.23f,.012f),i%2==0?new Color(.91f,.62f,.22f):new Color(.81f,.86f,.75f));
        Pieza(casa,new Vector3(x*.73f,.47f,-z*.22f),new Vector3(.66f,.92f,z*.72f),urbano?turquesa:madera,true);
        Pieza(casa,new Vector3(x*.73f,.94f,-z*.22f),new Vector3(.79f,.083f,z*.78f),crema*.81f);
        Color esmalte=new Color(.24f,.52f,.59f);
        Pieza(casa,new Vector3(x*.74f,1.08f,-z*.30f),new Vector3(.24f,.23f,.25f),esmalte);
        Pieza(casa,new Vector3(x*.74f,1.215f,-z*.30f),new Vector3(.29f,.051f,.29f),metales);
        Pieza(casa,new Vector3(x*.73f,1.04f,-z*.10f),new Vector3(.27f,.12f,.31f),new Color(.69f,.24f,.17f));
        Pieza(casa,new Vector3(x*.71f,1.13f,-z*.10f),new Vector3(.063f,.067f,.22f),metales);
        Pieza(casa,new Vector3(.13f,techo-.21f,.10f),new Vector3(.55f,.18f,.55f),crema);
        Pieza(casa,new Vector3(.13f,techo-.31f,.10f),new Vector3(.36f,.072f,.34f),new Color(1f,.85f,.44f));
    }

    static readonly Color metales=new Color(.40f,.50f,.51f);

    void Pieza(Interior casa,Vector3 p,Vector3 medida,Color color,bool barrera=false)
    {
        var r=medida*.5f;
        var a=casa.Mundo(p+new Vector3(-r.x,-r.y,-r.z));
        var b=casa.Mundo(p+new Vector3(r.x,-r.y,-r.z));
        var c=casa.Mundo(p+new Vector3(r.x,r.y,-r.z));
        var d=casa.Mundo(p+new Vector3(-r.x,r.y,-r.z));
        var fondo=casa.giro*Vector3.forward*medida.z;
        Tejar(a,b,c,d,color);
        Tejar(b,b+fondo,c+fondo,c,color*.94f);
        Tejar(a+fondo,a,d,d+fondo,color*.88f);
        Tejar(c+fondo,b+fondo,a+fondo,d+fondo,color*.90f);
        Tejar(d,c,c+fondo,d+fondo,color*1.07f);
        Tejar(a+fondo,b+fondo,b,a,color*.72f);
        if(barrera)casa.obstaculos.Add(new Rect(p.x-r.x-.19f,p.z-r.z-.19f,medida.x+.38f,medida.z+.38f));
    }

    public bool BajoTecho(Vector3 p)
    {
        foreach(var casa in interiores)
            if(casa.Dentro(casa.Local(p)))return true;
        return false;
    }

    public bool PasoInterior(Vector2 p,out float suelo)
    {
        suelo=PisoCaminar(p.x,p.y);
        foreach(var casa in interiores)
        {
            Vector3 local=casa.Local(new Vector3(p.x,casa.pie.y,p.y));
            if(Mathf.Abs(local.x)>casa.ancho*.50f+.25f||local.z>casa.fondo*.5f+.25f||local.z<-casa.fondo*.5f-2.8f)continue;
            foreach(var pared in casa.obstaculos)
                if(pared.Contains(new Vector2(local.x,local.z)))return false;
            if(casa.Dentro(local))suelo=casa.pie.y;
            else if(Mathf.Abs(local.x)<casa.acceso*.5f+.07f && local.z<=-casa.fondo*.5f)
                suelo=SueloAcceso(casa,local.x,Mathf.InverseLerp(-casa.fondo*.5f,-casa.fondo*.5f-2.8f,local.z)).y;
            else if(local.z> -casa.fondo*.5f&&Mathf.Abs(local.x)<casa.ancho*.5f+.19f)return false;
            break;
        }
        return true;
    }
}

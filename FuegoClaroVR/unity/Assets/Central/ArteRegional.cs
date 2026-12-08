using UnityEngine;

public partial class PaisajeFC
{
    static readonly Color Tronco = new Color(.40f, .195f, .07f);
    static readonly Color HojaFria = new Color(.075f, .44f, .22f);
    static readonly Color HojaClara = new Color(.29f, .67f, .26f);
    static readonly Color Terracota = new Color(.76f, .15f, .063f);

    void Arbol(Vector3 pie, float altura, float giro, bool pino, bool detalle)
    {
        SombraVegetal(pie,altura*.39f);
        Vector3 eje = new Vector3(Mathf.Cos(giro), 0, Mathf.Sin(giro));
        float curva = Mathf.Sin(giro * 2.7f);
        Color corteza = region==4?new Color(.45f,.35f,.28f):Color.Lerp(Tronco,new Color(.52f,.33f,.17f),.45f);
        Vector3 medio = pie + Vector3.up * (altura * .31f) + eje * altura * (.035f * curva);
        Vector3 horquilla = medio + Vector3.up * (altura * .32f) + eje * altura * .044f;
        Segmento(pie,medio,altura*.061f,altura*.039f,6,corteza*.80f);
        Segmento(medio,horquilla,altura*.039f,altura*.020f,5,corteza);
        if (pino)
        {
            int capas = detalle ? 5 : 4;
            for (int i = 0; i < capas; i++)
            {
                float fraccion = i / (float)(capas - 1);
                float y = Mathf.Lerp(.21f, .79f, fraccion);
                var verde = Color.Lerp(new Color(.093f,.34f,.24f),new Color(.38f,.67f,.35f),fraccion*.62f+(i%2)*.25f);
                Pico(pie + Vector3.up * (altura * y), altura * Mathf.Lerp(.28f, .11f, fraccion),
                    altura * Mathf.Lerp(.38f, .24f, fraccion), detalle?8:6, verde, giro+i*.42f);
            }
            return;
        }

        float tinte=.5f+.5f*Mathf.Sin(giro*3.1f);
        Color copa=region==4?Color.Lerp(VerdePaloSanto,new Color(.54f,.62f,.23f),tinte*.75f)
            :Color.Lerp(HojaFria,HojaClara,tinte*.82f);
        if(region==1 && tinte>.85f)copa=Color.Lerp(copa,new Color(.88f,.63f,.16f),.72f);
        float ancho=region==4?.34f:region==3?.36f:.3f;
        CopaFacetada(horquilla+Vector3.up*altura*.16f,altura*ancho,altura*.235f,giro,copa,.86f,detalle?7:5);

        int ramas=detalle?4:2;
        for (int i = 0; i < ramas; i++)
        {
            float a=giro+i*Mathf.PI*2/ramas;
            var rumbo=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            float brazo=region==4?.29f:.25f;
            Vector3 codo=Vector3.Lerp(medio,horquilla,.57f)+rumbo*(altura*brazo*.55f);
            Vector3 rama=horquilla+rumbo*(altura*brazo)+Vector3.up*altura*(.035f+.04f*Mathf.Sin(i*2+giro));
            Segmento(Vector3.Lerp(medio,horquilla,.42f),codo,altura*.027f,altura*.016f,4,corteza*.86f);
            Segmento(codo,rama,altura*.016f,altura*.007f,4,corteza);
            Color hoja=Color.Lerp(copa,copa*(i%2==0?.70f:1.30f),.77f);
            CopaFacetada(rama+Vector3.up*altura*.084f,altura*.226f,altura*.165f,giro+i,hoja,1f,detalle?6:5);
        }
    }

    void CopaFacetada(Vector3 p,float radio,float alto,float giro,Color color,float fondo,int lados)
    {
        var cima=p+new Vector3(radio*.11f,alto,-radio*.12f);
        var baseCopa=p-Vector3.up*(alto*.71f);
        for(int i=0;i<lados;i++)
        {
            float a=giro+i*Mathf.PI*2/lados,b=giro+((i+1)%lados)*Mathf.PI*2/lados;
            Vector3 v=p+RadioCopa(a,radio,alto,fondo), w=p+RadioCopa(b,radio,alto,fondo);
            Vector3 u=p+Vector3.up*(alto*.56f)+RadioCopa(a+.23f,radio*.75f,alto,fondo);
            Vector3 t=p+Vector3.up*(alto*.56f)+RadioCopa(b+.23f,radio*.75f,alto,fondo);
            Tri(v,u,w,color*.92f,new Vector3(.3f,1,.3f));
            Tri(w,u,t,color,new Vector3(.3f,1,1));
            Tri(u,cima,t,color*1.13f,Vector3.one);
            Tri(w,baseCopa,v,color*.69f);
        }
    }

    static Vector3 RadioCopa(float a,float radio,float alto,float fondo)
    {
        float radioIrregular=radio*(.92f+.13f*Mathf.Sin(a*3+.75f));
        return new Vector3(Mathf.Cos(a)*radioIrregular,alto*.14f*Mathf.Sin(3*a),Mathf.Sin(a)*radioIrregular*fondo);
    }

    void Segmento(Vector3 a, Vector3 b, float radioA, float radioB, int lados, Color color)
    {
        Vector3 eje = (b - a).normalized;
        Vector3 u = Vector3.Cross(eje, Vector3.forward).normalized;
        Vector3 v = Vector3.Cross(u, eje).normalized;
        for (int i = 0; i < lados; i++)
        {
            float t = i * 2 * Mathf.PI / lados, siguiente = (i + 1) * 2 * Mathf.PI / lados;
            Vector3 p = u * Mathf.Cos(t) + v * Mathf.Sin(t);
            Vector3 q = u * Mathf.Cos(siguiente) + v * Mathf.Sin(siguiente);
            Tejar(a + p * radioA, a + q * radioA, b + q * radioB, b + p * radioB, color);
        }
    }

    void Volumen(Vector3 centro, float radio, float altura, float giro, Color color)
    {
        const int lados = 6;
        for (int i = 0; i < lados; i++)
        {
            float t = giro + i * Mathf.PI / 3, sig = t + Mathf.PI / 3;
            var a = centro + new Vector3(Mathf.Cos(t) * radio, 0, Mathf.Sin(t) * radio);
            var b = centro + new Vector3(Mathf.Cos(sig) * radio, 0, Mathf.Sin(sig) * radio);
            var cima = centro + Vector3.up * altura;
            var baseCopa = centro - Vector3.up * (altura * .63f);
            Tri(a, cima, b, color * (i % 2 == 0 ? 1.1f : .88f));
            Tri(b, baseCopa, a, color * .78f);
        }
    }


}





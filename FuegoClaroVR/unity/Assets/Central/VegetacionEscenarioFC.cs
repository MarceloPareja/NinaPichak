using UnityEngine;

public partial class PaisajeFC
{
    void VegetacionEscenica()
    {
        int cantidad=region==3?315:region==1?230:region==2?196:228;
        Vector2 rumbo=(puntoBarrio-Inicio).normalized;
        Vector2 lateral=new Vector2(rumbo.y,-rumbo.x);
        for(int i=0;i<cantidad;i++)
        {
            float t=R(.04f,1f);
            Vector2 lugar=Senda(t)+lateral*(i%2==0?1:-1)*R(2.15f,24f)+rumbo*R(-3,3);
            if(lugar.sqrMagnitude>Radio*Radio || CercaSenda(lugar.x,lugar.y,1.92f) || EnEdificio(lugar.x,lugar.y)
                || EnClaroFuego(lugar,6.6f)||EnResguardo(lugar,.8f))continue;
            Vector3 p=SueloVisual(lugar);
            if(EnAgua(p.x,p.z,p.y)||Glaciar(p.x,p.z))continue;
            if(PisoAlpino(p.x,p.z))
            {
                byte suelo=Cobertura(p.x,p.z);
                if(suelo!=GeografiaFocoFC.Bosque)
                {
                    if(suelo==GeografiaFocoFC.SueloDesnudo)
                        Volumen(p-Vector3.up*.12f,R(.3f,1.2f),R(.20f,.62f),i,new Color(.41f,.42f,.37f));
                    else Mata(p,R(.35f,.76f),7);
                    continue;
                }
            }
            if(region==3)
            {
                if(i%9==0)Palmera(p,R(4.1f,9.1f),R(0,6.28f));
                else if(i%4==0) Helecho(p,R(.66f,1.42f));
                else if(i%3==0) Arbol(p-Vector3.up*.15f,R(4.8f,11.8f),R(0,6.28f),false,true);
                else Flores(p,new Color(.81f,.17f,.12f));
            }
            else if(region==1)
            {
                if(i%9==0)Palmera(p,R(5.2f,9.4f),R(0,6.28f));
                else if(i%3==0) Helecho(p,R(.4f,.92f));
                else Flores(p,new Color(.99f,.62f,.10f));
            }
            else if(region==2)
            {
                if(i%11==0) Arbol(p,R(3.9f,8.3f),R(0,6.28f),true,true);
                else if(i%5==0) Volumen(p-Vector3.up*.21f,R(.7f,2f),R(.45f,1.11f),i,new Color(.41f,.42f,.37f));
                else if(i%3==0)Flores(p,new Color(.65f,.31f,.62f));
                else Mata(p,R(.41f,.82f),8);
            }
            else if(i%11==0)Arbol(p,R(4.6f,7.1f),R(0,6.28f),false,true);
            else if(i%7==0)CactusIsla(p,R(1.3f,2.7f),R(0,6.28f));
            else if(i%3==0)Flores(p,new Color(.94f,.69f,.20f));
            else Volumen(p+Vector3.up*.19f,R(.26f,.87f),R(.24f,.66f),i,new Color(.24f,.45f,.15f));
        }

        if(region==1 && costaAdaptada)
        {
            for(int i=0;i<34;i++)
            {
                Vector2 orilla=PuntoDeOrilla(-116+i*6.7f,R(17,37));
                Vector3 p=SueloVisual(orilla);
                if(!EnAgua(p.x,p.z,p.y) && !EnEdificio(p.x,p.z) && !CercaSenda(p.x,p.z,2.1f) && !EnClaroFuego(orilla,7))
                    Palmera(p,R(5.3f,11f),R(0,6.28f));
            }
        }
    }

    void Palmera(Vector3 p,float alto,float giro)
    {
        SombraVegetal(p,alto*.36f);
        var sesgo=new Vector3(Mathf.Cos(giro),0,Mathf.Sin(giro))*alto*.15f;
        Vector3 medio=p+Vector3.up*(alto*.53f)+sesgo*.39f;
        Vector3 cima=p+Vector3.up*alto+sesgo;
        Segmento(p,medio,alto*.035f,alto*.022f,6,new Color(.44f,.30f,.17f));
        Segmento(medio,cima,alto*.022f,alto*.013f,6,new Color(.57f,.42f,.25f));
        Corona(cima,alto*.41f,giro,9,new Color(.13f,.48f,.15f),true);
        Corona(cima+Vector3.up*(alto*.028f),alto*.28f,giro+.32f,6,new Color(.34f,.60f,.17f),true);
    }

    void Helecho(Vector3 p,float escala) => Corona(p+Vector3.up*(escala*.5f),escala,R(0,6.28f),6,new Color(.25f,.51f,.105f),false);

    void Corona(Vector3 raiz,float largo,float giro,int hojas,Color color,bool palma)
    {
        for(int i=0;i<hojas;i++)
        {
            float a=giro+i*Mathf.PI*2/hojas;
            var eje=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            var lado=Vector3.Cross(Vector3.up,eje);
            float l=largo*R(.76f,1.13f);
            var medio=raiz+eje*l*.51f+Vector3.up*l*.17f;
            var punta=raiz+eje*l-Vector3.up*l*(palma?.29f:.04f);
            var clave=lado*(l*.16f);
            Color sombra=Color.Lerp(color,new Color(.31f,.58f,.12f),R(.12f,.78f));
            Tri(raiz,medio+clave,medio,sombra*.80f,new Vector3(0,.45f,.45f));
            Tri(raiz,medio,medio-clave,sombra,new Vector3(0,.45f,.45f));
            Tri(medio,medio+clave,punta,sombra*.86f,new Vector3(.45f,.45f,1));
            Tri(medio-clave,medio,punta,sombra,new Vector3(.45f,.45f,1));
            Tri(medio,medio+clave,raiz,sombra*.57f,new Vector3(.45f,.45f,0));
            Tri(medio-clave,medio,raiz,sombra*.73f,new Vector3(.45f,.45f,0));
        }
    }

    void Flores(Vector3 p,Color color)
    {
        for(int k=0;k<3;k++)
        {
            Vector3 pie=p+new Vector3(R(-.33f,.33f),-.035f,R(-.33f,.33f));
            float h=R(.18f,.43f);
            var cima=pie+Vector3.up*h;
            Segmento(pie,cima,.021f,.012f,3,new Color(.20f,.38f,.12f));
            Volumen(cima,R(.075f,.125f),.037f,k,color);
            Volumen(cima+Vector3.up*.029f,.036f,.023f,k,new Color(.98f,.71f,.20f));
        }
    }
}

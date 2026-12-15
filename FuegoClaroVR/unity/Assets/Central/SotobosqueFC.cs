using UnityEngine;

public partial class PaisajeFC
{
    static readonly Color[] PastoSombra = {
        Color.gray,new Color(.20f,.39f,.12f),new Color(.26f,.39f,.13f),new Color(.095f,.33f,.145f),new Color(.29f,.38f,.155f)
    };
    static readonly Color[] PastoPunta = {
        Color.gray,new Color(.66f,.70f,.27f),new Color(.75f,.64f,.28f),new Color(.39f,.65f,.20f),new Color(.62f,.62f,.23f)
    };

    void VestirSuelo()
    {
        float radio=region==2?129:103;
        var eje=(puntoBarrio-Inicio).normalized;
        var flanco=new Vector2(eje.y,-eje.x);
        for(float z=-radio;z<radio;z+=7f)
        for(float x=-radio;x<radio;x+=7f)
        {
            var centro=Inicio+new Vector2(x+R(-3.5f,3.5f),z+R(-3.5f,3.5f));
            if((centro-Inicio).sqrMagnitude>radio*radio||Ruido(centro.x,centro.y,22)<.37f)continue;
            BordeVegetal(centro,R(1.9f,3.3f),region==2?5:3);
        }

        for(int i=0;i<68;i++)
        {
            Vector2 p=Senda(.045f+i*.0137f)+flanco*(i%2==0?1:-1)*R(2.9f,9.4f)+eje*R(-1.3f,1.3f);
            BordeVegetal(p,R(.85f,1.9f),5);
            if(!LugarParaPlanta(p,out Vector3 suelo))continue;
            if(region==2&&i%3==0)
            {
                Mata(suelo,R(.72f,1.24f),10);
                if(i%2==0)FlorDeAltura(suelo,R(.65f,1.07f));
            }
            else if(region==4&&i%6==0)
            {
                CactusIsla(suelo,R(1.8f,3.15f),R(0,2*Mathf.PI));
                Flores(suelo+new Vector3(.23f,0,.41f),new Color(.89f,.62f,.10f));
            }
        }

        if(region==4)JardinesDeLava();
    }

    bool LugarParaPlanta(Vector2 p,out Vector3 suelo)
    {
        suelo=default;
        if(p.sqrMagnitude>(Radio-3)*(Radio-3)||CercaSenda(p.x,p.y,1.86f)||EnEdificio(p.x,p.y)
            ||EnClaroFuego(p,6.4f)||EnResguardo(p)||(p-puntoBarrio).sqrMagnitude<12*12) return false;
        suelo=SueloVisual(p);
        return suelo.y>.66f&&!EnAgua(p.x,p.y,suelo.y)&&!Glaciar(p.x,p.y);
    }

    void BordeVegetal(Vector2 centro,float radio,int matas)
    {
        for(int j=0;j<matas;j++)
        {
            Vector2 p=centro+new Vector2(R(-radio,radio),R(-radio,radio));
            if(!LugarParaPlanta(p,out Vector3 pie))continue;
            float h=region==2?R(.38f,.86f):R(.27f,.64f);
            Pastos(pie,h,R(0,2*Mathf.PI));
        }
    }

    void Pastos(Vector3 pie,float alto,float giro)
    {
        Color oscuro=PastoSombra[region], claro=PastoPunta[region];
        for(int i=0;i<4;i++)
        {
            float a=giro+i*2.39f;
            var frente=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            var lado=new Vector3(-frente.z,0,frente.x);
            float h=alto*R(.62f,1.11f);
            var baseHoja=pie+frente*(h*.12f)-Vector3.up*.03f;
            var curva=baseHoja+frente*(h*.19f)+Vector3.up*(h*.64f);
            var punta=baseHoja+frente*(h*.54f)+Vector3.up*h;
            Vector3 izquierda=curva-lado*(h*.095f), derecha=curva+lado*(h*.095f);
            Color tinta=Color.Lerp(oscuro,claro,R(.35f,.90f));
            Tri(baseHoja,izquierda,derecha,oscuro,new Vector3(0,.50f,.50f));
            Tri(baseHoja,derecha,izquierda,oscuro*.87f,new Vector3(0,.50f,.50f));
            Tri(izquierda,punta,derecha,tinta,new Vector3(.50f,1,.50f));
            Tri(derecha,punta,izquierda,tinta*.86f,new Vector3(.50f,1,.50f));
        }
    }

    void FlorDeAltura(Vector3 pie,float h)
    {
        Color violeta=Color.Lerp(new Color(.45f,.29f,.65f),new Color(.78f,.51f,.72f),R(0,1));
        var espiga=pie+Vector3.up*(h*.75f);
        Helecho(pie,h*.64f);
        Segmento(pie,espiga,.023f,.012f,4,PastoSombra[2]);
        CopaFacetada(espiga,h*.14f,h*.22f,R(0,6.28f),violeta,.81f,5);
    }

    void JardinesDeLava()
    {
        for(int i=0;i<89;i++)
        {
            float a=i*2.39996f, r=R(91,171);
            var p=new Vector2(Mathf.Cos(a)*r,Mathf.Sin(a)*r);
            if(CostaIsla(p.x,p.y)<7||!LugarParaPlanta(p,out Vector3 pie))continue;
            float giro=R(0,2*Mathf.PI);
            Volumen(pie-Vector3.up*.14f,R(.61f,1.63f),R(.32f,.82f),giro,new Color(.23f,.22f,.24f));
            p+=new Vector2(Mathf.Cos(giro),Mathf.Sin(giro))*2.1f;
            if(!LugarParaPlanta(p,out pie))continue;
            CactusIsla(pie,R(1.7f,3.4f),giro);
            BordeVegetal(p,1.6f,5);
        }
    }
}

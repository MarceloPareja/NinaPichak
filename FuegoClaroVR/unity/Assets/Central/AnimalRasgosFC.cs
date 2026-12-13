using System.Collections.Generic;
using UnityEngine;

public sealed partial class AnimalVisualFC
{
    readonly List<Transform> pupilas=new List<Transform>(2);
    readonly List<Transform> orejasMoviles=new List<Transform>(2);
    readonly List<Quaternion> girosOreja=new List<Quaternion>(2);
    float latidoCara;

    void AnimarRostro(float delta,bool alerta,float carga)
    {
        latidoCara+=delta;
        float ciclo=alerta?3.85f:4.6f;
        float parpadeo=Mathf.Repeat(latidoCara+faseInicial*.39f,ciclo);
        float cierre=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(ciclo-.155f,ciclo,parpadeo));
        foreach(var ojo in pupilas)
            ojo.localScale=new Vector3(1,Mathf.Lerp(1,.045f,cierre),1);
        for(int i=0;i<orejasMoviles.Count;i++)
        {
            float lado=i==0?-1:1;
            float gesto=Mathf.Sin(fase*3.2f+i*.48f)*2.1f+
                Mathf.Pow(.5f+.5f*Mathf.Sin(fase*1.89f+i*1.3f),14)*7f;
            if(tipo==AnimalFC.Perro||tipo==AnimalFC.Ternero)gesto+=Mathf.Sin(paso)*marcha*5f;
            orejasMoviles[i].localRotation=girosOreja[i]*Quaternion.Euler(gesto+(alerta?-10:0)+carga*5,
                lado*(carga*-7+(alerta?6:0)),gesto*.43f*lado);
        }
    }

    void DibujarOjo(Transform padre,Formas piel,Vector3 centro,Vector3 radios,Vector3 rumbo,
        float r,Color alrededor,Color iris,bool reptil=false)
    {
        rumbo.Normalize();
        Vector3 baseOjo=centro+Vector3.Scale(radios,rumbo)*.956f;
        Quaternion giro=Quaternion.LookRotation(rumbo,Vector3.up);
        var ojo=Nodo("Ojo articulado",padre,baseOjo);
        ojo.localRotation=giro;
        pupilas.Add(ojo);
        var partes=new Formas();
        partes.Ovalo(Vector3.forward*r*.019f,new Vector3(r*1.18f,r*.91f,r*.21f),alrededor,9,4);
        partes.Ovalo(Vector3.forward*r*.14f,new Vector3(r*.95f,r*.81f,r*.24f),
            new Color(.093f,.061f,.044f),10,5);
        partes.Ovalo(Vector3.forward*r*.29f,new Vector3(r*.69f,r*.67f,r*.13f),iris,10,4);
        partes.Ovalo(new Vector3(r*.055f,0,r*.40f),new Vector3(r*(reptil?.28f:.51f),r*.55f,r*.075f),
            new Color(.029f,.023f,.018f),9,4);
        partes.Ovalo(new Vector3(-r*.22f,r*.22f,r*.46f),new Vector3(r*.19f,r*.20f,r*.054f),
            new Color(1,.96f,.85f),7,3);
        partes.Ovalo(new Vector3(r*.27f,-r*.15f,r*.46f),new Vector3(r*.083f,r*.078f,r*.032f),new Color(.84f,.89f,.88f),6,3);
        CrearMalla(ojo,partes);
        piel.Parche(centro,radios,rumbo,.22f,.165f,alrededor,9);
    }

    void OrejaMamifero(float cr,int lado,Color piel,Color borde)
    {
        Vector3 punto;
        float largo,ancho;
        bool doblada=tipo==AnimalFC.Perro||tipo==AnimalFC.Ternero;
        bool redonda=tipo==AnimalFC.Tapir||tipo==AnimalFC.Capibara;
        switch(tipo)
        {
            case AnimalFC.Conejo:
                punto=new Vector3(lado*.033f,.225f,-.024f);largo=.223f;ancho=.036f;break;
            case AnimalFC.Llama:
                punto=new Vector3(lado*.053f,.160f,-.025f);largo=.17f;ancho=.026f;break;
            case AnimalFC.Oveja:
                punto=new Vector3(lado*.143f,.050f,-.020f);largo=.148f;ancho=.039f;break;
            case AnimalFC.Perro:
                punto=new Vector3(lado*.077f,.106f,-.016f);largo=.178f;ancho=.051f;break;
            case AnimalFC.Ternero:
                punto=new Vector3(lado*.129f,.066f,-.022f);largo=.149f;ancho=.050f;break;
            case AnimalFC.Tapir:
                punto=new Vector3(lado*.047f,.074f,-.020f);largo=.088f;ancho=.043f;break;
            case AnimalFC.Capibara:
                punto=new Vector3(lado*.036f,.069f,-.020f);largo=.074f;ancho=.036f;break;
            default:
                punto=new Vector3(lado*.065f,.100f,-.032f);largo=.125f;ancho=.044f;break;
        }
        var nodo=Nodo("Oreja",cabeza,new Vector3(lado*cr*.66f,cr*.61f,-cr*.31f));
        orejasMoviles.Add(nodo);girosOreja.Add(nodo.localRotation);
        var forma=new Formas();
        float mitad=redonda?.61f:.45f;
        Vector3 codo=punto*mitad;
        Vector3 extremo=doblada?punto+new Vector3(lado*.026f,-largo*.43f,.024f):punto;
        if(doblada)codo=punto*.72f+Vector3.up*.013f;
        Vector3 perfil=Vector3.Cross((codo+extremo).normalized,Vector3.forward).normalized;
        Color interior=Color.Lerp(piel,new Color(.75f,.49f,.43f),tipo==AnimalFC.Conejo?.76f:.53f);
        forma.Pabellon(Vector3.zero,codo,extremo,perfil,ancho,redonda?.59f:.21f,borde,interior);
        CrearMalla(nodo,forma);
    }

    void HocicoMamifero(Formas cara,Vector3 centro,float cr,Color piel,Color claro,Color oscuro)
    {
        bool conejo=tipo==AnimalFC.Conejo,ternero=tipo==AnimalFC.Ternero,capibara=tipo==AnimalFC.Capibara;
        bool perro=tipo==AnimalFC.Perro,llama=tipo==AnimalFC.Llama,tapir=tipo==AnimalFC.Tapir;
        float largo=capibara?.85f:perro?.76f:llama?.68f:tapir?.79f:.55f;
        float ancho=ternero?.90f:capibara?.81f:conejo?.73f:.66f;
        Color labio=ternero?Color.Lerp(claro,new Color(.79f,.53f,.48f),.55f):claro;
        cara.Ovalo(centro+new Vector3(0,-cr*.15f,cr*.10f),new Vector3(cr*ancho,cr*.43f,cr*largo),labio,10,5);
        cara.Ovalo(centro+new Vector3(0,-cr*.38f,cr*.16f),new Vector3(cr*ancho*.78f,cr*.21f,cr*largo*.84f),
            Color.Lerp(claro,piel,.37f),8,4);

        if(tapir)
        {
            Vector3 puente=centro+new Vector3(0,.009f,cr*.46f);
            Vector3 nariz=puente+new Vector3(0,-cr*.59f,cr*.46f);
            cara.Tubo(puente,nariz,cr*.48f,cr*.29f,Color.Lerp(claro,oscuro,.40f),9);
            cara.Ovalo(nariz,new Vector3(cr*.29f,cr*.21f,cr*.34f),oscuro,8,4);
            for(int lado=-1;lado<=1;lado+=2)
                cara.Ovalo(nariz+new Vector3(lado*cr*.15f,-cr*.02f,cr*.29f),Vector3.one*cr*.091f,oscuro*.57f,6,3);
            return;
        }
        float narizZ=largo*.88f;
        Vector3 narizCentro=centro+new Vector3(0,cr*.04f,cr*narizZ);
        Color narizColor=conejo?new Color(.48f,.28f,.28f):ternero?new Color(.58f,.37f,.35f):oscuro;
        if(conejo)
        {
            for(int lado=-1;lado<=1;lado+=2)
                cara.Ovalo(centro+new Vector3(lado*cr*.29f,-cr*.17f,cr*.35f),
                    new Vector3(cr*.40f,cr*.29f,cr*.43f),claro*1.06f,9,4);
            cara.Gema(narizCentro+Vector3.forward*cr*.24f,new Vector3(cr*.27f,cr*.15f,cr*.14f),narizColor,6);
        }
        else
        {
            float n=ternero||capibara||tipo==AnimalFC.Pecari?.66f:.45f;
            cara.Ovalo(narizCentro+Vector3.forward*cr*.14f,new Vector3(cr*n,cr*.22f,cr*.24f),narizColor,10,4);
            for(int lado=-1;lado<=1;lado+=2)
                cara.Ovalo(narizCentro+new Vector3(lado*cr*n*.54f,cr*.022f,cr*.356f),
                    new Vector3(cr*.079f,cr*.050f,cr*.024f),oscuro*.54f,6,3);
        }
        for(int lado=-1;lado<=1;lado+=2)
        {
            Vector3 comienzo=narizCentro+new Vector3(lado*cr*.085f,-cr*.245f,cr*.29f);
            Vector3 final=comienzo+new Vector3(lado*cr*.38f,-cr*.065f,-cr*.09f);
            cara.Tubo(comienzo,final,cr*.030f,cr*.018f,Color.Lerp(piel,oscuro,.53f),5);
            if(!conejo&&!perro)continue;
            for(int i=0;i<3;i++)
                cara.Gema(centro+new Vector3(lado*cr*(.30f+i*.13f),-cr*(.065f+(i%2)*.106f),cr*(.69f-.058f*i)),
                    Vector3.one*cr*.036f,Color.Lerp(claro,oscuro,.45f),4);
        }
    }

    sealed partial class Formas
    {
        internal void Parche(Vector3 centro,Vector3 radios,Vector3 rumbo,float ancho,float alto,Color color,int n)
        {
            Vector3 lado=Vector3.Cross(Vector3.up,rumbo).normalized;
            Vector3 arriba=Vector3.Cross(rumbo,lado).normalized;
            if(lado.sqrMagnitude<.01f){lado=Vector3.right;arriba=Vector3.forward;}
            Vector3 vertice=centro+Vector3.Scale(radios,rumbo)*1.011f;
            for(int i=0;i<n;i++)
            {
                var p=PuntoParche(i);var q=PuntoParche(i+1);
                if(Vector3.Dot(Vector3.Cross(p-vertice,q-vertice),rumbo)>0)Tri(vertice,p,q,color);
                else Tri(vertice,q,p,color);
            }
            Vector3 PuntoParche(int i)
            {
                float a=i*2*Mathf.PI/n;
                var d=(rumbo+lado*(Mathf.Cos(a)*ancho)+arriba*(Mathf.Sin(a)*alto)).normalized;
                return centro+Vector3.Scale(radios,d)*1.019f;
            }
        }

        internal void Pabellon(Vector3 pie,Vector3 curva,Vector3 punta,Vector3 eje,float ancho,
            float redondez,Color borde,Color interior)
        {
            var a=pie-eje*ancho*.70f;var b=pie+eje*ancho*.70f;
            var c=curva-eje*ancho;var d=curva+eje*ancho;
            var e=punta-eje*ancho*redondez;var f=punta+eje*ancho*redondez;
            Vector3 h=Vector3.forward*ancho*.38f;
            Quad(a,b,c,d,borde);Quad(c,d,e,f,borde);
            Quad(a-h,b-h,c-h,d-h,borde*.85f);Quad(c-h,d-h,e-h,f-h,borde*.85f);
            Quad(a,a-h,c,c-h,borde*.88f);Quad(b,b-h,d,d-h,borde*.88f);
            Quad(c,c-h,e,e-h,borde*.88f);Quad(d,d-h,f,f-h,borde*.88f);Quad(e,e-h,f,f-h,borde*.88f);
            Vector3 tela=Vector3.forward*.0017f;
            Quad(Vector3.Lerp(pie,curva,.17f)-eje*ancho*.39f+tela,Vector3.Lerp(pie,curva,.17f)+eje*ancho*.39f+tela,
                curva-eje*ancho*.65f+tela,curva+eje*ancho*.65f+tela,interior);
            Quad(curva-eje*ancho*.65f+tela,curva+eje*ancho*.65f+tela,
                Vector3.Lerp(curva,punta,.75f)-eje*ancho*redondez*.43f+tela,
                Vector3.Lerp(curva,punta,.75f)+eje*ancho*redondez*.43f+tela,interior);

            void Quad(Vector3 a0,Vector3 b0,Vector3 c0,Vector3 d0,Color color)
            {
                Tri(a0,b0,c0,color);Tri(b0,d0,c0,color);
                Tri(a0,c0,b0,color);Tri(b0,c0,d0,color);
            }
        }
    }
}

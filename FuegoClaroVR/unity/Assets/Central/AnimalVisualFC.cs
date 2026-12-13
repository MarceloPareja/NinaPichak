using System.Collections.Generic;
using UnityEngine;

internal enum AnimalFC { Perro, Ternero, Iguana, Llama, Oveja, Conejo, Tapir, Capibara, Pecari, Tortuga, Pinzon }

public sealed partial class AnimalVisualFC : MonoBehaviour
{
    static readonly string[] Nombres={"Perro","Ternero","Iguana","Llama joven","Oveja","Conejo",
        "Tapir joven","Capibara joven","Pecarí joven","Tortuga joven","Pinzón"};
    internal static string Nombre(AnimalFC especie)=>Nombres[(int)especie];

    readonly List<Mesh> mallas=new List<Mesh>();
    readonly List<Transform> patas=new List<Transform>();
    Transform torso,cabeza,cola,senal;
    Material material;
    MaterialPropertyBlock propiedades;
    float alturaSenal,fase,faseInicial,paso,marcha;
    Vector3[] origenPatas;
    AudioFaunaFC audio;
    AnimalFC tipo;
    Vector3 apoyoTorso;

    internal float Estatura=>alturaSenal-.36f;
    internal Vector3 CentroApoyo=>apoyoTorso;

    internal void Crear(AnimalFC especie,Material pintura,float variacion)
    {
        material=pintura;tipo=especie;
        propiedades=new MaterialPropertyBlock();
        propiedades.SetFloat("_MapaIncendio",0);propiedades.SetFloat("_TieneZanjas",0);
        fase=faseInicial=variacion*8.7f;
        torso=Nodo("Cuerpo",transform);
        switch(especie)
        {
            case AnimalFC.Tortuga: Tortuga(); break;
            case AnimalFC.Iguana: Iguana(variacion); break;
            case AnimalFC.Pinzon: Ave(); break;
            default: Mamifero(especie,variacion); break;
        }
        senal=Nodo("Marcador del rescate",transform);
        var baliza=new Formas();
        baliza.Gema(Vector3.zero,new Vector3(.115f,.173f,.115f),new Color(1f,.77f,.22f),4);
        CrearMalla(senal,baliza);
        origenPatas=new Vector3[patas.Count];
        for(int i=0;i<patas.Count;i++)origenPatas[i]=patas[i].localPosition;
        audio=new AudioFaunaFC(Nodo("Sonidos de "+Nombre(especie),cabeza).gameObject,especie,variacion);
    }

    internal void SonidoDeTraslado()=>audio?.AlMoverEnBrazos();

    internal void Pose(float delta,float velocidad,bool alerta,float carga,bool aSalvo,float mirarAlFuego=0)
    {
        float ritmo=tipo==AnimalFC.Tortuga?11f:tipo==AnimalFC.Pinzon?18f:tipo==AnimalFC.Conejo?13f:8.4f;
        marcha=Mathf.Lerp(marcha,Mathf.Clamp01(velocidad*.60f),1-Mathf.Exp(-delta*9.5f));
        if(velocidad>.04f)paso+=delta*velocidad*ritmo;
        fase+=delta;
        float aire=Mathf.Sin(fase*3.15f),bote=Mathf.Abs(Mathf.Sin(paso));
        if(tipo==AnimalFC.Conejo||tipo==AnimalFC.Pinzon)bote=Mathf.Pow(bote,.71f)*1.45f;
        torso.localPosition=Vector3.up*Mathf.Lerp(bote*marcha*.054f,aire*.026f,carga);
        torso.localRotation=Quaternion.Euler(-marcha*(alerta?4:2),0,Mathf.Sin(paso)*marcha*4.5f*(1-carga));
        torso.localScale=Vector3.one+new Vector3(.013f,.016f,.006f)*aire*(1-marcha*.75f);
        float cabeceo=Mathf.Sin(fase*1.64f)*4.5f+Mathf.Sin(paso*2)*marcha*4.0f;
        if(cabeza)cabeza.localRotation=Quaternion.Euler(Mathf.Lerp((alerta?-9:2)+cabeceo,7+aire*4,carga),
            Mathf.Lerp(Mathf.Sin(fase*1.31f)*7+mirarAlFuego,Mathf.Sin(fase*2.08f)*12,carga),aire*2);
        AnimarRostro(delta,alerta,carga);
        if(cola)cola.localRotation=Quaternion.Euler(Mathf.Sin(fase*3.1f)*3f,Mathf.Sin(fase*(alerta?8:3.7f))*(alerta?23:11),0);
        for(int i=0;i<patas.Count;i++)
        {
            float desfase=(i%2==0?0:Mathf.PI)+(i>=2?Mathf.Lerp(Mathf.PI*1.48f,Mathf.PI,marcha):0);
            if(tipo==AnimalFC.Conejo)desfase=i<2?0:Mathf.PI*.86f;
            float zancada=Mathf.Sin(paso+desfase);
            float andar=zancada*marcha*(tipo==AnimalFC.Tortuga?24:42);
            patas[i].localRotation=Quaternion.Euler(Mathf.Lerp(andar,i<2?-33:35,carga),0,carga*(i%2==0?-8:8));
            patas[i].localPosition=origenPatas[i]+Vector3.up*(Mathf.Max(0,-zancada)*marcha*.061f*(1-carga));
        }
        senal.gameObject.SetActive(!aSalvo&&carga<.07f);
        senal.localPosition=Vector3.up*(alturaSenal+Mathf.Sin(fase*2.6f)*.047f);
        senal.localRotation=Quaternion.Euler(0,fase*70,0);
        audio.Actualizar(delta,alerta,carga,velocidad,paso);
    }

    void Mamifero(AnimalFC tipo,float variacion)
    {
        bool llama=tipo==AnimalFC.Llama, oveja=tipo==AnimalFC.Oveja, conejo=tipo==AnimalFC.Conejo;
        bool tapir=tipo==AnimalFC.Tapir, capibara=tipo==AnimalFC.Capibara, perro=tipo==AnimalFC.Perro;
        bool ternero=tipo==AnimalFC.Ternero, pecari=tipo==AnimalFC.Pecari;
        Color piel=llama?new Color(.67f,.43f,.24f):oveja?new Color(.79f,.71f,.61f)
            :conejo?new Color(.57f,.46f,.33f):tapir?new Color(.34f,.31f,.34f)
            :capibara?new Color(.50f,.35f,.22f):perro?new Color(.66f,.35f,.16f)
            :ternero?new Color(.83f,.72f,.57f):new Color(.38f,.32f,.29f);
        piel*=Mathf.Lerp(.85f,1.12f,variacion);
        Color claro=Color.Lerp(piel,new Color(.93f,.83f,.66f),.44f);
        Color oscuro=Color.Lerp(piel,new Color(.13f,.095f,.08f),.71f);
        float y=llama?.64f:conejo?.24f:oveja?.42f:tapir?.45f:ternero?.53f:capibara?.32f:.36f;
        float largo=llama?.43f:conejo?.245f:capibara?.39f:perro?.35f:.43f;
        float ancho=conejo?.15f:oveja?.30f:capibara?.24f:.23f;
        float grosor=conejo?.17f:oveja?.25f:capibara?.235f:.22f;
        apoyoTorso=new Vector3(0,y-grosor*.68f,0);
        var cuerpo=new Formas();
        var centroCuerpo=new Vector3(0,y,0);
        var medidaCuerpo=new Vector3(ancho,grosor,largo);
        cuerpo.Ovalo(centroCuerpo,medidaCuerpo,piel,11,6);
        cuerpo.Ovalo(new Vector3(0,y-grosor*.37f,largo*.15f),
            new Vector3(ancho*.86f,grosor*.68f,largo*.77f),Color.Lerp(claro,piel,.35f),10,5);
        if(oveja||llama)
        {
            int copos=oveja?18:12;
            for(int i=0;i<copos;i++)
            {
                float a=i*2.39996f+variacion*2;
                float z=Mathf.Lerp(-.84f,.84f,i/(copos-1f));
                float anchoLocal=Mathf.Sqrt(1-z*z);
                var centro=new Vector3(Mathf.Cos(a)*ancho*.82f*anchoLocal,
                    y+Mathf.Sin(a)*grosor*.80f*anchoLocal,largo*z*.89f);
                var radios=new Vector3(ancho*.33f,grosor*.37f,largo*.22f);
                Color tono=Color.Lerp(piel,claro,.20f+(i%5)*.12f);
                cuerpo.Ovalo(centro,radios,tono,8,4);
            }
        }
        if(tapir||ternero||perro)
        {
            for(int lado=-1;lado<=1;lado+=2)
            for(int i=0;i<(tapir?9:4);i++)
            {
                float z=tapir?Mathf.Lerp(-.79f,.72f,(i%6)/5f):Mathf.Lerp(-.83f,.64f,i/3f);
                float alto=tapir?.13f+(i%3)*.21f:.04f+(i%3)*.29f;
                var rumbo=new Vector3(lado,alto,z).normalized;
                Color tono=tapir?Color.Lerp(piel,claro,.75f):i==0||i==2?oscuro:claro;
                cuerpo.Parche(centroCuerpo,medidaCuerpo,rumbo,tapir?.118f:.33f,tapir?.054f:.24f,tono,8);
            }
        }
        if(pecari)
            cuerpo.Ovalo(new Vector3(0,y+.07f,.21f),new Vector3(ancho*1.06f,.167f,.105f),claro,8,4);

        float hCabeza=y+(llama?.57f:conejo?.13f:ternero?.20f:.16f);
        if(llama)
        {
            Vector3 cuello=new Vector3(0,y+.30f,largo*.75f);
            cuerpo.Tubo(new Vector3(0,y-.035f,largo*.50f),cuello,.151f,.101f,claro,9);
            cuerpo.Tubo(cuello,new Vector3(0,hCabeza-.013f,largo*.98f),.102f,.080f,claro,9);
            cuerpo.Ovalo(new Vector3(0,y+.045f,largo*.75f),new Vector3(.175f,.157f,.136f),piel,10,5);
        }
        else cuerpo.Ovalo(new Vector3(0,y+.045f,largo*.78f),new Vector3(ancho*.78f,grosor*.85f,largo*.31f),piel,8,4);
        CrearMalla(torso,cuerpo);

        cabeza=Nodo("Cabeza",torso,new Vector3(0,hCabeza,largo*(llama?.93f:.83f)));
        var cara=new Formas();
        float cr=conejo?.121f:llama?.137f:capibara?.158f:ternero?.167f:.148f;
        var perfil=new Vector3(cr*(capibara?.90f:1),cr*(conejo?.92f:.89f),cr*(capibara?1.31f:llama?1.12f:1.20f));
        cara.Ovalo(Vector3.zero,perfil,piel,11,6);
        if(llama||oveja)
            for(int i=-1;i<=1;i++)
                cara.Ovalo(new Vector3(i*cr*.34f,cr*.68f,cr*.36f),
                    new Vector3(cr*.45f,cr*.32f,cr*.54f),Color.Lerp(piel,claro,.51f),8,4);
        var boca=new Vector3(0,-cr*.39f,cr*(tapir?1.23f:capibara?1.14f:1.03f));
        HocicoMamifero(cara,boca,cr,piel,claro,oscuro);
        float oreja=conejo?.226f:llama?.17f:perro?.139f:oveja?.068f:.098f;
        for(int lado=-1;lado<=1;lado+=2)
        {
            OrejaMamifero(cr,lado,piel,Color.Lerp(piel,tapir?claro:oscuro,tapir?.67f:.29f));
            var rumboOjo=new Vector3(lado*(perro||ternero?.67f:.85f),.27f,perro||ternero?.70f:.49f);
            Color alrededor=Color.Lerp(piel,oscuro,perro?.56f:.32f);
            DibujarOjo(cabeza,cara,Vector3.zero,perfil,rumboOjo,cr*(conejo?.27f:.235f),
                alrededor,new Color(.42f,.25f,.105f),false);
            cara.Parche(Vector3.zero,perfil,new Vector3(lado*.78f,-.37f,.51f).normalized,.31f,.25f,
                Color.Lerp(claro,piel,capibara?.27f:.57f),8);
            if(ternero)
                cara.Tubo(new Vector3(lado*.108f,.098f,-.045f),new Vector3(lado*.133f,.14f,-.052f),.025f,.009f,claro*.83f,7);
        }
        CrearMalla(cabeza,cara);

        for(int i=0;i<4;i++)
        {
            bool delante=i<2;float lado=i%2==0?-1:1;
            float hombro=y*.76f,avance=delante?largo*.59f:-largo*.65f;
            var cadera=Nodo("Pata",torso,new Vector3(lado*ancho*.65f,hombro,avance));
            var m=new Formas();
            Vector3 rodilla=new Vector3(lado*.015f,-hombro*.49f,delante?.032f:-.037f);
            Vector3 pezuña=new Vector3(lado*.024f,-hombro+.041f,delante?.027f:conejo?.099f:-.020f);
            float r=conejo?.044f:llama?.050f:oveja?.065f:.071f;
            m.Tubo(Vector3.zero,rodilla,r*1.12f,r*.79f,piel,7);
            m.Tubo(rodilla,pezuña,r*.79f,r*.63f,claro,6);
            if(oveja||llama||ternero||pecari)
            {
                for(int s=-1;s<=1;s+=2)
                    m.Ovalo(pezuña+new Vector3(s*r*.35f,0,r*.25f),new Vector3(r*.46f,.039f,r*1.14f),oscuro,7,4);
            }
            else
            {
                m.Ovalo(pezuña+Vector3.forward*.018f,new Vector3(r*.89f,.044f,r*(conejo?1.62f:1.15f)),
                    perro||conejo?Color.Lerp(claro,oscuro,.44f):oscuro,9,4);
                if(perro||conejo)
                    for(int dedo=-1;dedo<=1;dedo++)
                        m.Ovalo(pezuña+new Vector3(dedo*r*.39f,-.008f,r*.95f),new Vector3(r*.26f,.022f,r*.44f),claro*.78f,6,3);
            }
            patas.Add(cadera);CrearMalla(cadera,m);
        }
        cola=Nodo("Cola",torso,new Vector3(0,y+.07f,-largo*.87f));
        var rabo=new Formas();
        if(conejo||oveja)rabo.Ovalo(new Vector3(0,.04f,-.045f),new Vector3(.072f,.076f,.084f),claro,7,4);
        else
        {
            Vector3 curva=new Vector3(.023f,perro?.10f:-.071f,-(perro?.163f:.087f));
            var punta=curva+new Vector3(.017f,perro?.084f:-.086f,-(perro?.112f:.089f));
            rabo.Tubo(Vector3.zero,curva,.043f,.029f,piel,7);
            rabo.Tubo(curva,punta,.029f,perro?.016f:.009f,perro?Color.Lerp(claro,piel,.58f):claro,7);
            if(perro)rabo.Ovalo(punta,new Vector3(.016f,.021f,.024f),claro,7,4);
            if(ternero)rabo.Ovalo(punta,new Vector3(.035f,.058f,.036f),oscuro,6,3);
        }
        CrearMalla(cola,rabo);
        alturaSenal=hCabeza+oreja+.43f;
    }

    void Tortuga()
    {
        apoyoTorso=new Vector3(0,.17f,0);
        Color piel=new Color(.43f,.47f,.31f),oscuro=new Color(.25f,.23f,.16f),placa=new Color(.49f,.36f,.21f);
        var cuerpo=new Formas();
        var centro=new Vector3(0,.337f,-.021f);
        var caparazon=new Vector3(.323f,.234f,.429f);
        cuerpo.Ovalo(new Vector3(0,.219f,0),new Vector3(.293f,.126f,.389f),piel,12,5);
        cuerpo.Ovalo(new Vector3(0,.292f,-.02f),new Vector3(.326f,.08f,.422f),placa*.86f,16,5);
        cuerpo.Ovalo(centro,caparazon,oscuro,16,8);
        for(int i=0;i<12;i++)
        {
            float a=i*Mathf.PI*2/12;
            var rumbo=new Vector3(Mathf.Cos(a),.20f,Mathf.Sin(a)).normalized;
            cuerpo.Parche(centro,caparazon*1.004f,rumbo,.216f,.171f,Color.Lerp(placa,oscuro,i%3*.092f),6);
        }
        for(int z=-2;z<=2;z++)
        for(int x=-1;x<=1;x++)
        {
            if(Mathf.Abs(x)>0&&Mathf.Abs(z)==2)continue;
            var rumbo=new Vector3(x*.63f,1-Mathf.Abs(x)*.16f,z*.40f).normalized;
            Color teja=Color.Lerp(placa,new Color(.65f,.51f,.32f),(x==0?.44f:.22f)+.16f*Mathf.Sin(z*5.1f+x));
            cuerpo.Parche(centro,caparazon*1.006f,rumbo,.238f,.187f,teja,6);
            cuerpo.Parche(centro,caparazon*1.023f,rumbo,.126f,.102f,Color.Lerp(teja,oscuro,.31f),6);
        }
        CrearMalla(torso,cuerpo);
        cabeza=Nodo("Cabeza",torso,new Vector3(0,.245f,.44f));
        var cara=new Formas();
        cara.Tubo(new Vector3(0,-.025f,-.145f),new Vector3(0,.086f,.125f),.091f,.061f,piel,10);
        var centroCabeza=new Vector3(0,.11f,.155f);
        var cr=new Vector3(.092f,.075f,.119f);
        cara.Ovalo(centroCabeza,cr,piel*1.12f,11,5);
        cara.Ovalo(new Vector3(0,.078f,.225f),new Vector3(.073f,.031f,.065f),Color.Lerp(piel,placa,.52f),9,4);
        for(int lado=-1;lado<=1;lado+=2)
        {
            DibujarOjo(cabeza,cara,centroCabeza,cr,new Vector3(lado*.83f,.30f,.50f),.026f,
                piel*.86f,new Color(.46f,.29f,.105f));
            cara.Ovalo(new Vector3(lado*.026f,.116f,.255f),new Vector3(.008f,.004f,.007f),oscuro,7,3);
            cara.Tubo(new Vector3(lado*.034f,.078f,.285f),new Vector3(lado*.072f,.081f,.239f),.004f,.002f,oscuro,5);
            for(int i=0;i<4;i++)
                cara.Gema(new Vector3(lado*(.067f+.006f*(i%2)),.091f+i*.011f,.118f+i*.022f),
                    new Vector3(.011f,.008f,.014f),Color.Lerp(piel,placa,.31f),5);
        }
        CrearMalla(cabeza,cara);
        PatasReptil(piel,.16f,.25f,.24f,.09f);
        alturaSenal=.95f;
    }

    void Iguana(float v)
    {
        apoyoTorso=new Vector3(0,.092f,0);
        Color piel=Color.Lerp(new Color(.39f,.42f,.21f),new Color(.25f,.31f,.24f),v);
        Color manchas=Color.Lerp(new Color(.74f,.58f,.27f),new Color(.53f,.31f,.23f),v);
        var cuerpo=new Formas();
        cuerpo.Ovalo(new Vector3(0,.164f,0),new Vector3(.181f,.120f,.343f),piel,11,6);
        cuerpo.Ovalo(new Vector3(0,.121f,.151f),new Vector3(.141f,.088f,.185f),Color.Lerp(manchas,piel,.52f),10,5);
        for(int i=0;i<12;i++)
        {
            float z=-.34f+i*.056f;
            float h=.07f+.021f*Mathf.Sin(i*2f);
            cuerpo.Tubo(new Vector3(0,.24f+.041f*Mathf.Sin(i*.21f),z),
                new Vector3(0,.25f+h,z-.047f),.024f,.001f,manchas*.89f,4);
        }
        for(int lado=-1;lado<=1;lado+=2)
        for(int i=0;i<12;i++)
        {
            float z=-.85f+i*.158f, y=.18f+Mathf.Sin(i*1.95f)*.26f;
            var rumbo=new Vector3(lado,y,z).normalized;
            cuerpo.Parche(new Vector3(0,.164f,0),new Vector3(.181f,.120f,.343f),rumbo,
                .133f,.077f,Color.Lerp(piel,manchas,.35f+(i%4)*.14f),5);
        }
        CrearMalla(torso,cuerpo);
        cabeza=Nodo("Cabeza",torso,new Vector3(0,.204f,.318f));
        var cara=new Formas();
        var centroCabeza=new Vector3(0,.029f,.046f);
        var cr=new Vector3(.115f,.086f,.149f);
        cara.Ovalo(centroCabeza,cr,piel*1.17f,11,6);
        cara.Ovalo(new Vector3(0,-.016f,.110f),new Vector3(.103f,.037f,.113f),Color.Lerp(manchas,piel,.41f),10,5);
        cara.Ovalo(new Vector3(0,-.063f,.012f),new Vector3(.026f,.062f,.091f),Color.Lerp(manchas,piel,.33f),8,4);
        for(int lado=-1;lado<=1;lado+=2)
        {
            DibujarOjo(cabeza,cara,centroCabeza,cr,new Vector3(lado*.87f,.31f,.42f),.031f,
                Color.Lerp(piel,manchas,.28f),new Color(.73f,.42f,.15f),true);
            cara.Ovalo(new Vector3(lado*.047f,.031f,.181f),new Vector3(.011f,.008f,.006f),piel*.53f,7,3);
            cara.Gema(new Vector3(lado*.106f,-.012f,.037f),new Vector3(.013f,.022f,.023f),manchas*.97f,7);
            cara.Tubo(new Vector3(lado*.088f,-.012f,.161f),new Vector3(lado*.049f,-.016f,.214f),.0036f,.002f,piel*.52f,5);
        }
        CrearMalla(cabeza,cara);
        cola=Nodo("Cola",torso,new Vector3(0,.143f,-.29f));
        var rabo=new Formas();
        Vector3 desde=Vector3.zero;
        for(int i=1;i<=8;i++)
        {
            var hasta=new Vector3(Mathf.Sin(i*.34f)*.13f,-.010f*i,-i*.093f);
            rabo.Tubo(desde,hasta,Mathf.Lerp(.077f,.009f,(i-1)/8f),Mathf.Lerp(.077f,.009f,i/8f),
                i%2==0?piel:piel*.73f,7);
            desde=hasta;
        }
        CrearMalla(cola,rabo);
        PatasReptil(piel,.126f,.16f,.23f,.043f);
        alturaSenal=.70f;
    }

    void PatasReptil(Color piel,float alto,float ancho,float avance,float radio)
    {
        for(int i=0;i<4;i++)
        {
            float lado=i%2==0?-1:1;
            var pata=Nodo("Pata",torso,new Vector3(lado*ancho,alto,i<2?avance:-avance));
            var m=new Formas();
            var extremo=new Vector3(lado*radio*1.18f,-alto+.035f,.037f);
            m.Tubo(Vector3.zero,extremo,radio,radio*.65f,piel,7);
            m.Ovalo(extremo,new Vector3(radio*.88f,.034f,radio*1.08f),piel*.88f,7,3);
            for(int u=-1;u<=1;u++)
                m.Tubo(extremo+new Vector3(u*radio*.41f,0,radio*.52f),extremo+new Vector3(u*radio*.57f,-.015f,radio*.98f+.021f),
                    radio*.137f,.002f,new Color(.61f,.54f,.37f),4);
            patas.Add(pata);CrearMalla(pata,m);
        }
    }

    void Ave()
    {
        apoyoTorso=new Vector3(0,.105f,0);
        Color plumaje=new Color(.33f,.26f,.19f),barriga=new Color(.78f,.67f,.46f),pico=new Color(.48f,.37f,.25f);
        var cuerpo=new Formas();
        cuerpo.Ovalo(new Vector3(0,.20f,0),new Vector3(.113f,.111f,.175f),plumaje,8,5);
        cuerpo.Ovalo(new Vector3(0,.158f,.065f),new Vector3(.091f,.071f,.115f),barriga,8,4);
        for(int lado=-1;lado<=1;lado+=2)
        {
            cuerpo.Ovalo(new Vector3(lado*.088f,.207f,-.039f),new Vector3(.038f,.064f,.123f),plumaje*.86f,8,4);
            for(int i=0;i<5;i++)
            {
                float x=lado*(.093f+.008f*i);
                cuerpo.Ovalo(new Vector3(x,.233f-i*.013f,-.078f-i*.010f),new Vector3(.021f,.024f,.093f),
                    Color.Lerp(plumaje,barriga,.14f+(i%3)*.11f),7,4);
                cuerpo.Ovalo(new Vector3(x*1.05f,.222f-i*.013f,-.106f-i*.011f),
                    new Vector3(.012f,.014f,.048f),plumaje*.75f,6,3);
            }
        }
        CrearMalla(torso,cuerpo);
        cabeza=Nodo("Cabeza",torso,new Vector3(0,.285f,.103f));
        var cara=new Formas();
        var centro=Vector3.up*.010f;
        var cr=new Vector3(.087f,.084f,.094f);
        cara.Ovalo(centro,cr,plumaje*1.15f,11,6);
        cara.Tubo(new Vector3(0,-.011f,.069f),new Vector3(0,-.042f,.170f),.056f,.005f,pico,6);
        cara.Tubo(new Vector3(0,-.045f,.077f),new Vector3(0,-.050f,.155f),.033f,.004f,pico*.70f,6);
        for(int lado=-1;lado<=1;lado+=2)
        {
            cara.Parche(centro,cr,new Vector3(lado*.83f,-.35f,.43f).normalized,.34f,.26f,barriga,8);
            DibujarOjo(cabeza,cara,centro,cr,new Vector3(lado*.82f,.25f,.48f),.024f,
                plumaje*.98f,new Color(.49f,.30f,.15f));
        }
        CrearMalla(cabeza,cara);
        var colaAve=new Formas();
        cola=Nodo("Cola",torso,new Vector3(0,.205f,-.133f));
        for(int i=-2;i<=2;i++)colaAve.Ovalo(new Vector3(i*.017f,-.009f,-.081f),new Vector3(.023f,.023f,.093f),plumaje*.84f,6,3);
        CrearMalla(cola,colaAve);
        for(int lado=-1;lado<=1;lado+=2)
        {
            var pata=Nodo("Pata",torso,new Vector3(lado*.053f,.134f,0));
            var m=new Formas();
            m.Tubo(Vector3.zero,new Vector3(0,-.111f,.006f),.014f,.009f,pico,5);
            for(int d=-1;d<=1;d++)m.Tubo(new Vector3(0,-.11f,.009f),new Vector3(d*.031f,-.117f,.052f),.007f,.002f,pico,4);
            patas.Add(pata);CrearMalla(pata,m);
        }
        alturaSenal=.73f;
    }

    Transform Nodo(string nombre,Transform padre,Vector3 punto=default)
    {
        var t=new GameObject(nombre).transform;
        t.SetParent(padre,false);t.localPosition=punto;
        return t;
    }

    void CrearMalla(Transform nodo,Formas formas)
    {
        var m=new Mesh{name=nodo.name+" low poly"};
        m.SetVertices(formas.vertices);m.SetColors(formas.colores);
        m.SetTriangles(formas.caras,0);mallas.Add(m);
        nodo.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
        var renderer=nodo.gameObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;renderer.SetPropertyBlock(propiedades);
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void OnDestroy(){foreach(var m in mallas)if(m)Destroy(m);}

    sealed partial class Formas
    {
        internal readonly List<Vector3> vertices=new List<Vector3>();
        internal readonly List<Color> colores=new List<Color>();
        internal readonly List<int> caras=new List<int>();

        void Tri(Vector3 a,Vector3 b,Vector3 c,Color color)
        {
            int i=vertices.Count;
            Vector3 n=Vector3.Cross(b-a,c-a).normalized;
            Color tinta=color*(.69f+.38f*Mathf.Clamp01(Vector3.Dot(n,new Vector3(-.44f,.78f,-.43f))*.70f+.29f));
            tinta.a=0;vertices.Add(a);vertices.Add(b);vertices.Add(c);
            colores.Add(tinta);colores.Add(tinta);colores.Add(tinta);
            caras.Add(i);caras.Add(i+1);caras.Add(i+2);
        }

        internal void Ovalo(Vector3 p,Vector3 r,Color c,int n,int filas)
        {
            for(int j=0;j<filas;j++)
            for(int i=0;i<n;i++)
            {
                Vector3 a=p+Punto(r,i,j,n,filas),b=p+Punto(r,i+1,j,n,filas);
                Vector3 d=p+Punto(r,i,j+1,n,filas),e=p+Punto(r,i+1,j+1,n,filas);
                Color tono=c*(.96f+.065f*Mathf.Sin(i*5.2f+j*3.03f));
                if(j>0)Tri(a,d,b,tono);
                if(j+1<filas)Tri(b,d,e,tono);
            }
        }

        static Vector3 Punto(Vector3 r,int i,int j,int n,int filas)
        {
            float a=2*Mathf.PI*i/n+(j%2)*.22f, b=Mathf.PI*j/filas-Mathf.PI*.5f;
            return Vector3.Scale(r,new Vector3(Mathf.Cos(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Sin(a)*Mathf.Cos(b)));
        }

        internal void Gema(Vector3 p,Vector3 radios,Color c,int lados)=>Ovalo(p,radios,c,lados,2);

        internal void Tubo(Vector3 a,Vector3 b,float r0,float r1,Color c,int n)
        {
            Vector3 dir=(b-a).normalized;
            Vector3 u=Vector3.Cross(dir,Mathf.Abs(dir.y)<.88f?Vector3.up:Vector3.right).normalized;
            Vector3 v=Vector3.Cross(u,dir);
            for(int i=0;i<n;i++)
            {
                float t=2*Mathf.PI*i/n,q=2*Mathf.PI*(i+1)/n;
                Vector3 e=u*Mathf.Cos(t)+v*Mathf.Sin(t), f=u*Mathf.Cos(q)+v*Mathf.Sin(q);
                Tri(a+e*r0,b+e*r1,a+f*r0,c);
                Tri(a+f*r0,b+e*r1,b+f*r1,c*.92f);
                Tri(b+f*r1,b+e*r1,b,c*.82f);
                Tri(a+e*r0,a+f*r0,a,c*.79f);
            }
        }

    }
}

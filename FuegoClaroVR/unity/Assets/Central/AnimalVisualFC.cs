using System.Collections.Generic;
using UnityEngine;

internal enum AnimalFC { Perro, Ternero, Iguana, Llama, Oveja, Conejo, Tapir, Capibara, Pecari, Tortuga, Pinzon }

public sealed class AnimalVisualFC : MonoBehaviour
{
    static readonly string[] Nombres={"Perro","Ternero","Iguana","Llama joven","Oveja","Conejo",
        "Tapir joven","Capibara joven","Pecarí joven","Tortuga joven","Pinzón"};
    internal static string Nombre(AnimalFC especie)=>Nombres[(int)especie];

    readonly List<Mesh> mallas=new List<Mesh>();
    readonly List<Transform> patas=new List<Transform>();
    Transform torso,cabeza,cola,senal;
    Material material;
    MaterialPropertyBlock propiedades;
    float alturaSenal,fase,paso,marcha;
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
        fase=variacion*8.7f;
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
            :capibara?new Color(.55f,.38f,.23f):perro?new Color(.62f,.35f,.16f)
            :ternero?new Color(.78f,.57f,.36f):new Color(.38f,.32f,.29f);
        piel*=Mathf.Lerp(.85f,1.12f,variacion);
        Color claro=Color.Lerp(piel,new Color(.93f,.83f,.66f),.44f);
        Color oscuro=Color.Lerp(piel,new Color(.13f,.095f,.08f),.71f);
        float y=llama?.64f:conejo?.24f:oveja?.42f:tapir?.45f:ternero?.53f:.36f;
        float largo=llama?.43f:conejo?.245f:capibara?.39f:perro?.35f:.43f;
        float ancho=conejo?.15f:oveja?.30f:capibara?.24f:.23f;
        float grosor=conejo?.17f:oveja?.25f:.22f;
        apoyoTorso=new Vector3(0,y-grosor*.68f,0);
        var cuerpo=new Formas();
        cuerpo.Ovalo(new Vector3(0,y,0),new Vector3(ancho,grosor,largo),piel,9,5);
        cuerpo.Ovalo(new Vector3(0,y-.076f,.10f),new Vector3(ancho*.83f,grosor*.70f,largo*.77f),claro,8,4);
        if(oveja||llama)
        {
            int copos=oveja?18:9;
            for(int i=0;i<copos;i++)
            {
                float a=i*2.39996f;
                cuerpo.Ovalo(new Vector3(Mathf.Cos(a)*ancho*.76f,y+.10f+Mathf.Sin(a)*.10f,Mathf.Lerp(-largo*.76f,largo*.77f,i/(float)copos)),
                    new Vector3(ancho*.45f,grosor*.53f,largo*.30f),Color.Lerp(piel,claro,(i%4)*.18f),6,3);
            }
        }
        if(tapir||ternero)
        {
            for(int lado=-1;lado<=1;lado+=2)
            for(int i=0;i<5;i++)
            {
                float z=Mathf.Lerp(-largo*.58f,largo*.54f,i/4f);
                cuerpo.Ovalo(new Vector3(ancho*lado*(i==0?.75f:.91f),y+(.025f+(i%2)*.084f),z),
                    new Vector3(.038f,.018f+(i%2)*.022f,.047f),tapir?claro*.88f:oscuro,6,3);
            }
        }
        if(pecari)
            cuerpo.Ovalo(new Vector3(0,y+.07f,.21f),new Vector3(ancho*1.06f,.167f,.105f),claro,8,4);

        float hCabeza=y+(llama?.57f:conejo?.13f:ternero?.20f:.16f);
        if(llama)
        {
            cuerpo.Tubo(new Vector3(0,y-.09f,largo*.55f),new Vector3(0,hCabeza-.02f,largo*.99f),.13f,.083f,claro,8);
            cuerpo.Tubo(new Vector3(0,y+.06f,largo*.54f),new Vector3(0,hCabeza+.03f,largo*.83f),.10f,.069f,piel,7);
        }
        else cuerpo.Ovalo(new Vector3(0,y+.045f,largo*.78f),new Vector3(ancho*.78f,grosor*.85f,largo*.31f),piel,8,4);
        CrearMalla(torso,cuerpo);

        cabeza=Nodo("Cabeza",torso,new Vector3(0,hCabeza,largo*(llama?.93f:.83f)));
        var cara=new Formas();
        float cr=conejo?.112f:llama?.124f:capibara?.158f:.148f;
        cara.Ovalo(Vector3.zero,new Vector3(cr,cr*.89f,cr*1.20f),piel,9,5);
        var boca=new Vector3(0,-cr*.39f,cr*(tapir?1.23f:capibara?1.14f:1.03f));
        cara.Ovalo(boca,new Vector3(cr*(capibara?.88f:.67f),cr*.54f,cr*(tapir?.80f:.64f)),claro,8,4);
        if(tapir)
            cara.Tubo(boca+new Vector3(0,-.012f,cr*.38f),boca+new Vector3(0,-cr*.78f,cr*.99f),cr*.39f,cr*.22f,oscuro,7);
        else cara.Ovalo(boca+Vector3.forward*(cr*.49f),new Vector3(cr*.40f,cr*.23f,cr*.17f),oscuro,7,3);
        float oreja=conejo?.21f:llama?.19f:perro?.117f:pecari?.107f:.082f;
        for(int lado=-1;lado<=1;lado+=2)
        {
            Vector3 baseOreja=new Vector3(lado*cr*.57f,cr*.62f,-cr*.23f);
            Vector3 punta=baseOreja+new Vector3(lado*oreja*(oveja?1.05f:.29f),oreja*(oveja?.45f:1),perro?-.029f:.020f);
            cara.Tubo(baseOreja,punta,oreja*.34f,oreja*(tapir?.18f:.078f),piel,5);
            cara.Tubo(baseOreja+new Vector3(0,.017f,.018f),Vector3.Lerp(baseOreja,punta,.78f)+Vector3.forward*.007f,
                oreja*.15f,.005f,new Color(.73f,.46f,.38f),5);
            cara.Ojo(new Vector3(lado*cr*.81f,cr*.24f,cr*.59f),cr*.196f,lado);
            if(ternero)
                cara.Tubo(new Vector3(lado*.117f,.099f,-.042f),new Vector3(lado*.177f,.145f,-.028f),.028f,.007f,claro,6);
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
            m.Ovalo(pezuña+Vector3.forward*.018f,new Vector3(r*.90f,.044f,r*(conejo?1.80f:1.18f)),oscuro,7,3);
            patas.Add(cadera);CrearMalla(cadera,m);
        }
        cola=Nodo("Cola",torso,new Vector3(0,y+.07f,-largo*.87f));
        var rabo=new Formas();
        if(conejo||oveja)rabo.Ovalo(new Vector3(0,.04f,-.045f),new Vector3(.072f,.076f,.084f),claro,7,4);
        else
        {
            Vector3 curva=new Vector3(.023f,perro?.10f:-.071f,-(perro?.163f:.087f));
            var punta=curva+new Vector3(.017f,perro?.118f:-.086f,-(perro?.128f:.089f));
            rabo.Tubo(Vector3.zero,curva,.043f,.029f,piel,7);
            rabo.Tubo(curva,punta,.029f,.009f,claro,6);
            if(ternero)rabo.Ovalo(punta,new Vector3(.035f,.058f,.036f),oscuro,6,3);
        }
        CrearMalla(cola,rabo);
        alturaSenal=hCabeza+oreja+.43f;
    }

    void Tortuga()
    {
        apoyoTorso=new Vector3(0,.17f,0);
        Color piel=new Color(.42f,.46f,.32f),oscuro=new Color(.25f,.22f,.14f),placa=new Color(.54f,.40f,.22f);
        var cuerpo=new Formas();
        cuerpo.Ovalo(new Vector3(0,.234f,0),new Vector3(.296f,.14f,.393f),piel,9,4);
        cuerpo.Ovalo(new Vector3(0,.342f,0),new Vector3(.319f,.237f,.426f),oscuro,11,5);
        for(int i=0;i<10;i++)
        {
            float a=i*Mathf.PI*2/10;
            var borde=new Vector3(Mathf.Cos(a)*.281f,.321f,Mathf.Sin(a)*.385f);
            cuerpo.Gema(borde,new Vector3(.055f,.051f,.054f),placa*.86f,6);
        }
        for(int z=-1;z<=1;z++)
        for(int x=-1;x<=1;x++)
        {
            float l=1-.26f*(Mathf.Abs(x)+Mathf.Abs(z));
            var p=new Vector3(x*.142f,.337f+.235f*l,z*.164f);
            cuerpo.Gema(p,new Vector3(.094f,.023f,.11f),Color.Lerp(placa,new Color(.71f,.55f,.34f),l*.66f),6);
            cuerpo.Gema(p+Vector3.up*.026f,new Vector3(.055f,.011f,.061f),placa*1.23f,6);
        }
        CrearMalla(torso,cuerpo);
        cabeza=Nodo("Cabeza",torso,new Vector3(0,.245f,.44f));
        var cara=new Formas();
        cara.Tubo(new Vector3(0,-.026f,-.148f),new Vector3(0,.104f,.13f),.104f,.059f,piel,8);
        cara.Ovalo(new Vector3(0,.11f,.154f),new Vector3(.091f,.073f,.124f),piel*1.12f,8,4);
        cara.Ovalo(new Vector3(0,.083f,.228f),new Vector3(.072f,.027f,.064f),piel*.78f,7,3);
        for(int s=-1;s<=1;s+=2)cara.Ojo(new Vector3(s*.076f,.142f,.188f),.024f,s);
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
        cuerpo.Ovalo(new Vector3(0,.164f,0),new Vector3(.183f,.122f,.343f),piel,9,5);
        cuerpo.Ovalo(new Vector3(0,.128f,.195f),new Vector3(.141f,.086f,.166f),manchas*.76f,8,4);
        for(int i=0;i<12;i++)
        {
            float z=-.34f+i*.056f;
            float h=.07f+.021f*Mathf.Sin(i*2f);
            cuerpo.Tubo(new Vector3(0,.24f+.041f*Mathf.Sin(i*.21f),z),
                new Vector3(0,.25f+h,z-.047f),.024f,.001f,manchas*.89f,4);
        }
        for(int lado=-1;lado<=1;lado+=2)
        for(int i=0;i<6;i++)cuerpo.Gema(new Vector3(lado*.164f,.185f,-.21f+i*.077f),new Vector3(.018f,.023f,.039f),manchas,5);
        CrearMalla(torso,cuerpo);
        cabeza=Nodo("Cabeza",torso,new Vector3(0,.204f,.318f));
        var cara=new Formas();
        cara.Ovalo(new Vector3(0,.036f,.042f),new Vector3(.12f,.094f,.157f),piel*1.17f,8,5);
        cara.Ovalo(new Vector3(0,-.020f,.108f),new Vector3(.107f,.043f,.113f),manchas*.89f,8,4);
        for(int lado=-1;lado<=1;lado+=2)cara.Ojo(new Vector3(lado*.107f,.069f,.082f),.031f,lado);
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
        Color plumaje=new Color(.27f,.23f,.21f),barriga=new Color(.72f,.61f,.45f),pico=new Color(.47f,.38f,.28f);
        var cuerpo=new Formas();
        cuerpo.Ovalo(new Vector3(0,.20f,0),new Vector3(.113f,.111f,.175f),plumaje,8,5);
        cuerpo.Ovalo(new Vector3(0,.158f,.065f),new Vector3(.091f,.071f,.115f),barriga,8,4);
        for(int lado=-1;lado<=1;lado+=2)
        for(int i=0;i<4;i++)
            cuerpo.Ovalo(new Vector3(lado*(.082f+i*.011f),.222f-i*.008f,-.054f-i*.033f),new Vector3(.035f,.031f,.105f),plumaje*(.77f+.095f*i),6,3);
        CrearMalla(torso,cuerpo);
        cabeza=Nodo("Cabeza",torso,new Vector3(0,.285f,.103f));
        var cara=new Formas();
        cara.Ovalo(Vector3.up*.012f,new Vector3(.088f,.091f,.093f),plumaje*1.18f,9,5);
        cara.Tubo(new Vector3(0,-.016f,.067f),new Vector3(0,-.035f,.177f),.061f,.003f,pico,6);
        for(int lado=-1;lado<=1;lado+=2)cara.Ojo(new Vector3(lado*.072f,.035f,.043f),.022f,lado);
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

    sealed class Formas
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

        internal void Ojo(Vector3 centro,float r,int lado)
        {
            Ovalo(centro,new Vector3(r*.64f,r,r),new Color(.11f,.075f,.046f),8,4);
            Ovalo(centro+new Vector3(lado*r*.46f,0,r*.19f),new Vector3(r*.36f,r*.74f,r*.71f),new Color(.028f,.023f,.019f),7,3);
            Gema(centro+new Vector3(lado*r*.78f,r*.31f,r*.42f),Vector3.one*(r*.23f),new Color(1,.95f,.82f),5);
        }
    }
}

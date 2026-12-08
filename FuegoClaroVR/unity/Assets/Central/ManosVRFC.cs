using UnityEngine;
using UnityEngine.XR;
using XRU=UnityEngine.XR.CommonUsages;

public partial class GuardiaFC
{
    sealed class ManoGuante
    {
        public Transform raiz;
        public Transform[] dedos=new Transform[5], puntas=new Transform[5];
        public GameObject linterna;
        public float agarre,gatillo;
    }

    ManoGuante manoIzquierda,manoDerecha;
    Mesh mallaGuante;
    bool botonLuz,botonHora,botonClima;

    void PrepararManosVR()
    {
        if(manoIzquierda!=null&&manoDerecha!=null)return;
        if(!mallaGuante)mallaGuante=CrearMallaGuante();
        manoIzquierda=CrearGuante(true);
        manoDerecha=CrearGuante(false);
    }

    ManoGuante CrearGuante(bool izquierda,Transform padre=null,bool accesorio=true)
    {
        var guante=new ManoGuante{raiz=Nodo(izquierda?"Guante izquierdo":"Guante derecho",padre?padre:sala.puesto)};
        var caucho=sala.Tinta("252B32");
        var funda=sala.Tinta(izquierda?"336B7C":"BD7541");
        var vivo=sala.Tinta("F1B967");
        var circunferencia=Nodo("Muñeca",guante.raiz);
        PiezaGuante(circunferencia,"Puño",new Vector3(0,-.005f,-.065f),new Vector3(.091f,.055f,.101f),caucho);
        PiezaGuante(circunferencia,"Banda reflectante",new Vector3(0,.001f,-.093f),new Vector3(.090f,.050f,.023f),vivo);
        PiezaGuante(guante.raiz,"Palma",new Vector3(0,-.009f,.021f),new Vector3(.088f,.052f,.097f),caucho);
        PiezaGuante(guante.raiz,"Protección de nudillos",new Vector3(0,.018f,.035f),new Vector3(.089f,.023f,.064f),funda);
        float reflejo=izquierda?1:-1;
        for(int i=0;i<5;i++)
        {
            bool pulgar=i==4;
            float largo=pulgar?.043f:i==1?.055f:i==3?.041f:.049f;
            var inicio=new Vector3(reflejo*(pulgar?-.053f:-.0315f+i*.021f),pulgar?-.017f:.002f,pulgar?.019f:.061f);
            Transform dedo=Nodo("Articulación "+i,guante.raiz);dedo.localPosition=inicio;
            Vector3 medida=new Vector3(pulgar?.027f:.021f,pulgar?.028f:.026f,largo);
            PiezaGuante(dedo,"Falange",Vector3.forward*(largo*.42f),medida,i%2==0?funda:caucho);
            Transform punta=Nodo("Punta móvil",dedo);punta.localPosition=Vector3.forward*(largo*.76f);
            PiezaGuante(punta,"Punta del guante",Vector3.forward*(largo*.25f),medida*.71f,caucho);
            guante.dedos[i]=dedo;guante.puntas[i]=punta;
        }
        if(!izquierda&&accesorio)
        {
            var luz=Nodo("Linterna de mano",guante.raiz);
            luz.localPosition=new Vector3(-.03f,-.050f,.095f);
            PiezaGuante(luz,"Cuerpo",Vector3.zero,new Vector3(.051f,.055f,.16f),caucho);
            PiezaGuante(luz,"Aro amarillo",new Vector3(0,0,.065f),new Vector3(.070f,.071f,.036f),vivo);
            PiezaGuante(luz,"Lente",new Vector3(0,0,.084f),new Vector3(.056f,.056f,.009f),sala.Tinta("F0F5E5"));
            guante.linterna=luz.gameObject;guante.linterna.SetActive(false);
        }
        guante.raiz.gameObject.SetActive(false);
        return guante;
    }

    void PiezaGuante(Transform padre,string nombre,Vector3 pos,Vector3 escala,Material material)
    {
        var pieza=Nodo(nombre,padre);
        pieza.localPosition=pos;pieza.localScale=escala;
        pieza.gameObject.AddComponent<MeshFilter>().sharedMesh=mallaGuante;
        pieza.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
    }

    static Mesh CrearMallaGuante()
    {
        const int lados=8;
        var vertices=new Vector3[lados*4+2];
        var indices=new int[lados*24];
        for(int k=0;k<4;k++)
        for(int i=0;i<lados;i++)
        {
            float a=(i+.5f)*Mathf.PI*2/lados;
            float r=(k==0||k==3)?.377f:.53f;
            vertices[k*lados+i]=new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,k==0?-.5f:k==1?-.35f:k==2?.35f:.5f);
        }
        vertices[lados*4]=new Vector3(0,0,-.5f);vertices[lados*4+1]=new Vector3(0,0,.5f);
        int j=0;
        for(int i=0;i<lados;i++)
        {
            int siguiente=(i+1)%lados;
            for(int k=0;k<3;k++)
            {
                int a=k*lados+i,b=k*lados+siguiente;
                indices[j++]=a;indices[j++]=b;indices[j++]=a+lados;
                indices[j++]=b;indices[j++]=b+lados;indices[j++]=a+lados;
            }
            indices[j++]=lados*4;indices[j++]=siguiente;indices[j++]=i;
            indices[j++]=lados*4+1;indices[j++]=lados*3+i;indices[j++]=lados*3+siguiente;
        }
        var mesh=new Mesh{name="Pieza facetada del guante",vertices=vertices,triangles=indices};
        mesh.RecalculateNormals();
        return mesh;
    }

    void ActualizarManosVR(InputDevice izquierda,InputDevice derecha,Vector3 origen)
    {
        PrepararManosVR();
        ActualizarGuante(manoIzquierda,izquierda,origen,true);
        ActualizarGuante(manoDerecha,derecha,origen,false);
        bool luz=derecha.TryGetFeatureValue(XRU.primaryButton,out bool a)&&a;
        bool hora=derecha.TryGetFeatureValue(XRU.secondaryButton,out bool b)&&b;
        bool clima=izquierda.TryGetFeatureValue(XRU.secondaryButton,out bool y)&&y;
        if(habitat&&informeEjercicio==null)
        {
            if(luz&&!botonLuz)linternaActiva=!linternaActiva;
            if(hora&&!botonHora)SiguienteHora();
            if(clima&&!botonClima)SiguienteClima();
        }
        botonLuz=luz;botonHora=hora;botonClima=clima;
    }

    static void ActualizarGuante(ManoGuante mano,InputDevice dispositivo,Vector3 origen,bool izquierda)
    {
        Vector3 pos=default;
        Quaternion rot=Quaternion.identity;
        bool seguido=dispositivo.isValid&&dispositivo.TryGetFeatureValue(XRU.devicePosition,out pos)
            &&dispositivo.TryGetFeatureValue(XRU.deviceRotation,out rot);
        mano.raiz.gameObject.SetActive(seguido);
        if(!seguido)return;
        dispositivo.TryGetFeatureValue(XRU.grip,out float agarre);
        dispositivo.TryGetFeatureValue(XRU.trigger,out float gatillo);
        float mezcla=1-Mathf.Exp(-Time.deltaTime*15);
        mano.agarre=Mathf.Lerp(mano.agarre,agarre,mezcla);
        mano.gatillo=Mathf.Lerp(mano.gatillo,gatillo,mezcla);
        mano.raiz.SetLocalPositionAndRotation(pos+origen,rot);
        PoseGuante(mano,izquierda,mano.agarre,mano.gatillo);
    }

    static void PoseGuante(ManoGuante mano,bool izquierda,float agarre,float gatillo)
    {
        for(int i=0;i<5;i++)
        {
            bool pulgar=i==4;
            float presion=i==0?Mathf.Max(agarre*.68f,gatillo):agarre;
            float giro=pulgar?(izquierda?-49:49):(i-1.4f)*3*(izquierda?1:-1);
            mano.dedos[i].localRotation=Quaternion.Euler(pulgar?12+40*presion:12+62*presion,giro,pulgar?17:0);
            mano.puntas[i].localRotation=Quaternion.Euler(11+51*presion,0,0);
        }
    }

    void OcultarManosVR()
    {
        if(manoIzquierda!=null&&manoIzquierda.raiz.gameObject.activeSelf)manoIzquierda.raiz.gameObject.SetActive(false);
        if(manoDerecha!=null&&manoDerecha.raiz.gameObject.activeSelf)manoDerecha.raiz.gameObject.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.Rendering;

public partial class GuardiaFC
{
    enum Herramienta { Agua, Pala }
    Herramienta herramientaActiva;
    GameObject equipoIncendio;
    Transform boquilla,modeloAgua,modeloPala;
    LineRenderer chorro,guiaZanja;
    Material materialTrazo;
    readonly Vector3[] trayectoria=new Vector3[28];
    int muestrasAgua;
    LineRenderer hoseLinea;
    ParticleSystem gotasManguera, salpicaduraManguera, tierraPala;
    bool choqueAgua;
    int paladasVistas;
    float giroPalaVisual;
    float relojAgua,progresoZanja;
    int zanjaApuntada;
    bool objetivoValido;
    string estadoHerramienta="";
    const float TiempoCavar=2.16f, DosisAgua=.27f, IntervaloAgua=.125f, Caudal=2.4f;
    static readonly Color AguaClara=new Color(.21f,.76f,1f,.91f);
    static readonly Color GuiaValida=new Color(.28f,1f,.89f,.91f);

    void IniciarHerramientas()
    {
        herramientaActiva=Herramienta.Agua;
        relojAgua=progresoZanja=0;zanjaApuntada=0;
        objetivoValido=false;estadoHerramienta="";
        giroPalaVisual=0;paladasVistas=0;
        OcultarHerramientas();
    }

    void CambiarHerramienta(Herramienta tipo)
    {
        if(herramientaActiva==tipo)return;
        herramientaActiva=tipo;
        progresoZanja=relojAgua=0;zanjaApuntada=0;
    }

    void ControlHerramientasPC(bool elegirAgua,bool elegirPala,bool usar,float delta)
    {
        if(elegirAgua)CambiarHerramienta(Herramienta.Agua);
        if(elegirPala)CambiarHerramienta(Herramienta.Pala);
        var camara=sala.vista.transform;
        if(!DisponibilidadEquipo())return;
        PrepararEquipo(camara,false);
        var centro=camara.position+camara.forward*13;
        ActualizarHerramienta(herramientaActiva==Herramienta.Agua?new Ray(boquilla.position,centro-boquilla.position):new Ray(camara.position,camara.forward),usar,delta);
    }

    void ControlHerramientasVR(bool usar,bool derechaAgarre,float delta)
    {
        if(derechaAgarre&&!previoAgarreHerramienta)
            CambiarHerramienta(herramientaActiva==Herramienta.Agua?Herramienta.Pala:Herramienta.Agua);
        previoAgarreHerramienta=derechaAgarre;
        if(!DisponibilidadEquipo())return;
        if(manoDerecha==null||!manoDerecha.raiz.gameObject.activeInHierarchy){OcultarHerramientas();return;}
        var mano=manoDerecha.raiz;
        PrepararEquipo(mano,true);
        var desde=herramientaActiva==Herramienta.Agua?boquilla.position:mano.position;
        ActualizarHerramienta(new Ray(desde,mano.forward),usar,delta);
    }

    bool DisponibilidadEquipo()
    {
        objetivoValido=false;
        if(herramientaActiva==Herramienta.Pala?tienePala:MangueraAlcanza())return true;
        OcultarHerramientas();
        estadoHerramienta=herramientaActiva==Herramienta.Pala?"Recoge la pala dentro de la base":
            tieneManguera?"Manguera al límite · Acércate a la toma":"Conecta la manguera en la toma exterior";
        return false;
    }

    void PrepararEquipo(Transform mano,bool vr)
    {
        if(!equipoIncendio)CrearEquipo();
        if(equipoIncendio.transform.parent!=mano)equipoIncendio.transform.SetParent(mano,false);
        equipoIncendio.transform.localPosition=vr?new Vector3(.038f,-.031f,.086f):new Vector3(.28f,-.25f,.46f);
        equipoIncendio.transform.localRotation=Quaternion.identity;
        equipoIncendio.SetActive(true);
        modeloAgua.gameObject.SetActive(herramientaActiva==Herramienta.Agua);
        modeloPala.gameObject.SetActive(herramientaActiva==Herramienta.Pala);
    }

    void CrearEquipo()
    {
        equipoIncendio=new GameObject("Equipo de respuesta");
        modeloAgua=Nodo("Manguera",equipoIncendio.transform);
        modeloPala=Nodo("Pala",equipoIncendio.transform);
        var goma=sala.Tinta("2A3940");var bronce=sala.Tinta("E8A748");
        var acero=sala.Tinta("7D9AAB");var rojo=sala.Tinta("C4513C");
        PiezaEquipo(modeloAgua,PrimitiveType.Cylinder,new Vector3(0,0,.075f),new Vector3(.087f,.157f,.087f),Quaternion.Euler(90,0,0),goma);
        PiezaEquipo(modeloAgua,PrimitiveType.Cylinder,new Vector3(0,0,.21f),new Vector3(.104f,.036f,.104f),Quaternion.Euler(90,0,0),bronce);
        PiezaEquipo(modeloAgua,PrimitiveType.Cylinder,new Vector3(0,0,.25f),new Vector3(.069f,.035f,.069f),Quaternion.Euler(90,0,0),acero);
        PiezaEquipo(modeloAgua,PrimitiveType.Cube,new Vector3(0,-.057f,.027f),new Vector3(.051f,.123f,.047f),Quaternion.Euler(20,0,0),rojo);
        boquilla=Nodo("Salida de agua",modeloAgua);boquilla.localPosition=Vector3.forward*.296f;
        EquipoOperativoFC.Modelo("Pala",modeloPala,new Vector3(.015f,-.26f,.72f),Quaternion.Euler(-68,0,3),1.06f);
        materialTrazo=new Material(Resources.Load<Shader>("TrazoHerramienta"));
        chorro=CrearTrazo("Núcleo del chorro de agua",AguaClara,.047f,.139f);
        hoseLinea=CrearTrazo("Manguera hasta la tubería",new Color(.62f,.35f,.15f,1),.069f,.081f);
        hoseLinea.positionCount=28;
        gotasManguera=PaisajeFC.CrearParticulasOperativas("Gotas arrastradas por el agua",transform,materialTrazo,new Color(.72f,.91f,1,.66f),440);
        salpicaduraManguera=PaisajeFC.CrearParticulasOperativas("Salpicaduras al impacto",transform,materialTrazo,new Color(.83f,.95f,1,.79f),330);
        tierraPala=PaisajeFC.CrearParticulasOperativas("Tierra levantada por la pala",transform,materialTrazo,new Color(.65f,.43f,.24f,.86f),150);
        guiaZanja=CrearTrazo("Vista previa de zanja",GuiaValida,.14f,.14f);
        OcultarHerramientas();
    }

    void PiezaEquipo(Transform padre,PrimitiveType tipo,Vector3 punto,Vector3 medida,Quaternion rotacion,Material material)
    {
        var pieza=GameObject.CreatePrimitive(tipo);
        var collider=pieza.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
        pieza.transform.SetParent(padre,false);
        pieza.transform.localPosition=punto;pieza.transform.localRotation=rotacion;pieza.transform.localScale=medida;
        var renderer=pieza.GetComponent<Renderer>();
        renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;
    }

    LineRenderer CrearTrazo(string nombre,Color color,float inicio,float fin)
    {
        var linea=Nodo(nombre,transform).gameObject.AddComponent<LineRenderer>();
        linea.sharedMaterial=materialTrazo;
        linea.shadowCastingMode=ShadowCastingMode.Off;
        linea.receiveShadows=false;linea.startWidth=inicio;linea.endWidth=fin;
        linea.startColor=linea.endColor=color;linea.useWorldSpace=true;linea.numCapVertices=3;
        linea.enabled=false;
        return linea;
    }

    void ActualizarHerramienta(Ray rayo,bool aplicar,float delta)
    {
        if(!habitat.PuedeIntervenir){OcultarHerramientas();return;}
        if(herramientaActiva==Herramienta.Agua)UsarManguera(rayo,aplicar,delta);
        else UsarPala(rayo,aplicar,delta);
    }

    void UsarManguera(Ray rayo,bool aplicar,float delta)
    {
        guiaZanja.enabled=false;
        int impacto=TrazarChorro(rayo,out bool fuego);
        DibujarManguera();
        objetivoValido=fuego;
        estadoHerramienta=fuego?"Llamas al alcance":"Acércate y apunta a las llamas";
        chorro.enabled=aplicar;
        if(!aplicar){relojAgua=0;return;}
        chorro.positionCount=muestrasAgua;
        chorro.SetPosition(0,boquilla.position);
        for(int i=1;i<muestrasAgua;i++)chorro.SetPosition(i,trayectoria[i]);
        DibujarGotas(rayo,delta);
        relojAgua+=delta;
        while(relojAgua>=IntervaloAgua)
        {
            relojAgua-=IntervaloAgua;
            Vector3 local=sala.puesto.position-habitat.transform.position;
            bool alcanza=habitat.AplicarAgua(impacto,DosisAgua,new Vector2(local.x,local.z));
            registroEjercicio.RegistrarAgua(Caudal*IntervaloAgua,alcanza);
        }
    }

    int TrazarChorro(Ray rayo,out bool fuego)
    {
        fuego=false;choqueAgua=false;trayectoria[0]=rayo.origin;muestrasAgua=trayectoria.Length;
        Vector3 inicio=habitat.transform.position;
        for(int i=1;i<trayectoria.Length;i++)
        {
            float t=i*.033f;
            Vector3 p=rayo.origin+rayo.direction*(21f*t)+Vector3.down*(4.9f*t*t);
            trayectoria[i]=p;
            Vector3 local=p-inicio;
            float piso=habitat.Piso(local.x,local.z);
            if(local.y<piso)
            {
                trayectoria[i].y=inicio.y+piso+.08f;muestrasAgua=i+1;
                choqueAgua=true;
                fuego=habitat.SectorDeAgua(new Vector3(local.x,piso+.08f,local.z),true)>=0;
                return habitat.SectorDeAgua(local,false);
            }
            if(habitat.EnEdificio(local.x,local.z)&&local.y-piso<5.5f)
            {
                muestrasAgua=i+1;
                choqueAgua=true;
                return -1;
            }
            int sector=habitat.SectorDeAgua(local,true);
            if(sector<0)continue;
            fuego=true;choqueAgua=true;muestrasAgua=i+1;
            return sector;
        }
        return -1;
    }

    void UsarPala(Ray rayo,bool aplicar,float delta)
    {
        chorro.enabled=false;
        hoseLinea.enabled=false;
        giroPalaVisual=Mathf.MoveTowards(giroPalaVisual,0,delta*105);
        modeloPala.localRotation=Quaternion.Euler(giroPalaVisual,0,0);
        var suelo=habitat.GetComponent<MeshCollider>();
        if(!suelo||!suelo.Raycast(rayo,out RaycastHit punto,8f))
        {
            objetivoValido=false;estadoHerramienta="Apunta a suelo cercano";
            guiaZanja.enabled=false;progresoZanja=0;zanjaApuntada=0;
            return;
        }
        Vector3 local=punto.point-habitat.transform.position;
        var tramo=TramoZanjaFC.Desde(new Vector2(local.x,local.z));
        objetivoValido=habitat.PuedeCavar(tramo);
        estadoHerramienta=objetivoValido?"Mantén pulsado para cavar":"Tramo ocupado, húmedo o en llamas";
        VistaPrevia(tramo,objetivoValido);
        if(!aplicar||!objetivoValido){progresoZanja=0;zanjaApuntada=0;return;}
        if(zanjaApuntada!=tramo.Clave){zanjaApuntada=tramo.Clave;progresoZanja=0;paladasVistas=0;}
        progresoZanja+=delta;
        float avance=Mathf.Clamp01(progresoZanja/TiempoCavar);
        AnimarPalada(avance,punto.point,rayo.direction);
        guiaZanja.startColor=guiaZanja.endColor=Color.Lerp(GuiaValida,new Color(1,.77f,.32f,.97f),avance);
        if(progresoZanja<TiempoCavar)return;
        if(habitat.CavarTramo(tramo))
        {
            estadoHerramienta="Zanja lista · apunta al siguiente tramo";
            guiaZanja.enabled=false;
        }
        progresoZanja=0;zanjaApuntada=0;
    }

    void VistaPrevia(TramoZanjaFC tramo,bool disponible)
    {
        Vector2 a=tramo.Inicio,b=tramo.Fin;
        guiaZanja.enabled=true;guiaZanja.positionCount=13;
        guiaZanja.startColor=guiaZanja.endColor=disponible?GuiaValida:new Color(1f,.38f,.32f,.82f);
        Vector3 origen=habitat.transform.position;
        for(int i=0;i<13;i++)
        {
            Vector2 p=Vector2.Lerp(a,b,i/12f);
            guiaZanja.SetPosition(i,origen+new Vector3(p.x,habitat.Piso(p.x,p.y)+.15f,p.y));
        }
    }

    void OcultarHerramientas()
    {
        if(equipoIncendio)equipoIncendio.SetActive(false);
        if(chorro)chorro.enabled=false;
        if(guiaZanja)guiaZanja.enabled=false;
        if(hoseLinea)hoseLinea.enabled=false;
    }
}

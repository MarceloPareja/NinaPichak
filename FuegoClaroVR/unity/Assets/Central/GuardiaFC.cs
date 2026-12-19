using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using UnityEngine.XR;
using XRFeatures=UnityEngine.XR.CommonUsages;

[RequireComponent(typeof(SalaFC))]
public partial class GuardiaFC:MonoBehaviour {
    public string api="https://fuegoclaro-backend.onrender.com/api/v1";
    public AudioClip sonidoFuego;
    static readonly string[] ids={"all","costa","sierra","amazonia","galapagos"};
    static readonly string[] nombres={"Ecuador","Costa","Sierra","Oriente","Insular"};
    const int LoteFocos=5000;
    SalaFC sala; Transform pivot,contenido,mandos;
    RelieveFC[] dem; HorizonteFC[] capas; Dictionary<int,CeldaFC> celdas;
    Material mapaMat,biomaMat;
    DatosFC archivo;
    DeteccionFC[] enLinea;
    readonly Dictionary<GameObject,DeteccionFC> marcas=new Dictionary<GameObject,DeteccionFC>();
    readonly Dictionary<GameObject,RelieveFC> superficies=new Dictionary<GameObject,RelieveFC>();
    readonly Dictionary<GameObject,List<DeteccionFC>> grupos=new Dictionary<GameObject,List<DeteccionFC>>(); int region,horizonte=3; string sensor="TODOS",detalle="",estado="";
    float zoom=1,azimut,inclinacion=53,escala=1; Vector3 centro,pan; bool riesgo,consulta,libre;
    GameObject marcaActiva; DeteccionFC seleccion;
    PaisajeFC habitat;
    LineRenderer laser; InputAction caminar,girar,gatillo,volver; bool previo,prevVolver,snap; float yaw,pitch=6;
    readonly List<XRInputSubsystem> subs=new List<XRInputSubsystem>();
    void OnEnable(){
        caminar=new InputAction("Avanzar",InputActionType.Value,"<XRController>{LeftHand}/thumbstick");girar=new InputAction("Girar",InputActionType.Value,"<XRController>{RightHand}/thumbstick");
        gatillo=new InputAction("Seleccionar",InputActionType.Button,"<XRController>{RightHand}/triggerPressed");
        volver=new InputAction("Mesa",InputActionType.Button,"<XRController>{LeftHand}/primaryButton");
        foreach(var a in new[]{caminar,girar,gatillo,volver})a.Enable();
    }
    void OnDestroy(){
        DestruirMinimapa();
        DestruirProyectorAtlas();
        if(cieloPaisaje)Destroy(cieloPaisaje);
        if(mallaGuante)Destroy(mallaGuante);
        if(mallaLluvia)Destroy(mallaLluvia);
        if(materialLluvia)Destroy(materialLluvia);
        if(materialTrazo)Destroy(materialTrazo);
        if(mapaMat)Destroy(mapaMat);
        if(biomaMat)Destroy(biomaMat);
    }
    void OnDisable(){foreach(var a in new[]{caminar,girar,gatillo,volver})a?.Dispose();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    Transform Nodo(string nombre,Transform padre){var t=new GameObject(nombre).transform;t.SetParent(padre,false);return t;}
    void Start(){
#if UNITY_EDITOR
        if(!sonidoFuego)sonidoFuego=UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Nature - Essentials/Ambiance_Fire_Big_Loop_Mono.wav");
#endif
        sala=GetComponent<SalaFC>();
        foreach(Transform t in transform)if(t.name.StartsWith("Provincia")||t.name.StartsWith("Rotulo GALÁPAGOS")||t.name.StartsWith("Rotulo ECUADOR "))t.gameObject.SetActive(false);
        dem=new[]{new RelieveFC("continente"),new RelieveFC("islas")};
        capas=JsonUtility.FromJson<RiesgoFC>(Resources.Load<TextAsset>("predicciones").text).layers;
        archivo=JsonUtility.FromJson<DatosFC>(Resources.Load<TextAsset>("atlasFocos").text);
        archivo.data=OrdenarFocos(archivo.data);
        mapaMat=new Material(Resources.Load<Shader>("ProyeccionAtlas"));
        biomaMat=new Material(Resources.Load<Shader>("Atlas"));biomaMat.SetFloat("_Contours",0);
        pivot=Nodo("Proyector topográfico",transform); contenido=Nodo("Cartografía",pivot);
        mandos=Nodo("Terminal de cartografía",transform); CrearMandos(); CrearFichaVR(); Marco(); PrepararConsola();
        laser= Nodo("Puntero",transform).gameObject.AddComponent<LineRenderer>();laser.positionCount=2;laser.startWidth=.006f;laser.endWidth=.003f;laser.sharedMaterial=sala.seleccionado;laser.enabled=false;
        Enfocar(0);CamaraMesa();
        if(!string.IsNullOrWhiteSpace(api))StartCoroutine(Actualizar());
    }
    void CamaraMesa(){sala.puesto.SetPositionAndRotation(new Vector3(0,0,-3.85f),Quaternion.identity);yaw=0;pitch=0;fasePasos=0;intensidadPasos=0;
        sala.vista.transform.localPosition=new Vector3(0,1.78f,0);sala.vista.transform.localRotation=Quaternion.identity;sala.vista.farClipPlane=1500;AplicarCamaraAtlas();}
    public void Enfocar(int r){region=r;zoom=1;azimut=0;pan=Vector3.zero;inclinacion=53;detalle="";Redibujar();}
    void Limpiar(){
        foreach(var p in superficies){Destroy(p.Key.GetComponent<MeshFilter>().sharedMesh);p.Key.SetActive(false);Destroy(p.Key);}superficies.Clear();
        LimpiarPuntos();
    }
    void LimpiarPuntos(){foreach(var p in marcas){p.Key.SetActive(false);Destroy(p.Key);}marcas.Clear();grupos.Clear();seleccion=null;marcaActiva=null;focoEnMira=null;detalle="";ActualizarFichaVR();}
    void Redibujar(){
        Limpiar();celdas=new Dictionary<int,CeldaFC>();foreach(var c in capas[horizonte].cells)celdas[RelieveFC.Key(c.lon,c.lat)]=c;
        Bounds bounds=new Bounds();bool primero=true;
        foreach(var d in dem){
            var mesh=d.Malla(region,riesgo?celdas:null);
            if(mesh.vertexCount==0){Destroy(mesh);continue;}
            var obj=Nodo("Superficie DEM",contenido).gameObject;obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mapaMat;
            obj.AddComponent<MeshCollider>().sharedMesh=mesh;superficies[obj]=d;
            if(primero){bounds=mesh.bounds;primero=false;}else bounds.Encapsulate(mesh.bounds);
        }
        limitesAtlas=bounds;centro=bounds.center;escala=Mathf.Min(3.8f/Mathf.Max(.1f,bounds.size.x),2.3f/Mathf.Max(.1f,bounds.size.z));
        mapaMat.SetFloat("_Riesgo",riesgo?1:0);
        AjustarPlacaAtlas();
        Puntos();Transformar();
    }
    int totalFocos;
    int NivelAgrupacion=>Mathf.FloorToInt(Mathf.Log(zoom,1.5f));

    void Puntos(bool conservarFicha=false){
        string idSeleccion=conservarFicha?seleccion?.id:null;
        LimpiarPuntos();
        totalFocos=0;
        var fuente=enLinea??archivo.data;
        DeteccionFC deteccionSeleccionada=null;
        if(!riesgo){
            float lado=.064f/(escala*Mathf.Pow(1.5f,NivelAgrupacion));
            var celdasFocos=new Dictionary<Vector2Int,GameObject>();
            foreach(var d in fuente){
                if((region!=0&&d.region_id!=ids[region])||(sensor!="TODOS"&&d.sensor!=sensor))continue;
                totalFocos++;
                if(idSeleccion==d.id)deteccionSeleccionada=d;
                var m=dem[d.longitude< -85?1:0];
                Vector3 pos=RelieveFC.Pos(d.longitude,d.latitude,m.Elev(d.longitude,d.latitude))+Vector3.up*(.016f/escala);
                var celda=new Vector2Int(Mathf.FloorToInt(pos.x/lado),Mathf.FloorToInt(pos.z/lado));
                if(celdasFocos.TryGetValue(celda,out var baliza)){
                    var grupo=grupos[baliza];
                    grupo.Add(d);
                    if(grupo.Count==2)MostrarAgrupacion(baliza);
                    continue;
                }
                baliza=CrearBaliza(d,pos);
                celdasFocos.Add(celda,baliza);
                grupos.Add(baliza,new List<DeteccionFC>{d});
                marcas.Add(baliza,d);
            }
        }
        sala.fuente.text=riesgo?"Susceptibilidad · "+capas[horizonte].date+" · "+capas[horizonte].days+" días":
            enLinea!=null?"API Fuego Claro · NASA FIRMS":"Archivo local · NASA FIRMS";
        if(estadoDatosVR)estadoDatosVR.text=riesgo?$"{EtiquetaRegion(region)} · Riesgo a {capas[horizonte].days} d":
            $"{(enLinea!=null?"API":"Archivo local")} · {totalFocos:N0} detecciones";
        sala.lectura.text=nombres[region]+(riesgo?"   /   PREDICCIÓN":"   /   DETECCIONES");
        if(deteccionSeleccionada!=null)Elegir(deteccionSeleccionada);
    }
    void Elegir(DeteccionFC d){
        if(libre && !habitat && !XRSettings.isDeviceActive) ModoLibre(false);
        if(marcaActiva)IluminarBaliza(marcaActiva,marcas[marcaActiva],false);
        seleccion=d;
        marcaActiva=grupos.FirstOrDefault(k=>k.Value.Contains(d)).Key;
        if(marcaActiva)IluminarBaliza(marcaActiva,d,true);
        detalle=d.province+"   ·   "+d.sensor+"\n"+d.acq_date+"  "+d.acq_time_local+" local\n"+d.latitude.ToString("F3")+"°, "+d.longitude.ToString("F3")+"°   ·   "+d.confidence_level;
        sala.lectura.text=detalle;ActualizarFichaVR();
    }
    void Pick(Ray ray,bool click,bool vr){
        bool ok=Physics.Raycast(ray,out var hit,30);
        if(vr){laser.SetPosition(0,ray.origin);laser.SetPosition(1,ok?hit.point:ray.GetPoint(6));}
        focoEnMira=ok&&marcas.TryGetValue(hit.collider.gameObject,out var sobre)?sobre:null;
        if(!click||!ok)return;
        var go=hit.collider.gameObject;if(go.name.StartsWith("Orden_")){Orden(go.name.Substring(6));return;}
        if(grupos.TryGetValue(go,out var grupo)){int i=(grupo.IndexOf(seleccion)+1)%grupo.Count;Elegir(grupo[i]);if(grupo.Count>1){detalle+="\nGrupo "+(i+1)+"/"+grupo.Count+" · pulsa para avanzar";sala.lectura.text=detalle;}return;}
        if(!superficies.TryGetValue(go,out var m))return;
        var pos=contenido.InverseTransformPoint(hit.point);bool isla=m==dem[1];
        float lon=isla?(pos.x+1.4f)/.38f-90.2f:(pos.x-.4f)/.36f-78.4f;
        float lat=isla?(pos.z-.12f)/.38f-.6f:pos.z/.36f-1.8f;
        int idx=Mathf.Clamp(Mathf.RoundToInt((lon-m.west)/m.step),0,m.w-1)+m.w*Mathf.Clamp(Mathf.RoundToInt((lat-m.south)/m.step),0,m.h-1);
        if(!riesgo&&region==0&&m.regiones[idx]>0){Enfocar(m.regiones[idx]);return;}
        CerrarFicha();
        detalle=m.Elev(lon,lat).ToString("F0")+" m   ·   "+lat.ToString("F3")+"°, "+lon.ToString("F3")+"°";
        if(riesgo)detalle+=(celdas.TryGetValue(RelieveFC.Key(lon,lat),out var c)?"\n"+c.province+" · "+c.level+" · "+c.p.ToString("P1"):"\nSin predicción en esta celda");
        sala.lectura.text=detalle;ActualizarFichaVR();
    }
    IEnumerator Actualizar(){
        consulta=true;
        estado="Consultando API Fuego Claro…";
        var registros=new Dictionary<string,DeteccionFC>(StringComparer.Ordinal);
        string periodo="";
        int offset=0;
        while(true){
            using var req=UnityWebRequest.Get(api.TrimEnd('/')+$"/detections?limit={LoteFocos}&offset={offset}&order=desc{periodo}");
            req.timeout=offset==0?45:25;
            yield return req.SendWebRequest();
            DatosFC respuesta=null;
            if(req.result==UnityWebRequest.Result.Success)
                try{respuesta=JsonUtility.FromJson<DatosFC>(req.downloadHandler.text);}
                catch(ArgumentException){}
            if(respuesta?.data==null||respuesta.meta==null||respuesta.pagination==null||
                respuesta.pagination.offset!=offset||(respuesta.pagination.truncated&&respuesta.data.Length==0)){
                estado="API sin respuesta válida · se conservan los datos disponibles";
                break;
            }
            if(respuesta.meta.data_mode!="real"){
                estado="API en modo "+(respuesta.meta.data_mode=="sample"?"muestra":"sin datos")+" · se conservan las detecciones disponibles";
                break;
            }
            if(offset==0&&respuesta.meta.period!=null)
                periodo="&start_date="+UnityWebRequest.EscapeURL(respuesta.meta.period.start??"")+
                    "&end_date="+UnityWebRequest.EscapeURL(respuesta.meta.period.end??"");
            foreach(var d in respuesta.data)
                if(d!=null&&!string.IsNullOrEmpty(d.id))registros[d.id]=d;
            if(!respuesta.pagination.truncated){
                enLinea=OrdenarFocos(registros.Values);
                estado=$"API actualizada · {enLinea.Length:N0} detecciones en Ecuador";
                if(!riesgo)Puntos(true);
                break;
            }
            offset+=respuesta.data.Length;
        }
        consulta=false;
    }

    static DeteccionFC[] OrdenarFocos(IEnumerable<DeteccionFC> datos)=>datos
        .OrderByDescending(d=>d.acq_date,StringComparer.Ordinal)
        .ThenByDescending(d=>d.acq_time_local,StringComparer.Ordinal).ToArray();
    void Orden(string cmd){
        if(cmd.StartsWith("MISION_")&&int.TryParse(cmd.Substring(7),out int ruta)){IniciarMision(ruta);return;}
        if(cmd.StartsWith("ZONA_")&&int.TryParse(cmd.Substring(5),out int zona)){Enfocar(zona);return;}
        switch(cmd){
        case "CONSULTA":MostrarConsulta(!consultaAbierta);break;
        case "TEXTO_GRANDE":AlternarTexto();break;
        case "ATLAS_MISIONES":MostrarMenuAtlasVR(true);break;
        case "ATLAS_MAPA":MostrarMenuAtlasVR(false);break;
        case "CAPA_FOCOS":if(riesgo){riesgo=false;Redibujar();}break;
        case "CAPA_RIESGO":if(!riesgo){riesgo=true;Redibujar();}break;
        case "WEB":Application.OpenURL("https://fuegoclaro-frontend.onrender.com");break;
        case "REGION":Enfocar((region+1)%5);break;
        case "RIESGO":riesgo=!riesgo;Redibujar();break;
        case "PLAZO":horizonte=(horizonte+1)%4;riesgo=true;Redibujar();break;
        case "ZOOM+":Zoom(1.25f);break;case "ZOOM-":Zoom(.8f);break;
        case "CENTRAR":RestablecerVista();break;case "CENITAL":RestablecerVista(89f);break;
        case "IZQUIERDA":azimut-=25;Transformar();break;case "GIRAR":azimut+=25;Transformar();break;case "INCLINAR":inclinacion=inclinacion>=75?15:inclinacion+15;Transformar();break;
        case "FOCO":EntrarDesdeFicha();break;case "CERRAR":CerrarFicha();break;case "NUEVO":Entrar(true);break;case "TERRENO":Entrar(false);break;case "ACTUALIZAR":if(!consulta)StartCoroutine(riesgo?ActualizarRiesgo():Actualizar());break;
        default:sensor=cmd;Puntos();break;
        }
    }
    public void Entrar(bool nueva){
        int nivel = habitat ? habitat.region : region;
        if(nivel > 0) AbrirTerreno(nivel,nueva);
    }
    void Salir(){if(habitat){DespedirEjercicio();habitat.gameObject.SetActive(false);Destroy(habitat.gameObject);habitat=null;RestaurarSala();}ModoLibre(false);CamaraMesa();ActualizarFichaVR();}
    void ModoLibre(bool si){libre=si;Cursor.lockState=si&&!XRSettings.isDeviceActive?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!si;if(si){sala.vista.fieldOfView=CampoBase;if(!XRSettings.isDeviceActive)sala.vista.transform.localPosition=new Vector3(0,1.72f,0);}else AplicarCamaraAtlas();}
    void Mover(Vector2 eje,Quaternion rot,float velocidad){
        Vector3 f=Vector3.ProjectOnPlane(rot*Vector3.forward,Vector3.up).normalized;
        var p=sala.puesto.position+(f*eje.y+Vector3.Cross(Vector3.up,f)*eje.x)*velocidad*Time.deltaTime;
        if(habitat){MoverEnRecorrido(p);return;}
        else{p.x=Mathf.Clamp(p.x,-5.3f,5.3f);p.z=Mathf.Clamp(p.z,-4.55f,3.35f);if(Mathf.Abs(p.x)<2.57f&&p.z> -1.96f&&p.z<1.69f)return;}
        sala.puesto.position=p;
    }
    void MoverEnRecorrido(Vector3 destino)
    {
        Vector3 origen=habitat.transform.position,p=sala.puesto.position-origen;
        Vector2 posicion=new Vector2(p.x,p.z);
        Vector2 diferencia=new Vector2(destino.x-origen.x,destino.z-origen.z)-posicion;
        int pasos=Mathf.Max(1,Mathf.CeilToInt(diferencia.magnitude/.14f));
        Vector2 avance=diferencia/pasos;
        for(int i=0;i<pasos;i++)
        {
            Vector2 c=Vector2.ClampMagnitude(posicion+avance,PaisajeFC.Radio);
            if(!IntentoPaso(c,ref posicion,ref p))
            {
                IntentoPaso(Vector2.ClampMagnitude(posicion+Vector2.right*avance.x,PaisajeFC.Radio),ref posicion,ref p);
                IntentoPaso(Vector2.ClampMagnitude(posicion+Vector2.up*avance.y,PaisajeFC.Radio),ref posicion,ref p);
            }
        }
        sala.puesto.position=origen+p;
    }

    bool IntentoPaso(Vector2 plano,ref Vector2 posicion,ref Vector3 pie)
    {
        if(!habitat.PasoInterior(plano,out float suelo)||suelo<.25f||habitat.EnAgua(plano.x,plano.y,suelo))return false;
        posicion=plano;pie=new Vector3(plano.x,suelo,plano.y);
        return true;
    }
    void Update(){
        if(!sala)return;
        bool vr=XRSettings.isDeviceActive;
        bool mostrarConsola=vr&&!habitat;
        if(mandos.gameObject.activeSelf!=mostrarConsola){mandos.gameObject.SetActive(mostrarConsola);Transformar();}
        laser.enabled=mostrarConsola;
        if(vr){
            ActualizarVR();
            if(informeEjercicio==null){ActualizarAmbiente(Time.deltaTime,true);ActualizarEjercicio(Time.deltaTime);}
            return;
        }
        OcultarManosVR();
        if(panelOperativoVR)panelOperativoVR.gameObject.SetActive(false);
        var kb=Keyboard.current;var ms=Mouse.current;
        if(informeEjercicio!=null){ControlInformePC(kb);return;}
        if(kb==null||ms==null){ActualizarAmbiente(Time.deltaTime,false);ActualizarEjercicio(Time.deltaTime);return;}
        if(!habitat&&kb.jKey.wasPressedThisFrame){mostrarMisionesAtlas=!mostrarMisionesAtlas;return;}
        if(habitat&&ControlOperativoPC(kb))
        {
            ControlRescatePC(false, Time.deltaTime);
            ActualizarAmbiente(Time.deltaTime,false);ActualizarEjercicio(Time.deltaTime);return;
        }
        if(kb.escapeKey.wasPressedThisFrame){if(cargandoTerreno){peticionTerreno++;CancelarAvisoTerreno();return;}if(habitat)FinalizarEjercicio();else if(seleccion!=null)CerrarFicha();else if(consultaAbierta)MostrarConsulta(false);else {ModoLibre(!libre);if(!libre)CamaraMesa();}return;}
        if(!habitat&&!libre&&kb.tabKey.wasPressedThisFrame)filtrosAtlas=!filtrosAtlas;
        if(habitat&&kb.mKey.wasPressedThisFrame)minimapaOculto=!minimapaOculto;
        if(habitat&&(kb.eKey.wasPressedThisFrame||kb.rKey.wasPressedThisFrame)){FinalizarEjercicio(kb.rKey.wasPressedThisFrame);return;}
        if(habitat)MandosAmbiente(kb);
        Vector2 delta=ms.delta.ReadValue();
        if(libre){
            yaw+=delta.x*.105f;pitch=Mathf.Clamp(pitch-delta.y*.105f,-76,82);sala.puesto.rotation=Quaternion.Euler(0,yaw,0);sala.vista.transform.localRotation=Quaternion.Euler(pitch,0,0);
            var eje=new Vector2((kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0),(kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0));
            bool lleva=habitat&&habitat.LlevaAnimal;
            bool correr = habitat && !lleva && kb.leftShiftKey.isPressed;
            Vector3 antes = sala.puesto.position;
            Mover(Vector2.ClampMagnitude(eje,1),sala.puesto.rotation,habitat?(lleva?3.2f:correr?7.2f:4.2f)*RitmoPorExposicion():2.4f);
            CamaraEscritorio(sala.puesto.position - antes, eje, correr);
            if(habitat){
                TomarSuministro(kb.gKey.wasPressedThisFrame,sala.vista.transform);
                ControlRescatePC(kb.qKey.wasPressedThisFrame,Time.deltaTime);
                if(habitat.LlevaAnimal)OcultarHerramientas();
                else ControlHerramientasPC(kb.digit1Key.wasPressedThisFrame,kb.digit2Key.wasPressedThisFrame,ms.leftButton.isPressed,Time.deltaTime);
                ActualizarAmbiente(Time.deltaTime,false);
                ActualizarEjercicio(Time.deltaTime);
            }else Pick(new Ray(sala.vista.transform.position,sala.vista.transform.forward),ms.leftButton.wasPressedThisFrame,false);
        }else{
            if(kb.homeKey.wasPressedThisFrame) RestablecerVista();
            Vector2 pos=ms.position.ReadValue();if(SobrePanel(pos)){focoEnMira=null;return;}
            if(ms.scroll.ReadValue().y!=0)Zoom(ms.scroll.ReadValue().y>0?1.13f:.885f);
            if(ms.rightButton.isPressed){azimut+=delta.x*.35f;inclinacion=Mathf.Clamp(inclinacion-delta.y*.25f,5,86);Transformar();}
            if(ms.middleButton.isPressed){pan=Vector3.ClampMagnitude(pan-new Vector3(delta.x,delta.y,0)*(.0035f/zoom),1.4f);Transformar();}
            Pick(sala.vista.ScreenPointToRay(pos),ms.leftButton.wasPressedThisFrame,false);
        }
    }
    void ActualizarVR(){
        var cabeza=InputDevices.GetDeviceAtXRNode(XRNode.Head);
        var mano=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);var izquierda=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        SubsystemManager.GetSubsystems(subs);Vector3 offset=subs.Any(s=>s.running&&s.GetTrackingOriginMode()==TrackingOriginModeFlags.Floor)?Vector3.zero:Vector3.up*1.65f;
        if(cabeza.TryGetFeatureValue(XRFeatures.deviceRotation,out Quaternion rot))sala.vista.transform.localRotation=rot;
        if(cabeza.TryGetFeatureValue(XRFeatures.devicePosition,out Vector3 pos))sala.vista.transform.localPosition=pos+offset;
        bool back=volver.IsPressed()||(izquierda.TryGetFeatureValue(XRFeatures.primaryButton,out bool primaria)&&primaria);
        bool click=gatillo.IsPressed()||(mano.TryGetFeatureValue(XRFeatures.triggerButton,out bool b)&&b);
        ActualizarManosVR(izquierda,mano,offset);
        if(informeEjercicio!=null){
            MostrarInformeVR();
            if(back&&!prevVolver)Salir();
            else if(click&&!previo)RepetirEjercicio(false);
            prevVolver=back;previo=click;
            return;
        }
        Mover(caminar.ReadValue<Vector2>(),sala.vista.transform.rotation,habitat?(habitat.LlevaAnimal?3.15f:4)*RitmoPorExposicion():1.8f);
        float x=girar.ReadValue<Vector2>().x;if(!snap&&Mathf.Abs(x)>.7f)sala.puesto.Rotate(Vector3.up,Mathf.Sign(x)*30);snap=Mathf.Abs(x)>.5f;
        if(back&&!prevVolver){if(cargandoTerreno){peticionTerreno++;CancelarAvisoTerreno();}else if(habitat)FinalizarEjercicio();else if(seleccion!=null)CerrarFicha();else if(consultaAbierta)MostrarConsulta(false);else RestablecerVista();}prevVolver=back;
        if(habitat&&informeEjercicio==null){
            if(ControlOperativoVR(izquierda,mano,click))
            {
                habitat.ActualizarRescate(Time.deltaTime,sala.vista.transform.position,
                    manoIzquierda!=null&&manoIzquierda.raiz.gameObject.activeInHierarchy?manoIzquierda.raiz:sala.vista.transform,
                    manoIzquierda!=null&&manoIzquierda.raiz.gameObject.activeInHierarchy,manoDerecha?.raiz);
                ActualizarBrazosRescate(true);
            }
            else
            {
                ControlRescateVR(izquierda,Time.deltaTime);
                bool agarre=mano.TryGetFeatureValue(XRFeatures.gripButton,out bool pulsado)&&pulsado;
                if(habitat.LlevaAnimal)OcultarHerramientas();
                else ControlHerramientasVR(click,agarre,Time.deltaTime);
            }
        }
        if(!habitat&&mano.TryGetFeatureValue(XRFeatures.devicePosition,out pos)&&mano.TryGetFeatureValue(XRFeatures.deviceRotation,out rot))
            Pick(new Ray(sala.puesto.TransformPoint(pos+offset),sala.puesto.rotation*rot*Vector3.forward),click&&!previo,true);
        if(informeEjercicio==null)ActualizarPlanoVR();
        previo=click;
    }
}
















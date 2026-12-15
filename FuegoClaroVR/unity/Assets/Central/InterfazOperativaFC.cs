using UnityEngine;
using UnityEngine.InputSystem;
using XR=UnityEngine.XR.CommonUsages;
using DispositivoXR=UnityEngine.XR.InputDevice;

public partial class GuardiaFC
{
    enum PantallaOperativa { Cerrada, Telefono, Guia }
    PantallaOperativa pantallaOperativa;
    static bool textoGrandeCacheado;
    static bool textoGrandeCargado;
    bool letrasGrandes,movimientoReducido,previoTelefonoVR,previoSuministroVR;
    TextMesh textoOperativoVR;
    Transform panelOperativoVR;
    GUIStyle textoOperacion;
    GUIStyle etiquetaOperacion;
    GUIStyle botonOperacion;
    static readonly Color FondoOperacion=new Color(.028f,.067f,.086f,.97f);
    static readonly Color TextoSuave=new Color(.76f,.87f,.90f);
    static readonly Color AlertaOperacion=new Color(1,.76f,.47f);

    internal static bool TextoGrandeActivo
    {
        get
        {
            if(!textoGrandeCargado)
            {
                textoGrandeCacheado=PlayerPrefs.GetInt("TextoOperativoGrande",0)==1;
                textoGrandeCargado=true;
            }
            return textoGrandeCacheado;
        }
    }

    internal static float FactorEscalaActivo => TextoGrandeActivo ? 1.40f : 1.22f;
    float FactorEscalaUI => letrasGrandes ? 1.40f : 1.22f;
    int TallaCuerpoUI(int basePrevia) => Mathf.Max(letrasGrandes ? 19 : 16, Mathf.RoundToInt(basePrevia * FactorEscalaUI));
    int TallaLeyendaUI(int basePrevia) => Mathf.Max(letrasGrandes ? 16 : 14, Mathf.RoundToInt(basePrevia * FactorEscalaUI));
    int TallaTituloUI(int basePrevia) => Mathf.RoundToInt(basePrevia * FactorEscalaUI);
    float EscalaTextoVR(float basePrevia) => basePrevia * FactorEscalaUI;
    float EscalaContenedorUI(float basePrevia) => basePrevia * FactorEscalaUI;

    void IniciarInterfazOperativa()
    {
        pantallaOperativa=PantallaOperativa.Cerrada;
        letrasGrandes=TextoGrandeActivo;
        movimientoReducido=PlayerPrefs.GetInt("ReducirMovimientoOperativo",0)==1;
        previoTelefonoVR=previoSuministroVR=false;
        OcultarInterfazOperativa();
    }

    void OcultarInterfazOperativa()
    {
        pantallaOperativa=PantallaOperativa.Cerrada;
        if(panelOperativoVR)panelOperativoVR.gameObject.SetActive(false);
    }

    void AbrirPantalla(PantallaOperativa pantalla,bool vr)
    {
        pantallaOperativa=pantallaOperativa==pantalla?PantallaOperativa.Cerrada:pantalla;
        if(vr)return;
        Cursor.visible=pantallaOperativa!=PantallaOperativa.Cerrada;
        Cursor.lockState=Cursor.visible?CursorLockMode.None:CursorLockMode.Locked;
    }

    bool ControlOperativoPC(Keyboard teclado)
    {
        if(teclado.pKey.wasPressedThisFrame)AbrirPantalla(PantallaOperativa.Telefono,false);
        if(teclado.hKey.wasPressedThisFrame)AbrirPantalla(PantallaOperativa.Guia,false);
        if(pantallaOperativa==PantallaOperativa.Cerrada)return false;
        if(teclado.escapeKey.wasPressedThisFrame)AbrirPantalla(pantallaOperativa,false);
        else if(pantallaOperativa==PantallaOperativa.Telefono&&teclado.enterKey.wasPressedThisFrame)ConfirmarAvisoOperativo(false);
        else if(pantallaOperativa==PantallaOperativa.Guia)
        {
            if(teclado.vKey.wasPressedThisFrame)AlternarTexto();
            if(teclado.kKey.wasPressedThisFrame)AlternarMovimiento();
        }
        OcultarHerramientas();
        return true;
    }

    bool ControlOperativoVR(DispositivoXR izquierda,DispositivoXR derecha,bool gatilloDerecho)
    {
        bool telefono=izquierda.TryGetFeatureValue(XR.primary2DAxisClick,out bool l)&&l;
        bool usar=derecha.TryGetFeatureValue(XR.primary2DAxisClick,out bool r)&&r;
        if(telefono&&!previoTelefonoVR)AbrirPantalla(PantallaOperativa.Telefono,true);
        bool abierto=pantallaOperativa==PantallaOperativa.Telefono;
        if(abierto)
        {
            if(gatilloDerecho&&!previo)ConfirmarAvisoOperativo(true);
            OcultarHerramientas();
        }
        else TomarSuministro(usar&&!previoSuministroVR,manoDerecha!=null&&manoDerecha.raiz.gameObject.activeInHierarchy?manoDerecha.raiz:sala.vista.transform);
        previoTelefonoVR=telefono;previoSuministroVR=usar;
        MostrarPanelOperativoVR(pantallaOperativa==PantallaOperativa.Telefono,izquierda);
        return abierto;
    }

    void ConfirmarAvisoOperativo(bool vr)
    {
        bool guiada=misionGuiada!=null;
        if(habitat.SolicitarApoyo(guiada)&&guiada)AbrirPantalla(PantallaOperativa.Telefono,vr);
    }

    void MostrarPanelOperativoVR(bool telefono,DispositivoXR izquierda)
    {
        bool mapa=izquierda.TryGetFeatureValue(XR.gripButton,out bool agarre)&&agarre;
        string suministro=NombreSuministro();
        bool mostrar=telefono||mapa||humoCercano>.34f||calorCercano>.37f||suministro.Length>0;
        if(!mostrar){if(panelOperativoVR)panelOperativoVR.gameObject.SetActive(false);return;}
        if(!panelOperativoVR)
        {
            panelOperativoVR=Nodo("Teléfono y estado RV",transform);
            PiezaEquipo(panelOperativoVR,PrimitiveType.Cube,new Vector3(0,0,.014f),new Vector3(.76f,.44f,.043f),Quaternion.identity,sala.Tinta("132732"));
            textoOperativoVR=TextoFichaVR("",Vector3.zero,.0108f);
            textoOperativoVR.transform.SetParent(panelOperativoVR,false);
        }
        ActualizarPanelOperativoVR();
        var v=sala.vista.transform;
        panelOperativoVR.SetPositionAndRotation(v.position+v.forward*.95f+v.right*.23f+v.up*.045f,v.rotation);
        panelOperativoVR.gameObject.SetActive(true);
        textoOperativoVR.text=telefono?$"TELÉFONO DEL EJERCICIO\n911 · Llamada simulada\n{habitat.EstadoApoyo}\nGatillo derecho · Solicitar\nStick izq. pulsado · Cerrar":
            $"Salud {salud:F0}%    Oxígeno {oxigeno:F0}%\nHidratación {hidratacion:F0}%   {temperaturaLocal:F0} °C\n"+
            (suministro.Length>0?suministro+" · Pulsa stick der.":AlertaDeRiesgo())+"\n"+habitat.EstadoApoyo;
    }

    void ActualizarPanelOperativoVR()
    {
        if(panelOperativoVR)panelOperativoVR.localScale=Vector3.one*(letrasGrandes?1.24f:1.12f);
    }

    string AlertaDeRiesgo()
    {
        if(oxigeno<35)return "Oxígeno bajo · Retírate a aire limpio";
        if(calorCercano>.46f)return "Calor peligroso · Aléjate del frente";
        if(humoCercano>.41f)return "Humo denso · Busca aire limpio";
        if(hidratacion<38)return "Necesitas agua · Vuelve a la base";
        return "";
    }

    void AlternarTexto()
    {
        letrasGrandes=!letrasGrandes;
        textoGrandeCacheado=letrasGrandes;
        textoGrandeCargado=true;
        PlayerPrefs.SetInt("TextoOperativoGrande",letrasGrandes?1:0);
        PlayerPrefs.Save();
        RefrescarEscalaUIViva();
    }
    void AlternarMovimiento(){movimientoReducido=!movimientoReducido;PlayerPrefs.SetInt("ReducirMovimientoOperativo",movimientoReducido?1:0);}

    void RefrescarEscalaUIViva()
    {
        if(sala && sala.lectura && sala.fuente)
        {
            sala.lectura.characterSize=EscalaTextoVR(.077f);
            sala.fuente.characterSize=EscalaTextoVR(.083f);
        }
        ActualizarConsolaAtlasVR();
        ActualizarFichaVR();
        ActualizarPanelOperativoVR();
        ActualizarTamanoGuiaMisionVR();
        ActualizarTamanoInformeVR();
        ActualizarTamanoMapaVR();
    }

    readonly GUIContent contenidoOperacion=new GUIContent();

    float AltoLineaOperacion(string texto,float ancho,int talla,bool negrita)
    {
        if(textoOperacion==null)textoOperacion=new GUIStyle(GUI.skin.label){wordWrap=true};
        textoOperacion.fontSize=talla;
        textoOperacion.fontStyle=negrita?FontStyle.Bold:FontStyle.Normal;
        contenidoOperacion.text=texto??"";
        return Mathf.Max(talla+6f,textoOperacion.CalcHeight(contenidoOperacion,ancho)+4f);
    }

    void EscribirOperacion(Rect rect,string texto,int talla,Color color,bool negrita=false,bool centrar=false)
    {
        if(textoOperacion==null)textoOperacion=new GUIStyle(GUI.skin.label){wordWrap=true};
        textoOperacion.normal.textColor=color;
        textoOperacion.fontStyle=negrita?FontStyle.Bold:FontStyle.Normal;
        textoOperacion.fontSize=talla;
        textoOperacion.alignment=centrar?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.Label(rect,texto,textoOperacion);
    }

    bool BotonOperativo(string texto,bool activo=false)
    {
        if(botonOperacion==null)
        {
            botonOperacion=new GUIStyle(GUIStyle.none) {
                alignment=TextAnchor.MiddleCenter,wordWrap=true,fontStyle=FontStyle.Bold,
                padding=new RectOffset(10,10,6,6),margin=new RectOffset(3,3,4,4)
            };
            botonOperacion.normal.textColor=botonOperacion.focused.textColor=
                botonOperacion.hover.textColor=botonOperacion.active.textColor=Color.white;
        }
        botonOperacion.fontSize=TallaCuerpoUI(16);
        var contenido=new GUIContent(texto);
        var r=GUILayoutUtility.GetRect(contenido,botonOperacion,GUILayout.ExpandWidth(true),GUILayout.MinHeight(EscalaContenedorUI(38f)));
        bool resaltado=GUI.enabled&&r.Contains(Event.current.mousePosition);
        Color relleno=activo?new Color(.095f,.34f,.32f):new Color(.15f,.23f,.29f);
        Color borde=activo?new Color(.35f,.83f,.76f):new Color(.49f,.62f,.69f);
        if(resaltado)relleno=Color.Lerp(relleno,new Color(.24f,.46f,.48f),.47f);
        if(!GUI.enabled){relleno=new Color(.095f,.15f,.18f);borde=new Color(.29f,.40f,.45f);}
        RectColor(r,borde);
        RectColor(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),relleno);
        bool pulsado=GUI.Button(r,GUIContent.none,GUIStyle.none);
        bool habilitado=GUI.enabled;
        GUI.enabled=true;
        EscribirOperacion(r,texto,botonOperacion.fontSize,habilitado?Color.white:TextoSuave,true,true);
        GUI.enabled=habilitado;
        return pulsado;
    }

    string RumboOperativo(Vector2 objetivo)
    {
        Vector3 diferencia=habitat.transform.TransformPoint(new Vector3(objetivo.x,0,objetivo.y))-sala.puesto.position;
        diferencia.y=0;
        var rumbo=Vector3.ProjectOnPlane(sala.vista.transform.forward,Vector3.up);
        float giro=Vector3.SignedAngle(rumbo,diferencia,Vector3.up);
        string orientacion=Mathf.Abs(giro)<23?"al frente":Mathf.Abs(giro)>144?"detrás":giro<0?"a la izquierda":"a la derecha";
        return $"{diferencia.magnitude:F0} m · {orientacion}";
    }

    Rect RectPanelEstadoOperativo
    {
        get
        {
            int talla=TallaCuerpoUI(16);
            int tallaSec=TallaLeyendaUI(15);
            float fila=EscalaContenedorUI(27f);
            float ancho=Mathf.Min(EscalaContenedorUI(378f),Screen.width-28);
            float hCab=talla+12, hSub=talla+8, hPie=tallaSec+12;
            float alto=14+hCab+hSub+fila*3+hPie+10;
            return new Rect(14,14,ancho,alto);
        }
    }

    void DibujarOperacion()
    {
        bool estrecha=Screen.width<800;
        int talla=TallaCuerpoUI(16);
        int tallaSec=TallaLeyendaUI(15);
        float fila=EscalaContenedorUI(27f);
        var panel=RectPanelEstadoOperativo;
        float ancho=panel.width;
        float hCab=talla+12, hSub=talla+8;
        RectColor(panel,FondoOperacion);
        RectColor(new Rect(panel.x,panel.y,3,panel.height),Cian);
        EscribirOperacion(new Rect(29,20,ancho-32,hCab),EtiquetaRegion(habitat.region)+" · Estado del ejercicio",talla+1,Color.white,true);
        int sectores=habitat.SectoresArdiendo;
        float ySub=20+hCab;
        EscribirOperacion(new Rect(29,ySub,ancho-30,hSub),$"{sectores} {(sectores==1?"sector activo":"sectores activos")}   ·   {temperaturaLocal:F0} °C locales",talla,TextoSuave);
        float yBarras=ySub+hSub+4;
        BarraOperacion(yBarras,fila,"Salud",salud,new Color(.43f,.88f,.71f),ancho,talla);
        BarraOperacion(yBarras+fila,fila,"Oxígeno",oxigeno,new Color(.43f,.77f,1),ancho,talla);
        BarraOperacion(yBarras+fila*2,fila,"Hidratación",hidratacion,new Color(.47f,.83f,.92f),ancho,talla);
        EscribirOperacion(new Rect(29,yBarras+fila*3+4,ancho-27,tallaSec+10),$"Quemaduras {quemaduras:F0} % · Máscara {(tieneMascara?"puesta":"sin colocar")}",tallaSec,TextoSuave);

        float anchoPie=Mathf.Min(EscalaContenedorUI(579f),Screen.width-28);
        string accion=NombreSuministro();
        string alerta=AlertaDeRiesgo();
        string guia=habitat.LlevaAnimal&&habitat.BuscarRefugio(out var refugio)&&!estadoRescate.StartsWith("Dejando")&&!estadoRescate.StartsWith("Entregar")
            ? "Refugio · "+RumboOperativo(refugio) :
            habitat.LlevaAnimal?estadoRescate:accion.Length>0?"G · "+accion:relojSuministros>0?avisoSuministro:
            estadoRescate.StartsWith("Recoger")?"Q · "+estadoRescate:
            !tienePala&&!tieneManguera&&habitat.TieneBase?"Equípate en la base · "+RumboOperativo(habitat.PlanoDeBase):estadoHerramienta;
        bool guiada=misionGuiada!=null;
        string l1=guiada?TituloGuiaMision():(alerta.Length>0?alerta:guia);
        Color c1=guiada?ColorObjetivo:(alerta.Length>0?AlertaOperacion:Color.white);
        string l2=guiada?InstruccionGuiaMision(false):
            (alerta.Length>0&&accion.Length>0?"G · "+accion:habitat.EstadoApoyo+"    ·    A salvo "+habitat.AnimalesRescatados+"/"+habitat.AnimalesTotales);
        Color c2=guiada?Color.white:TextoSuave;
        string l3=guiada?(alerta.Length>0?alerta:EstadoGuiaMision()):
            (estrecha?"P Teléfono   H Controles   G Usar":"1 Manguera    2 Pala    Q Rescate    P Teléfono    H Controles");
        Color c3=guiada&&alerta.Length>0?AlertaOperacion:TextoSuave;
        float anchoTextoPie=anchoPie-20;
        float h1=AltoLineaOperacion(l1,anchoTextoPie,talla,true);
        float h2=AltoLineaOperacion(l2,anchoTextoPie,tallaSec,false);
        float h3=AltoLineaOperacion(l3,anchoTextoPie,tallaSec,false);
        float altoPie=h1+h2+h3+16;
        var pie=new Rect((Screen.width-anchoPie)*.5f,Screen.height-altoPie-12,anchoPie,altoPie);
        RectColor(pie,FondoOperacion);
        EscribirOperacion(new Rect(pie.x+10,pie.y+5,anchoTextoPie,h1),l1,talla,c1,true,true);
        EscribirOperacion(new Rect(pie.x+10,pie.y+5+h1,anchoTextoPie,h2),l2,tallaSec,c2,false,true);
        EscribirOperacion(new Rect(pie.x+10,pie.y+5+h1+h2,anchoTextoPie,h3),l3,tallaSec,c3,false,true);
        if(progresoZanja>0&&!habitat.LlevaAnimal)RectColor(new Rect(pie.x,pie.yMax-3,pie.width*Mathf.Clamp01(progresoZanja/TiempoCavar),3),Cian);
        Vector2 centro=new Vector2(Screen.width*.5f,Screen.height*.5f);
        RectColor(new Rect(centro.x-6,centro.y-1,12,2),Color.white);
        RectColor(new Rect(centro.x-1,centro.y-6,2,12),Color.white);
        if(pantallaOperativa!=PantallaOperativa.Cerrada)DibujarPantallaOperativa(talla);
    }

    void BarraOperacion(float y,float fila,string titulo,float valor,Color color,float ancho,int talla)
    {
        float x=29+ancho*.44f, disponible=ancho*.28f;
        EscribirOperacion(new Rect(29,y,ancho*.45f,fila),titulo,talla,Color.white);
        RectColor(new Rect(x,y+fila*.44f,disponible,7),new Color(.19f,.25f,.29f));
        RectColor(new Rect(x,y+fila*.44f,disponible*valor*.01f,7),valor<32?AlertaOperacion:color);
        EscribirOperacion(new Rect(x+disponible+10,y,ancho*.23f,fila),$"{valor:F0} %",talla,Color.white,true);
    }

    Vector2 scrollOperativo;
    void DibujarPantallaOperativa(int talla)
    {
        bool telefono=pantallaOperativa==PantallaOperativa.Telefono;
        float ancho=Mathf.Min(EscalaContenedorUI(telefono?416f:550f),Screen.width-32);
        float alto=Mathf.Min(EscalaContenedorUI(telefono?354f:486f),Screen.height-28);
        var r=new Rect((Screen.width-ancho)*.5f,(Screen.height-alto)*.5f,ancho,alto);
        RectColor(new Rect(0,0,Screen.width,Screen.height),new Color(.015f,.04f,.052f,.73f));
        RectColor(r,FondoOperacion);
        RectColor(new Rect(r.x,r.y,r.width,4),Cian);
        GUILayout.BeginArea(new Rect(r.x+16,r.y+15,r.width-32,r.height-30));
        scrollOperativo=GUILayout.BeginScrollView(scrollOperativo);
        int tallaSec=TallaLeyendaUI(15);
        if(telefono)
        {
            Etiqueta("Teléfono del ejercicio",TallaTituloUI(22),Color.white,true);
            GUILayout.Space(12);
            Etiqueta("911",TallaTituloUI(46),Cian,true);
            Etiqueta("Llamada simulada. Activa el apoyo aéreo del ejercicio.",talla,TextoSuave);
            GUILayout.Space(12);
            Etiqueta(habitat.EstadoApoyo,talla+1,Color.white,true);
            GUI.enabled=!habitat.SolicitudAerea&&(habitat.SectoresArdiendo>0||misionGuiada!=null);
            if(BotonOperativo(habitat.SectoresArdiendo>0?"Solicitar helicóptero · Enter":"Confirmar aviso · Enter",true))
                ConfirmarAvisoOperativo(false);
            GUI.enabled=true;
        }
        else
        {
            Etiqueta("Controles y accesibilidad",TallaTituloUI(22),Color.white,true);
            GUILayout.Space(8);
            Etiqueta("WASD caminar · Mayús correr · Ratón mirar",talla,Color.white);
            Etiqueta("G equipar, conectar o beber dentro de la base y junto a la toma",talla,Color.white);
            Etiqueta("1 manguera · 2 pala · Mantén clic para usar",talla,Color.white);
            Etiqueta("Q recoge al animal. Pulsa Q en el refugio para entregarlo.",talla,Color.white);
            Etiqueta("P teléfono · M minimapa · E reporte",talla,Color.white);
            Etiqueta("F linterna · T hora · C clima",talla,TextoSuave);
            Etiqueta(TextoAmbiente(),tallaSec,TextoSuave);
            GUILayout.Space(8);
            if(BotonOperativo($"Texto grande (V)   {(letrasGrandes?"Activado":"Desactivado")}",letrasGrandes))AlternarTexto();
            if(BotonOperativo($"Movimiento reducido (K)   {(movimientoReducido?"Activado":"Desactivado")}",movimientoReducido))AlternarMovimiento();
            GUILayout.Space(6);
            Etiqueta("Los medidores representan la exposición simulada del personaje.",tallaSec,TextoSuave);
        }
        GUILayout.Space(8);
        if(BotonOperativo("Cerrar · Esc"))AbrirPantalla(pantallaOperativa,false);
        GUILayout.EndScrollView();GUILayout.EndArea();
    }
}

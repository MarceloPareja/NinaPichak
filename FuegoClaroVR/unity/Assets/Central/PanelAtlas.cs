using UnityEngine;

public partial class GuardiaFC
{
    float AnchoPanel => Mathf.Clamp(Screen.width * (letrasGrandes ? .29f : .26f),
        Mathf.Min(letrasGrandes ? 310 : 280, Screen.width * .42f), letrasGrandes ? 415 : 375);
    Rect BarraAtlasPC
    {
        get
        {
            float alto = EscalaContenedorUI(82f);
            float ancho = Mathf.Min(EscalaContenedorUI(490f), Screen.width - 32);
            return new Rect((Screen.width - ancho) * .5f, Screen.height - alto - 16, ancho, alto);
        }
    }
    Rect MarcoAtlasPC
    {
        get
        {
            var barra = BarraAtlasPC;
            float maxAlto = barra.x < AnchoPanel + 28 ? barra.y - 26 : Screen.height - 32;
            return new Rect(16, 16, AnchoPanel, Mathf.Clamp(EscalaContenedorUI(720f), 260, maxAlto));
        }
    }
    bool AbrirInspectorAtlas=>seleccion!=null||(riesgo&&!string.IsNullOrEmpty(detalle));
    Vector2 scroll;
    bool mostrarMisionesAtlas,filtrosAtlas;
    DeteccionFC focoEnMira;
    Transform consolaAtlasVR,controlesVR,selectorMisionesVR;
    TextMesh estadoDatosVR,textoBotonTextoGrandeVR;
    static readonly Color Cian=new Color(.35f,.94f,.87f);
    static readonly Color FondoAtlas=new Color(.027f,.077f,.106f,.98f);
    static readonly Color MarcoPantalla=new Color(.18f,.36f,.42f,1);

    void Marco()
    {
        foreach(Transform t in transform)
        {
            string objeto=t.name;
            var r=t.GetComponent<Renderer>();
            if(objeto=="Rotulo FUEGO CLARO"||objeto.StartsWith("Rotulo CENTRAL DE OPERACIONES")||
                objeto=="Océano Pacífico"||objeto.StartsWith("Meridiano")||objeto.StartsWith("Paralelo"))
            {
                t.gameObject.SetActive(false);
                continue;
            }
            if(!r)continue;
            if(objeto.StartsWith("Muro"))r.sharedMaterial=sala.Tinta("172936");
            else if(objeto=="Suelo"||objeto=="Techo")r.sharedMaterial=sala.Tinta("121F29");
            else if(objeto=="Canto de mesa"||objeto=="Pie de mesa")r.sharedMaterial=sala.Tinta("1B3340");
            else if(objeto=="Franja de guardia"||objeto=="Luminaria")r.sharedMaterial=sala.Tinta("49A4A5");
            else if(objeto=="Armario de dotación"||objeto=="Puerta")r.sharedMaterial=sala.Tinta("36505D");
            else if(objeto=="Tirador")r.sharedMaterial=sala.Tinta("70ADA9");
            else if(objeto=="Rejilla")r.sharedMaterial=sala.Tinta("172F3B");
        }
        sala.lectura.transform.position=new Vector3(2.05f,2.25f,4.57f);
        sala.fuente.transform.position=new Vector3(2.05f,2.73f,4.57f);
        sala.lectura.characterSize=EscalaTextoVR(0.01386f);
        sala.fuente.characterSize=EscalaTextoVR(0.00946f);
        var raiz=Nodo("Arquitectura de la central",transform);
        var oscuro=sala.Tinta("11222D");var luz=sala.Tinta("54B5B1");
        PiezaEquipo(raiz,PrimitiveType.Cube,new Vector3(0,2.84f,4.59f),new Vector3(6.60f,2.75f,.13f),Quaternion.identity,oscuro);
        for(int i=-1;i<=1;i+=2)
        {
            PiezaEquipo(raiz,PrimitiveType.Cube,new Vector3(i*3.20f,2.90f,4.50f),new Vector3(.027f,2.40f,.04f),Quaternion.identity,luz);
            PiezaEquipo(raiz,PrimitiveType.Cube,new Vector3(i*2.29f,1.02f,-1.50f),new Vector3(.16f,.027f,.085f),Quaternion.identity,luz);
            PiezaEquipo(raiz,PrimitiveType.Cube,new Vector3(i*1.82f,.86f,-1.60f),new Vector3(.77f,.021f,.04f),Quaternion.identity,luz);
        }
    }

    TextMesh RotuloCentral(Transform padre,string texto,Vector3 pos,float talla,Color color)
    {
        var rotulo=TextoFichaVR(texto,Vector3.zero,talla);
        rotulo.transform.SetParent(padre,false);
        rotulo.transform.localPosition=pos;
        rotulo.color=color;
        return rotulo;
    }

    void CrearMandos()
    {
        var consola=Nodo("Consola del atlas RV",mandos);
        consolaAtlasVR=consola;
        consola.localPosition=new Vector3(-2.22f,2.36f,-1.30f);
        var fondo=sala.Tinta("152B36");
        PiezaEquipo(consola,PrimitiveType.Cube,new Vector3(0,-.125f,.025f),new Vector3(1.56f,1.58f,.045f),Quaternion.identity,fondo);
        RotuloCentral(consola,"FUEGO CLARO",new Vector3(0,.52f,-.037f),.021f,Color.white);
        BotonAtlasVR(consola,"ATLAS_MAPA","Atlas",new Vector3(-.365f,.34f,0),.65f,"285665");
        BotonAtlasVR(consola,"ATLAS_MISIONES","Misiones",new Vector3(.365f,.34f,0),.65f,"356A61");
        controlesVR=Nodo("Cartografía y capas",consola);
        BotonAtlasVR(controlesVR,"CAPA_FOCOS","Focos",new Vector3(-.365f,.18f,0),.65f,"24505A");
        BotonAtlasVR(controlesVR,"CAPA_RIESGO","Riesgo",new Vector3(.365f,.18f,0),.65f,"24505A");
        for(int i=0;i<5;i++)
            BotonAtlasVR(controlesVR,"ZONA_"+i,EtiquetaRegion(i),new Vector3(-.47f+i%3*.47f,.02f-i/3*.144f,0),.426f,"223E4B");
        BotonAtlasVR(controlesVR,"PLAZO","Horizonte",new Vector3(.47f,-.124f,0),.426f,"285665");
        BotonAtlasVR(controlesVR,"CENTRAR","Centrar",new Vector3(-.47f,-.30f,0),.426f,"223E4B");
        BotonAtlasVR(controlesVR,"ZOOM+","Zoom +",new Vector3(0,-.30f,0),.426f,"223E4B");
        BotonAtlasVR(controlesVR,"ZOOM-","Zoom −",new Vector3(.47f,-.30f,0),.426f,"223E4B");
        BotonAtlasVR(controlesVR,"TERRENO","Explorar la región",new Vector3(-.365f,-.47f,0),.65f,"285665");
        BotonAtlasVR(controlesVR,"ACTUALIZAR","Actualizar datos",new Vector3(.365f,-.47f,0),.65f,"223E4B");
        BotonAtlasVR(controlesVR,"ANTERIOR","‹ Focos",new Vector3(-.365f,-.607f,0),.65f,"223E4B");
        BotonAtlasVR(controlesVR,"SIGUIENTE","Focos ›",new Vector3(.365f,-.607f,0),.65f,"223E4B");
        selectorMisionesVR=Nodo("Selector de misiones RV",consola);
        for(int i=1;i<=4;i++)
            BotonAtlasVR(selectorMisionesVR,"MISION_"+i,EtiquetaRegion(i)+"  ·  "+MisionGuiadaFC.Resumenes[i],
                new Vector3(0,.15f-(i-1)*.175f,0),1.36f,"245952",.0132f);
        textoBotonTextoGrandeVR=BotonAtlasVR(consola,"TEXTO_GRANDE","",new Vector3(0,-.748f,0),1.36f,"223E4B",.0135f);
        estadoDatosVR=RotuloCentral(consola,"",new Vector3(0,-.862f,-.034f),.0124f,Cian);
        MostrarMenuAtlasVR(false);
        ActualizarConsolaAtlasVR();
    }

    void ActualizarConsolaAtlasVR()
    {
        if(!consolaAtlasVR)return;
        consolaAtlasVR.localScale=Vector3.one*(letrasGrandes?1.24f:1.12f);
        if(textoBotonTextoGrandeVR)
            textoBotonTextoGrandeVR.text="Texto grande: "+(letrasGrandes?"Activado":"Desactivado");
    }

    TextMesh BotonAtlasVR(Transform padre,string comando,string etiqueta,Vector3 punto,float ancho,string tinta,float talla=.0140f)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name="Orden_"+comando;go.transform.SetParent(padre,false);
        go.transform.localPosition=punto;go.transform.localScale=new Vector3(ancho,.120f,.044f);
        go.GetComponent<Renderer>().sharedMaterial=sala.Tinta(tinta);
        return RotuloCentral(padre,etiqueta,punto+Vector3.back*.031f,talla,Color.white);
    }

    void MostrarMenuAtlasVR(bool misiones)
    {
        controlesVR.gameObject.SetActive(!misiones);
        selectorMisionesVR.gameObject.SetActive(misiones);
    }

    static string EtiquetaRegion(int nivel)=>nivel==4?"Galápagos":nombres[nivel];
    void RectColor(Rect r,Color c){var prev=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;}
    GUIStyle EstiloEtiqueta(int size,Color color,bool bold=false)
    {
        if(etiquetaOperacion==null)etiquetaOperacion=new GUIStyle(GUI.skin.label){wordWrap=true};
        etiquetaOperacion.fontSize=size;
        etiquetaOperacion.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        etiquetaOperacion.normal.textColor=color;
        return etiquetaOperacion;
    }

    void Etiqueta(string texto,int size,Color color,bool bold=false)
    {
        GUILayout.Label(texto,EstiloEtiqueta(size,color,bold));
    }

    bool Boton(string texto,bool activo=false)=>BotonOperativo(texto,activo);

    void OnGUI()
    {
        if(!sala||UnityEngine.XR.XRSettings.isDeviceActive)return;
        if(informeEjercicio!=null){DibujarInforme();return;}
        if(cargandoTerreno)
        {
            int tallaCarga=TallaCuerpoUI(15);
            float anchoCarga=Mathf.Min(EscalaContenedorUI(280f),Screen.width-28);
            contenidoOperacion.text=mensajeTerreno??"";
            float altoCarga=Mathf.Max(EscalaContenedorUI(40f),
                EstiloEtiqueta(tallaCarga,Color.white,true).CalcHeight(contenidoOperacion,anchoCarga-24)+16f);
            var cajaCarga=new Rect((Screen.width-anchoCarga)*.5f,16,anchoCarga,altoCarga);
            RectColor(cajaCarga,FondoAtlas);
            RectColor(new Rect(cajaCarga.x,cajaCarga.y,cajaCarga.width,3),Cian);
            EscribirOperacion(new Rect(cajaCarga.x+12,cajaCarga.y+6,cajaCarga.width-24,cajaCarga.height-10),
                mensajeTerreno,tallaCarga,Color.white,true,true);
        }
        if(habitat)
        {
            if(pantallaOperativa==PantallaOperativa.Cerrada)DibujarMinimapa();
            DibujarOperacion();return;
        }
        if(libre)
        {
            EscribirOperacion(new Rect(14,14,Mathf.Min(EscalaContenedorUI(540f),Screen.width-28),EscalaContenedorUI(28f)),
                "Sala de operaciones · WASD caminar · Esc volver al atlas",TallaCuerpoUI(16),Color.white);
            return;
        }
        DibujarCentralAtlas();
    }

    void DibujarCentralAtlas()
    {
        var rect=MarcoAtlasPC;
        RectColor(rect,FondoAtlas);
        RectColor(new Rect(rect.x,rect.y,rect.width,3),Cian);
        GUILayout.BeginArea(new Rect(rect.x+12,rect.y+12,rect.width-24,rect.height-22));
        scroll=GUILayout.BeginScrollView(scroll);
        Etiqueta("FUEGO CLARO",TallaLeyendaUI(14),Cian,true);
        Etiqueta("Central de riesgos",TallaTituloUI(25),Color.white,true);
        GUILayout.Space(8);
        GUILayout.BeginHorizontal();
        if(BotonOperativo("Atlas",!mostrarMisionesAtlas))mostrarMisionesAtlas=false;
        if(BotonOperativo("Misiones",mostrarMisionesAtlas))mostrarMisionesAtlas=true;
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
        if(mostrarMisionesAtlas)DibujarCatalogoMisiones();
        else DibujarFiltrosAtlas();
        GUILayout.EndScrollView();GUILayout.EndArea();
        DibujarBarraAtlas();
        if(AbrirInspectorAtlas)DibujarFicha();
    }

    void DibujarCatalogoMisiones()
    {
        for(int i=1;i<=4;i++)
        {
            Etiqueta(EtiquetaRegion(i),TallaLeyendaUI(14),Cian,true);
            if(BotonOperativo(MisionGuiadaFC.Titulos[i]))IniciarMision(i);
            Etiqueta(MisionGuiadaFC.Resumenes[i],TallaLeyendaUI(13),TextoSuave);
            GUILayout.Space(9);
        }
        GUILayout.Space(6);
        if(BotonOperativo($"Texto grande   {(letrasGrandes?"Activado":"Desactivado")}",letrasGrandes))AlternarTexto();
    }

    void DibujarFiltrosAtlas()
    {
        GUILayout.BeginHorizontal();
        if(BotonOperativo("Focos",!riesgo))Orden("CAPA_FOCOS");
        if(BotonOperativo("Riesgo",riesgo))Orden("CAPA_RIESGO");
        GUILayout.EndHorizontal();
        GUILayout.Space(8);
        Etiqueta("Región",TallaCuerpoUI(15),Color.white,true);
        GUILayout.BeginHorizontal();
        for(int i=0;i<3;i++)if(BotonOperativo(EtiquetaRegion(i),region==i))Enfocar(i);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        for(int i=3;i<5;i++)if(BotonOperativo(EtiquetaRegion(i),region==i))Enfocar(i);
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
        if(riesgo)
        {
            Etiqueta("Horizonte de predicción",TallaCuerpoUI(15),Color.white,true);
            GUILayout.BeginHorizontal();
            for(int i=0;i<capas.Length;i++)
                if(BotonOperativo(capas[i].days+" d",horizonte==i)){horizonte=i;Redibujar();}
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            foreach(string nivel in new[]{"Bajo","Medio","Alto","Extremo"})Etiqueta(nivel,TallaLeyendaUI(12),RelieveFC.Nivel(nivel),true);
            GUILayout.EndHorizontal();
            Etiqueta("Clic en el terreno para ver el riesgo estimado.",TallaLeyendaUI(13),TextoSuave);
        }
        else
        {
            Etiqueta("Detecciones · "+lista.Count,TallaCuerpoUI(15),Color.white,true);
            GUILayout.BeginHorizontal();
            if(BotonOperativo("Anterior"))Orden("ANTERIOR");
            if(BotonOperativo("Siguiente"))Orden("SIGUIENTE");
            GUILayout.EndHorizontal();
            Etiqueta($"Página {pagina+1} de {Mathf.Max(1,Mathf.CeilToInt(lista.Count/(float)PorPagina))}",TallaLeyendaUI(13),TextoSuave);
            GUILayout.Space(6);
            if(BotonOperativo(filtrosAtlas?"Ocultar filtros":"Filtrar por sensor",filtrosAtlas))filtrosAtlas=!filtrosAtlas;
            if(filtrosAtlas)
            {
                GUILayout.BeginHorizontal();
                foreach(string s in new[]{"TODOS","VIIRS","MODIS"})
                    if(BotonOperativo(s,sensor==s))Orden(s);
                GUILayout.EndHorizontal();
            }
        }
        GUILayout.Space(8);
        Etiqueta(sala.fuente.text,TallaLeyendaUI(13),TextoSuave);
        if(estado.Length>0)Etiqueta(estado,TallaLeyendaUI(13),TextoSuave);
        if(BotonOperativo(consulta?"Consultando…":"Actualizar datos"))Orden("ACTUALIZAR");
        if(region>0&&BotonOperativo("Explorar terreno"))Entrar(false);
        if(BotonOperativo("Abrir Fuego Claro web"))Orden("WEB");
        if(BotonOperativo($"Texto grande   {(letrasGrandes?"Activado":"Desactivado")}",letrasGrandes))AlternarTexto();
    }

    void DibujarBarraAtlas()
    {
        var rect=BarraAtlasPC;
        RectColor(rect,FondoAtlas);
        RectColor(new Rect(rect.x,rect.y,rect.width,1),MarcoPantalla);
        float altoBotones=EscalaContenedorUI(48f);
        GUILayout.BeginArea(new Rect(rect.x+6,rect.y+5,rect.width-12,altoBotones));
        GUILayout.BeginHorizontal();
        if(BotonOperativo("−"))Zoom(.84f);
        if(BotonOperativo("+"))Zoom(1.19f);
        if(BotonOperativo("Cenital"))RestablecerVista(89f);
        if(BotonOperativo("Centrar"))RestablecerVista();
        GUILayout.EndHorizontal();GUILayout.EndArea();
        string pista=focoEnMira==null?"Clic seleccionar · rueda zoom · clic derecho y arrastra para girar":
            focoEnMira.province+" · "+focoEnMira.sensor+" · Clic para abrir la ficha";
        EscribirOperacion(new Rect(rect.x+6,rect.y+altoBotones+6,rect.width-12,rect.height-altoBotones-10),
            pista,TallaLeyendaUI(13),TextoSuave,false,true);
    }
}

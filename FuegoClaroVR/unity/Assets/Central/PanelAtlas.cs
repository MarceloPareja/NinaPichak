using UnityEngine;

public partial class GuardiaFC
{
    float AnchoPanel=>Mathf.Clamp(Screen.width*.225f,239,315);
    Rect MarcoAtlasPC=>new Rect(16,16,AnchoPanel,Mathf.Min(Screen.height-32,720));
    Rect BarraAtlasPC=>new Rect((Screen.width-Mathf.Min(490,Screen.width-32))*.5f,Screen.height-98,
        Mathf.Min(490,Screen.width-32),82);
    bool AbrirInspectorAtlas=>seleccion!=null||(riesgo&&!string.IsNullOrEmpty(detalle));
    Vector2 scroll;
    bool mostrarMisionesAtlas,filtrosAtlas;
    DeteccionFC focoEnMira;
    Transform controlesVR,selectorMisionesVR;
    TextMesh estadoDatosVR;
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
        sala.lectura.characterSize*=.77f;sala.fuente.characterSize*=.83f;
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
        consola.localPosition=new Vector3(-2.22f,2.36f,-1.30f);
        var fondo=sala.Tinta("152B36");
        PiezaEquipo(consola,PrimitiveType.Cube,new Vector3(0,-.075f,.025f),new Vector3(1.51f,1.40f,.045f),Quaternion.identity,fondo);
        RotuloCentral(consola,"FUEGO CLARO",new Vector3(0,.51f,-.037f),.019f,Color.white);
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
                new Vector3(0,.15f-(i-1)*.175f,0),1.36f,"245952",.012f);
        estadoDatosVR=RotuloCentral(consola,"",new Vector3(0,-.724f,-.034f),.011f,Cian);
        MostrarMenuAtlasVR(false);
    }

    void BotonAtlasVR(Transform padre,string comando,string etiqueta,Vector3 punto,float ancho,string tinta,float talla=.0127f)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name="Orden_"+comando;go.transform.SetParent(padre,false);
        go.transform.localPosition=punto;go.transform.localScale=new Vector3(ancho,.120f,.044f);
        go.GetComponent<Renderer>().sharedMaterial=sala.Tinta(tinta);
        RotuloCentral(padre,etiqueta,punto+Vector3.back*.031f,talla,Color.white);
    }

    void MostrarMenuAtlasVR(bool misiones)
    {
        controlesVR.gameObject.SetActive(!misiones);
        selectorMisionesVR.gameObject.SetActive(misiones);
    }

    static string EtiquetaRegion(int nivel)=>nivel==4?"Galápagos":nombres[nivel];
    void RectColor(Rect r,Color c){var prev=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;}
    void Etiqueta(string texto,int size,Color color,bool bold=false)
    {
        var sty=new GUIStyle(GUI.skin.label){fontSize=size,wordWrap=true,fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
        sty.normal.textColor=color;GUILayout.Label(texto,sty);
    }

    bool Boton(string texto,bool activo=false)=>BotonOperativo(texto,activo);

    void OnGUI()
    {
        if(!sala||UnityEngine.XR.XRSettings.isDeviceActive)return;
        if(informeEjercicio!=null){DibujarInforme();return;}
        if(cargandoTerreno)GUI.Box(new Rect((Screen.width-250)/2,16,250,36),mensajeTerreno);
        if(habitat)
        {
            if(pantallaOperativa==PantallaOperativa.Cerrada)DibujarMinimapa();
            DibujarOperacion();return;
        }
        if(libre)
        {
            EscribirOperacion(new Rect(14,14,540,25),"Sala de operaciones · WASD caminar · Esc volver al atlas",16,Color.white);
            return;
        }
        DibujarCentralAtlas();
    }

    void DibujarCentralAtlas()
    {
        var rect=MarcoAtlasPC;
        RectColor(rect,FondoAtlas);
        RectColor(new Rect(rect.x,rect.y,rect.width,3),Cian);
        GUILayout.BeginArea(new Rect(rect.x+11,rect.y+11,rect.width-22,rect.height-21));
        scroll=GUILayout.BeginScrollView(scroll);
        Etiqueta("FUEGO CLARO",14,Cian,true);
        Etiqueta("Central de riesgos",25,Color.white,true);
        GUILayout.Space(7);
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
            Etiqueta(EtiquetaRegion(i),14,Cian,true);
            if(BotonOperativo(MisionGuiadaFC.Titulos[i]))IniciarMision(i);
            Etiqueta(MisionGuiadaFC.Resumenes[i],13,TextoSuave);
            GUILayout.Space(8);
        }
    }

    void DibujarFiltrosAtlas()
    {
        GUILayout.BeginHorizontal();
        if(BotonOperativo("Focos",!riesgo))Orden("CAPA_FOCOS");
        if(BotonOperativo("Riesgo",riesgo))Orden("CAPA_RIESGO");
        GUILayout.EndHorizontal();
        GUILayout.Space(7);
        Etiqueta("Región",15,Color.white,true);
        GUILayout.BeginHorizontal();
        for(int i=0;i<3;i++)if(BotonOperativo(EtiquetaRegion(i),region==i))Enfocar(i);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        for(int i=3;i<5;i++)if(BotonOperativo(EtiquetaRegion(i),region==i))Enfocar(i);
        GUILayout.EndHorizontal();
        GUILayout.Space(9);
        if(riesgo)
        {
            Etiqueta("Horizonte de predicción",15,Color.white,true);
            GUILayout.BeginHorizontal();
            for(int i=0;i<capas.Length;i++)
                if(BotonOperativo(capas[i].days+" d",horizonte==i)){horizonte=i;Redibujar();}
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            foreach(string nivel in new[]{"Bajo","Medio","Alto","Extremo"})Etiqueta(nivel,12,RelieveFC.Nivel(nivel),true);
            GUILayout.EndHorizontal();
            Etiqueta("Clic en el terreno para ver el riesgo estimado.",13,TextoSuave);
        }
        else
        {
            Etiqueta("Detecciones · "+lista.Count,15,Color.white,true);
            GUILayout.BeginHorizontal();
            if(BotonOperativo("Anterior"))Orden("ANTERIOR");
            if(BotonOperativo("Siguiente"))Orden("SIGUIENTE");
            GUILayout.EndHorizontal();
            Etiqueta($"Página {pagina+1} de {Mathf.Max(1,Mathf.CeilToInt(lista.Count/(float)PorPagina))}",13,TextoSuave);
            GUILayout.Space(5);
            if(BotonOperativo(filtrosAtlas?"Ocultar filtros":"Filtrar por sensor",filtrosAtlas))filtrosAtlas=!filtrosAtlas;
            if(filtrosAtlas)
            {
                GUILayout.BeginHorizontal();
                foreach(string s in new[]{"TODOS","VIIRS","MODIS"})
                    if(BotonOperativo(s,sensor==s))Orden(s);
                GUILayout.EndHorizontal();
            }
        }
        GUILayout.Space(7);
        Etiqueta(sala.fuente.text,13,TextoSuave);
        if(estado.Length>0)Etiqueta(estado,13,TextoSuave);
        if(BotonOperativo(consulta?"Consultando…":"Actualizar datos"))Orden("ACTUALIZAR");
        if(region>0&&BotonOperativo("Explorar terreno"))Entrar(false);
        if(BotonOperativo("Abrir Fuego Claro web"))Orden("WEB");
    }

    void DibujarBarraAtlas()
    {
        var rect=BarraAtlasPC;
        RectColor(rect,FondoAtlas);
        RectColor(new Rect(rect.x,rect.y,rect.width,1),MarcoPantalla);
        GUILayout.BeginArea(new Rect(rect.x+6,rect.y+4,rect.width-12,46));
        GUILayout.BeginHorizontal();
        if(BotonOperativo("−"))Zoom(.84f);
        if(BotonOperativo("+"))Zoom(1.19f);
        if(BotonOperativo("Cenital"))RestablecerVista(89f);
        if(BotonOperativo("Centrar"))RestablecerVista();
        GUILayout.EndHorizontal();GUILayout.EndArea();
        string pista=focoEnMira==null?"Clic seleccionar · rueda zoom · clic derecho y arrastra para girar":
            focoEnMira.province+" · "+focoEnMira.sensor+" · Clic para abrir la ficha";
        EscribirOperacion(new Rect(rect.x+4,rect.y+56,rect.width-8,18),pista,13,TextoSuave,false,true);
    }
}

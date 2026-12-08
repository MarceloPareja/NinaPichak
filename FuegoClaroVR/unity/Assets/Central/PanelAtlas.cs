using System.Linq;
using UnityEngine;

public partial class GuardiaFC {
    float AnchoPanel=>Mathf.Clamp(Screen.width*.22f,245,365);
    Vector2 scroll;
    GUIStyle fichaRecorrido;
    static readonly Color Cian=new Color(.35f,.94f,.87f);
        void Marco(){
        // Enmarcar la proyección sin tapar las crestas ni superponer rótulos al mapa.
        foreach(Transform t in transform)if(t.name=="Rotulo FUEGO CLARO" || t.name.StartsWith("Rotulo CENTRAL DE OPERACIONES"))t.gameObject.SetActive(false);
        sala.lectura.transform.position=new Vector3(3.32f,2.56f,1.35f);sala.lectura.characterSize*=.80f;
        sala.fuente.transform.position=new Vector3(3.32f,2.9f,1.35f);sala.fuente.characterSize*=.86f;
        var bastidor=Nodo("Marco luminoso del atlas",transform);
        var mat=sala.Tinta("56CCBF");
        for(int i=0;i<4;i++){
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Guía de proyección";go.transform.SetParent(bastidor,false);
            bool vertical=i<2;go.transform.localPosition=vertical?new Vector3(i==0?-2.35f:2.62f,2.25f,1.95f):new Vector3(.135f,i==2?1.01f:3.49f,1.95f);
            go.transform.localScale=vertical?new Vector3(.012f,2.48f,.012f):new Vector3(4.97f,.012f,.012f);go.GetComponent<Renderer>().sharedMaterial=mat;Destroy(go.GetComponent<Collider>());
        }
    }
    Transform controlesVR;
    void CrearMandos(){
        controlesVR=Nodo("Consultas VR",mandos);
        string[] cmds={"REGION","RIESGO","PLAZO","ZOOM+","ZOOM-","GIRAR","INCLINAR","ANTERIOR","SIGUIENTE","TERRENO","NUEVO","CENTRAR","CENITAL","ACTUALIZAR","WEB"};
        string[] labels={"Región","Riesgo","Horizonte","Ampliar","Reducir","Girar","Inclinar","Anterior","Siguiente","Mapa original","Otra semilla","Centrar","Cenital","Actualizar","Web Fuego Claro"};
        for(int i=0;i<cmds.Length;i++){
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Orden_"+cmds[i];go.transform.SetParent(controlesVR,false);
            go.transform.localPosition=new Vector3(-2.18f+(i%2)*.55f,2.21f-(i/2)*.165f,-.92f);go.transform.localScale=new Vector3(.53f,.15f,.055f);
            go.GetComponent<Renderer>().sharedMaterial=sala.Tinta(i>=9?"895639":"17434B");
            var text=Nodo(labels[i],controlesVR);text.localPosition=go.transform.localPosition+Vector3.back*.033f;
            var t=text.gameObject.AddComponent<TextMesh>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.GetComponent<Renderer>().sharedMaterial=t.font.material;
            t.fontSize=48;t.characterSize=.019f;t.anchor=TextAnchor.MiddleCenter;t.color=Cian;t.text=labels[i];
        }
    }
    void RectColor(Rect r,Color c){var prev=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;}
    void Etiqueta(string texto,int size,Color color,bool bold=false){
        var sty=new GUIStyle(GUI.skin.label){fontSize=size,wordWrap=true,fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
        sty.normal.textColor=color;GUILayout.Label(texto,sty);
    }
    bool Boton(string texto,bool activo=false){
        var old=GUI.backgroundColor;GUI.backgroundColor=activo?new Color(.12f,.75f,.66f):new Color(.22f,.36f,.40f);
        bool clic=GUILayout.Button(texto,GUILayout.MinHeight(26));GUI.backgroundColor=old;return clic;
    }
    void OnGUI(){
        if(!sala||UnityEngine.XR.XRSettings.isDeviceActive)return;
        if(informeEjercicio!=null){DibujarInforme();return;}
        if(cargandoTerreno)GUI.Box(new Rect((Screen.width-250)/2,16,250,36),mensajeTerreno);
        if(habitat||libre){
            if(habitat)
            {
                DibujarFichaRecorrido();
                DibujarMinimapa();
                DibujarHerramienta();
            }
            else
            {
                GUI.Box(new Rect(16,16,Mathf.Min(580,Screen.width-32),45),"Sala de operaciones   ·   WASD caminar   ·   Clic seleccionar   ·   Esc al atlas");
                GUI.Label(new Rect(Screen.width/2-5,Screen.height/2-10,25,24),"+");
            }
            return;
        }
        if (!consultaAbierta)
        {
            if (GUI.Button(RectAcceso, "Consultar datos  ·  Tab")) MostrarConsulta(true);
            DibujarFicha();
            return;
        }
        float w=AnchoPanel;var panel=new Rect(12,12,w,Screen.height-24);
        RectColor(panel,new Color(.017f,.067f,.087f,.97f));RectColor(new Rect(12,12,w,3),Cian);
        GUILayout.BeginArea(new Rect(25,23,w-26,Screen.height-46));scroll=GUILayout.BeginScrollView(scroll);
        Etiqueta("FUEGO CLARO   /   ECUADOR",11,Cian,true);GUILayout.BeginHorizontal();Etiqueta("Atlas",25,Color.white,true);GUILayout.FlexibleSpace();if(Boton("Cerrar"))MostrarConsulta(false);GUILayout.EndHorizontal();
        GUILayout.Space(5);GUILayout.BeginHorizontal();if(Boton("Detecciones",!riesgo)&&riesgo)Orden("RIESGO");if(Boton("Predicción",riesgo)&&!riesgo)Orden("RIESGO");GUILayout.EndHorizontal();
        Etiqueta("SECCIÓN",11,Cian,true);GUILayout.BeginHorizontal();for(int i=0;i<3;i++)if(Boton(nombres[i],region==i))Enfocar(i);GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();for(int i=3;i<5;i++)if(Boton(nombres[i],region==i))Enfocar(i);GUILayout.EndHorizontal();
        if(riesgo){
            Etiqueta("Horizonte del modelo",15,Color.white,true);GUILayout.BeginHorizontal();
            for(int i=0;i<capas.Length;i++)if(Boton(capas[i].days+" d",horizonte==i)){horizonte=i;detalle="";Redibujar();}
            GUILayout.EndHorizontal();Etiqueta("Emitido "+capas[horizonte].date+" · celdas de 0,1°",12,Color.white);
            foreach(string s in new[]{"Bajo","Medio","Alto","Extremo"})Etiqueta("■  "+s,13,RelieveFC.Nivel(s),true);
            Etiqueta("Gris · sin dato. Pulsa una celda para ver su probabilidad.",12,Color.white); if(Boton(consulta?"Consultando…":"Actualizar predicción"))Orden("ACTUALIZAR");
        }else{
            GUILayout.BeginHorizontal();foreach(string s in new[]{"TODOS","VIIRS","MODIS"})if(Boton(s,sensor==s))Orden(s);GUILayout.EndHorizontal();
            Etiqueta(sala.fuente.text,12,Color.white);GUILayout.BeginHorizontal();
            if(Boton("‹"))Orden("ANTERIOR");GUILayout.Label((pagina+1)+" / "+Mathf.Max(1,Mathf.CeilToInt(lista.Count/(float)PorPagina)),GUILayout.Width(70));if(Boton("›"))Orden("SIGUIENTE");GUILayout.EndHorizontal();
            if(Boton(consulta?"Consultando…":"Actualizar sección desde la API"))Orden("ACTUALIZAR");
        }
        if(seleccion==null && detalle.Length>0)Etiqueta(detalle,14,new Color(1,.84f,.51f),true);if(estado.Length>0)Etiqueta(estado,11,Color.white);
        GUILayout.Space(6);Etiqueta("PROYECTOR",11,Cian,true);
        GUILayout.BeginHorizontal();if(Boton("−"))Orden("ZOOM-");if(Boton("Centrar"))Orden("CENTRAR");if(Boton("+"))Orden("ZOOM+");GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if(Boton("↶"))Orden("IZQUIERDA");
        if(Boton("Cenital"))Orden("CENITAL");
        if(Boton("↷"))Orden("GIRAR");
        GUILayout.EndHorizontal();
        Etiqueta("Rueda · zoom   /   Derecho · girar\nCentral · desplazar   /   Inicio · centrar",12,Color.white);
        if(region>0 && Boton("Mapa original · "+nombres[region]))Entrar(false);
        if(Boton("Abrir Fuego Claro en el navegador"))Orden("WEB");
        if(Boton("Recorrer la sala"))ModoLibre(true);
        if(!riesgo){GUILayout.Space(6);Etiqueta("DETECCIONES EN PANTALLA",11,Cian,true);
            foreach(var d in lista.Skip(pagina*PorPagina).Take(PorPagina))if(Boton(d.province+"  ·  "+d.acq_date,seleccion==d))Elegir(d);}
        GUILayout.EndScrollView();GUILayout.EndArea();DibujarFicha();
    }

    void DibujarFichaRecorrido()
    {
        if(fichaRecorrido==null)
            fichaRecorrido=new GUIStyle(GUI.skin.box){wordWrap=true,alignment=TextAnchor.UpperLeft,padding=new RectOffset(10,10,7,7)};
        string sitio=focoDelTerreno!=null?focoDelTerreno.province+" · "+focoDelTerreno.acq_date:habitat.PuntoDeInteres;
        string variante=focoDelTerreno==null&&varianteTerreno!=0?"Variante regional":habitat.NombreVariante;
        string agua=string.IsNullOrEmpty(habitat.AguaDelEscenario)?"":" · "+habitat.AguaDelEscenario;
        string texto=$"{nombres[habitat.region]}   /   {sitio} · {PaisajeFC.Radio} m\n"
            +$"{variante} · {habitat.FuenteRelieve} · {habitat.ElevacionFoco:F0} m{agua}\n"
            +TextoAmbiente()+"\n"
            +$"{habitat.SectoresArdiendo} sectores con fuego · Linterna {(linternaActiva?"encendida":"apagada")}\n"
            +"WASD caminar · Shift correr · M mapa\nT hora · C clima · F linterna";
        float ancho=Mathf.Min(580,Screen.width-32);
        bool abajo=!minimapaOculto && Screen.width<700;
        if(!minimapaOculto&&!abajo)ancho=Mathf.Min(ancho,Screen.width-LadoMinimapa-54);
        float alto=fichaRecorrido.CalcHeight(new GUIContent(texto),ancho);
        GUI.Box(new Rect(16,abajo?Screen.height-alto-16:16,ancho,alto),texto,fichaRecorrido);
    }
}









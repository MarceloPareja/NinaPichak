using UnityEngine;
using UnityEngine.InputSystem;

sealed class RegistroEjercicioFC
{
    public float Segundos { get; private set; }
    public float Agua { get; private set; }
    public float AguaAlFuego { get; private set; }

    public void Avanzar(float delta)=>Segundos+=delta;
    public void RegistrarAgua(float volumen,bool alcanza)
    {
        Agua+=volumen;
        if(alcanza)AguaAlFuego+=volumen;
    }
}

sealed class ResultadoEjercicioFC
{
    public readonly string Zona;
    public readonly float Segundos,Litros,Precision;
    public readonly int Activas,Afectadas,Apagadas,Tramos,Conectados,ConEfecto;
    public readonly int Control,Agua,Zanjas,Rescate,Animales,Rescatados,TrasladosSeguros;
    public int MaxControl=>Animales>0?40:56;
    public int MaxAgua=>Animales>0?15:18;
    public int MaxZanjas=>Animales>0?20:26;
    public int Nota=>Control+Agua+Zanjas+Rescate;
    public string Estado=>Activas==0?"Sin llamas activas":"Quedan llamas activas";
    public string Tiempo=>$"{(int)(Segundos/60):00}:{(int)Segundos%60:00}";

    public ResultadoEjercicioFC(string zona,RegistroEjercicioFC registro,PaisajeFC sector)
    {
        Zona=zona;Segundos=registro.Segundos;Litros=registro.Agua;
        Precision=Litros>0?Mathf.Clamp01(registro.AguaAlFuego/Litros):0;
        Activas=sector.SectoresArdiendo;Afectadas=sector.SectoresAfectados;Apagadas=sector.SectoresApagados;
        Tramos=sector.TramosCavados;Conectados=sector.MayorLineaDeZanjas();ConEfecto=sector.TramosQueFrenaron;
        Animales=sector.AnimalesTotales;Rescatados=sector.AnimalesRescatados;TrasladosSeguros=sector.AnimalesSinExposicion;
        int cierre=Animales>0?22:32;
        int baseZanja=Animales>0?11:14;
        Control=(Afectadas>0&&Activas==0?cierre:0)+Mathf.RoundToInt((MaxControl-cierre)*Apagadas/(float)Mathf.Max(1,Afectadas));
        Agua=Mathf.RoundToInt(MaxAgua*Precision);
        Zanjas=Mathf.RoundToInt(baseZanja*Mathf.Clamp01(Conectados/3f)+(MaxZanjas-baseZanja)*Mathf.Clamp01(ConEfecto/2f));
        Rescate=Mathf.RoundToInt((20f*Rescatados+5f*TrasladosSeguros)/Mathf.Max(1,Animales));
    }
}

public partial class GuardiaFC
{
    RegistroEjercicioFC registroEjercicio;
    ResultadoEjercicioFC informeEjercicio;
    float tiempoSinFuego;
    bool previoAgarreHerramienta;
    bool varianteTrasInforme;
    Transform panelInformeVR;
    TextMesh tituloInformeVR,datosInformeVR,pieInformeVR;
    GUIStyle guiaHerramientaGUI;

    void IniciarEjercicio()
    {
        OcultarBrazosRescate();
        registroEjercicio=new RegistroEjercicioFC();
        informeEjercicio=null;
        tiempoSinFuego=0;varianteTrasInforme=false;
        previoRescateVR=false;estadoRescate="";
        if(panelInformeVR)panelInformeVR.gameObject.SetActive(false);
        IniciarHerramientas();
    }

    void ActualizarEjercicio(float delta)
    {
        if(!habitat||informeEjercicio!=null)return;
        registroEjercicio.Avanzar(delta);
        if(habitat.PuedeIntervenir&&habitat.SectoresArdiendo==0&&habitat.AnimalesRescatados==habitat.AnimalesTotales)
        {
            tiempoSinFuego+=delta;
            if(tiempoSinFuego>=1.15f)FinalizarEjercicio();
        }
        else tiempoSinFuego=0;
    }

    void FinalizarEjercicio(bool otraVariante=false)
    {
        if(!habitat||informeEjercicio!=null)return;
        varianteTrasInforme=otraVariante;
        string zona=nombres[habitat.region]+" · "+habitat.NombreVariante;
        informeEjercicio=new ResultadoEjercicioFC(zona,registroEjercicio,habitat);
        OcultarHerramientas();
        OcultarBrazosRescate();
        if(planoVR)planoVR.SetActive(false);
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }

    void DespedirEjercicio()
    {
        OcultarHerramientas();
        OcultarBrazosRescate();
        informeEjercicio=null;registroEjercicio=null;
        if(panelInformeVR)panelInformeVR.gameObject.SetActive(false);
    }

    void RepetirEjercicio(bool variante)
    {
        if(!habitat||relieveDelTerreno==null)return;
        if(variante)varianteTerreno++;
        ConstruirTerreno(habitat.region,focoDelTerreno,relieveDelTerreno);
    }

    void ControlInformePC(Keyboard teclado)
    {
        if(teclado==null)return;
        if(teclado.escapeKey.wasPressedThisFrame)Salir();
        else if(teclado.rKey.wasPressedThisFrame)RepetirEjercicio(true);
        else if(teclado.enterKey.wasPressedThisFrame)RepetirEjercicio(varianteTrasInforme);
    }

    void DibujarHerramienta()
    {
        if(!habitat.PuedeIntervenir)return;
        if(guiaHerramientaGUI==null)
            guiaHerramientaGUI=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=13,richText=true};
        float ancho=Mathf.Min(505,Screen.width-32), alto=79;
        float y=Screen.height-(Screen.width<700&&!minimapaOculto?214:98);
        var rect=new Rect((Screen.width-ancho)*.5f,y,ancho,alto);
        RectColor(rect,new Color(.03f,.09f,.11f,.91f));
        RectColor(new Rect(rect.x,rect.y,rect.width,2),objetivoValido?GuiaValida:Cian*.67f);
        string herramienta=habitat.LlevaAnimal?"TRASLADO":herramientaActiva==Herramienta.Agua?"MANGUERA":"PALA";
        string principal=habitat.LlevaAnimal?"Dirígete a la zona segura":estadoHerramienta;
        GUI.Label(new Rect(rect.x,rect.y+3,ancho,23),$"<b>{herramienta}</b> · {principal}",guiaHerramientaGUI);
        GUI.Label(new Rect(rect.x,rect.y+25,ancho,21),$"<color=#B4FFD6>Q Rescate</color> · {estadoRescate}",guiaHerramientaGUI);
        GUI.Label(new Rect(rect.x,rect.y+48,ancho,23),"1 Manguera   2 Pala   Clic sostenido   E Finalizar",guiaHerramientaGUI);
        if(progresoZanja>0&&!habitat.LlevaAnimal)RectColor(new Rect(rect.x,rect.yMax-3,ancho*Mathf.Clamp01(progresoZanja/TiempoCavar),3),GuiaValida);
        Vector2 centro=new Vector2(Screen.width*.5f,Screen.height*.5f);
        Color cruz=objetivoValido&&!habitat.LlevaAnimal?GuiaValida:Color.white;
        RectColor(new Rect(centro.x-6,centro.y-1,12,2),cruz);
        RectColor(new Rect(centro.x-1,centro.y-6,2,12),cruz);
    }

    void DibujarInforme()
    {
        var r=informeEjercicio;
        RectColor(new Rect(0,0,Screen.width,Screen.height),new Color(.012f,.036f,.048f,.77f));
        float ancho=Mathf.Min(590,Screen.width-28),alto=Mathf.Min(423,Screen.height-26);
        var rect=new Rect((Screen.width-ancho)*.5f,(Screen.height-alto)*.5f,ancho,alto);
        RectColor(rect,new Color(.022f,.075f,.098f,.99f));
        RectColor(new Rect(rect.x,rect.y,ancho,3),Cian);
        GUILayout.BeginArea(new Rect(rect.x+18,rect.y+14,ancho-36,alto-26));
        Etiqueta("REPORTE DEL EJERCICIO",12,Cian,true);
        Etiqueta($"{r.Nota} / 100  ·  {r.Estado}",24,Color.white,true);
        Etiqueta($"{r.Zona}  ·  {r.Tiempo}",13,new Color(.68f,.81f,.86f));
        GUILayout.Space(8);
        Etiqueta($"Control del fuego  ·  {r.Control}/{r.MaxControl}",16,Cian,true);
        Etiqueta($"Sectores apagados por ti  {r.Apagadas} de {r.Afectadas} alcanzados · Activos  {r.Activas}",14,Color.white);
        Etiqueta($"Uso del agua  ·  {r.Agua}/{r.MaxAgua}",16,Cian,true);
        Etiqueta($"{r.Litros:F1} L usados · {r.Precision:P0} aplicado directamente a llamas",14,Color.white);
        Etiqueta($"Zanjas  ·  {r.Zanjas}/{r.MaxZanjas}",16,Cian,true);
        Etiqueta($"{r.Tramos} tramos · {r.Conectados*PropagacionFC.Paso:F0} m conectados · {r.ConEfecto} frenaron el avance",14,Color.white);
        if(r.Animales>0)
        {
            Etiqueta($"Rescate animal  ·  {r.Rescate}/25",16,Cian,true);
            Etiqueta($"{r.Rescatados} de {r.Animales} a salvo · {r.TrasladosSeguros} traslados sin exposición al frente",14,Color.white);
        }
        GUILayout.FlexibleSpace();
        GUILayout.BeginHorizontal();
        bool repetir=Boton("Repetir",!varianteTrasInforme);
        bool variante=Boton("Otra variante",varianteTrasInforme);
        bool salir=Boton("Volver al atlas");
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        if(repetir||variante)RepetirEjercicio(variante);
        else if(salir)Salir();
    }

    void MostrarInformeVR()
    {
        if(!panelInformeVR)
        {
            panelInformeVR=Nodo("Reporte del ejercicio RV",transform);
            PiezaEquipo(panelInformeVR,PrimitiveType.Cube,Vector3.zero,new Vector3(1.17f,.83f,.028f),Quaternion.identity,sala.Tinta("1A303B"));
            PiezaEquipo(panelInformeVR,PrimitiveType.Cube,new Vector3(0,.405f,-.019f),new Vector3(1.17f,.023f,.019f),Quaternion.identity,sala.Tinta("62BAB0"));
            tituloInformeVR=TextoFichaVR("",new Vector3(0,.284f,-.030f),.0148f);
            datosInformeVR=TextoFichaVR("",new Vector3(0,-.019f,-.029f),.0109f);
            pieInformeVR=TextoFichaVR("Gatillo derecho · repetir   /   X · atlas",new Vector3(0,-.345f,-.029f),.0108f);
            foreach(var texto in new[]{tituloInformeVR,datosInformeVR,pieInformeVR})
                texto.transform.SetParent(panelInformeVR,false);
            panelInformeVR.gameObject.SetActive(false);
        }
        if(panelInformeVR.gameObject.activeSelf)return;
        var vista=sala.vista.transform;
        panelInformeVR.SetPositionAndRotation(vista.position+vista.forward*1.42f-vista.up*.09f,vista.rotation);
        var r=informeEjercicio;
        tituloInformeVR.text=$"REPORTE DEL EJERCICIO\n{r.Nota} / 100  ·  {r.Estado}";
        datosInformeVR.text=$"Tiempo {r.Tiempo}\nControl {r.Control}/{r.MaxControl} · Apagados {r.Apagadas} · Activos {r.Activas}\n"
            +$"Agua {r.Agua}/{r.MaxAgua} · {r.Litros:F1} L · {r.Precision:P0} a las llamas\n"
            +$"Zanjas {r.Zanjas}/{r.MaxZanjas} · {r.Tramos} tramos · {r.ConEfecto} eficaces\n{r.Conectados*PropagacionFC.Paso:F0} m de línea conectada";
        if(r.Animales>0)
            datosInformeVR.text+=$"\nRescate {r.Rescate}/25 · {r.Rescatados}/{r.Animales} a salvo\n{r.TrasladosSeguros} traslados sin exposición";
        panelInformeVR.gameObject.SetActive(true);
    }
}

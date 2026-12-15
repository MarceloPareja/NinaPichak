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

    void IniciarEjercicio()
    {
        OcultarBrazosRescate();
        registroEjercicio=new RegistroEjercicioFC();
        informeEjercicio=null;
        tiempoSinFuego=0;varianteTrasInforme=false;
        previoRescateVR=false;estadoRescate="";
        if(panelInformeVR)panelInformeVR.gameObject.SetActive(false);
        IniciarHerramientas();
        IniciarCondiciones();
        IniciarInterfazOperativa();
    }

    void ActualizarEjercicio(float delta)
    {
        if(!habitat||informeEjercicio!=null)return;
        registroEjercicio.Avanzar(delta);
        if(misionGuiada!=null)
        {
            ActualizarMisionGuiada();
            return;
        }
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
        informeMision=misionGuiada==null?null:
            new ResultadoMisionGuiadaFC(misionGuiada,EtiquetaRegion(habitat.region),informeEjercicio,retiradaMedica,habitat.SolicitudAerea,tieneMascara);
        scrollInforme=Vector2.zero;
        OcultarHerramientas();
        OcultarInterfazOperativa();
        OcultarBrazosRescate();
        OcultarGuiaMision();
        if(planoVR)planoVR.SetActive(false);
        Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }

    void DespedirEjercicio()
    {
        OcultarHerramientas();
        OcultarInterfazOperativa();
        OcultarBrazosRescate();
        PrepararMisionGuiada(false);
        informeEjercicio=null;registroEjercicio=null;
        if(panelInformeVR)panelInformeVR.gameObject.SetActive(false);
    }

    void RepetirEjercicio(bool variante)
    {
        if(!habitat||relieveDelTerreno==null)return;
        if(misionGuiada!=null)
        {
            varianteTerreno=0;
            ConstruirEscenario(habitat.region,null,relieveDelTerreno,true);
            return;
        }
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

    Vector2 scrollInforme;
    void DibujarInforme()
    {
        if(informeMision!=null){DibujarInformeMision();return;}
        var r=informeEjercicio;
        RectColor(new Rect(0,0,Screen.width,Screen.height),new Color(.012f,.036f,.048f,.77f));
        float ancho=Mathf.Min(EscalaContenedorUI(645f),Screen.width-28);
        float alto=Mathf.Min(EscalaContenedorUI(481f),Screen.height-26);
        var rect=new Rect((Screen.width-ancho)*.5f,(Screen.height-alto)*.5f,ancho,alto);
        RectColor(rect,new Color(.022f,.075f,.098f,.99f));
        RectColor(new Rect(rect.x,rect.y,ancho,3),Cian);
        GUILayout.BeginArea(new Rect(rect.x+18,rect.y+14,ancho-36,alto-26));
        scrollInforme=GUILayout.BeginScrollView(scrollInforme);
        int talla=TallaCuerpoUI(15);
        int tallaSub=TallaCuerpoUI(16);
        Etiqueta("REPORTE DEL EJERCICIO",talla,Cian,true);
        Etiqueta($"{r.Nota} / 100  ·  {r.Estado}",TallaTituloUI(24),Color.white,true);
        Etiqueta($"{r.Zona}  ·  {r.Tiempo}",talla,TextoSuave);
        GUILayout.Space(8);
        Etiqueta($"Control del fuego  ·  {r.Control}/{r.MaxControl}",tallaSub,Cian,true);
        Etiqueta($"Sectores apagados por ti  {r.Apagadas} de {r.Afectadas} alcanzados · Activos  {r.Activas}",talla,Color.white);
        Etiqueta($"Uso del agua  ·  {r.Agua}/{r.MaxAgua}",tallaSub,Cian,true);
        Etiqueta($"{r.Litros:F1} L usados · {r.Precision:P0} aplicado directamente a llamas",talla,Color.white);
        Etiqueta($"Zanjas  ·  {r.Zanjas}/{r.MaxZanjas}",tallaSub,Cian,true);
        Etiqueta($"{r.Tramos} tramos · {r.Conectados*PropagacionFC.Paso:F0} m conectados · {r.ConEfecto} frenaron el avance",talla,Color.white);
        if(r.Animales>0)
        {
            Etiqueta($"Rescate animal  ·  {r.Rescate}/25",tallaSub,Cian,true);
            Etiqueta($"{r.Rescatados} de {r.Animales} a salvo · {r.TrasladosSeguros} traslados sin exposición al frente",talla,Color.white);
        }
        GUILayout.Space(7);
        Etiqueta(retiradaMedica?"Retirada por exposición":"Estado del personaje",tallaSub,retiradaMedica?AlertaOperacion:Cian,true);
        Etiqueta($"Salud {salud:F0} % · Oxígeno {oxigeno:F0} % · Hidratación {hidratacion:F0} % · Quemaduras {quemaduras:F0} %",talla,Color.white);
        Etiqueta($"Apoyo aéreo · {habitat.DescargasAereas} descargas completadas",talla,Color.white);
        GUILayout.FlexibleSpace();
        GUILayout.BeginHorizontal();
        bool repetir=BotonOperativo("Repetir",!varianteTrasInforme);
        bool variante=BotonOperativo("Otra variante",varianteTrasInforme);
        bool salir=BotonOperativo("Volver al atlas");
        GUILayout.EndHorizontal();
        GUILayout.EndScrollView();
        GUILayout.EndArea();
        if(repetir||variante)RepetirEjercicio(variante);
        else if(salir)Salir();
    }

    void MostrarInformeVR()
    {
        if(!panelInformeVR)
        {
            panelInformeVR=Nodo("Reporte del ejercicio RV",transform);
            PiezaEquipo(panelInformeVR,PrimitiveType.Cube,Vector3.zero,new Vector3(1.26f,.90f,.028f),Quaternion.identity,sala.Tinta("1A303B"));
            PiezaEquipo(panelInformeVR,PrimitiveType.Cube,new Vector3(0,.439f,-.019f),new Vector3(1.26f,.025f,.019f),Quaternion.identity,sala.Tinta("62BAB0"));
            tituloInformeVR=TextoFichaVR("",new Vector3(0,.305f,-.030f),.0160f);
            datosInformeVR=TextoFichaVR("",new Vector3(0,-.019f,-.029f),.0118f);
            pieInformeVR=TextoFichaVR("Gatillo derecho · repetir   /   X · atlas",new Vector3(0,-.375f,-.029f),.0116f);
            foreach(var texto in new[]{tituloInformeVR,datosInformeVR,pieInformeVR})
                texto.transform.SetParent(panelInformeVR,false);
            panelInformeVR.gameObject.SetActive(false);
        }
        ActualizarTamanoInformeVR();
        if(panelInformeVR.gameObject.activeSelf)return;
        var vista=sala.vista.transform;
        panelInformeVR.SetPositionAndRotation(vista.position+vista.forward*1.42f-vista.up*.09f,vista.rotation);
        var r=informeEjercicio;
        if(informeMision!=null)
        {
            MostrarInformeMisionVR(r);
            panelInformeVR.gameObject.SetActive(true);
            return;
        }
        MostrarDetalleMisionVR(false);
        tituloInformeVR.transform.localPosition=new Vector3(0,.305f,-.030f);
        tituloInformeVR.characterSize=.0160f;
        datosInformeVR.transform.localPosition=new Vector3(0,-.019f,-.029f);
        datosInformeVR.characterSize=.0118f;
        tituloInformeVR.text=$"REPORTE DEL EJERCICIO\n{r.Nota} / 100  ·  {r.Estado}";
        datosInformeVR.text=$"Tiempo {r.Tiempo}\nControl {r.Control}/{r.MaxControl} · Apagados {r.Apagadas} · Activos {r.Activas}\n"
            +$"Agua {r.Agua}/{r.MaxAgua} · {r.Litros:F1} L · {r.Precision:P0} a las llamas\n"
            +$"Zanjas {r.Zanjas}/{r.MaxZanjas} · {r.Tramos} tramos · {r.ConEfecto} eficaces\n{r.Conectados*PropagacionFC.Paso:F0} m de línea conectada";
        if(r.Animales>0)
            datosInformeVR.text+=$"\nRescate {r.Rescate}/25 · {r.Rescatados}/{r.Animales} a salvo\n{r.TrasladosSeguros} traslados sin exposición";
        datosInformeVR.text+=$"\nSalud {salud:F0}% · Quemaduras {quemaduras:F0}% · {habitat.DescargasAereas} descargas";
        panelInformeVR.gameObject.SetActive(true);
    }

    void ActualizarTamanoInformeVR()
    {
        if(panelInformeVR)panelInformeVR.localScale=Vector3.one*(letrasGrandes?1.22f:1.12f);
    }
}

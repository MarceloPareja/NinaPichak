using System;
using UnityEngine;

public partial class GuardiaFC
{
    Transform fichaVR;
    TextMesh textoFichaVR;
    TextMesh accesoFichaVR;
    GameObject botonExplorarFichaVR;
    Vector2 scrollFicha;

    int NivelSeleccionado => seleccion != null ? Array.IndexOf(ids, seleccion.region_id) : -1;

    void EntrarDesdeFicha()
    {
        int nivel = NivelSeleccionado;
        if (nivel > 0) AbrirTerreno(nivel, false, seleccion);
    }

    void CerrarFicha()
    {
        if (marcaActiva) IluminarBaliza(marcaActiva,marcas[marcaActiva],false);
        seleccion = null;
        marcaActiva = null;
        detalle = "";
        sala.lectura.text = nombres[region] + (riesgo ? "   /   PREDICCIÓN" : "   /   DETECCIONES");
        ActualizarFichaVR();
    }

    Rect RectFicha
    {
        get
        {
            float ancho = AnchoPanel;
            float baseAlto = seleccion != null ? 278f : 187f;
            float altoObjetivo = EscalaContenedorUI(baseAlto);
            var barra = BarraAtlasPC;
            float x = Screen.width - ancho - 16;
            float maxAlto = barra.xMax > x - 12 ? barra.y - 26 : Screen.height - 36;
            return new Rect(x, 18, ancho, Mathf.Clamp(altoObjetivo, 180f, maxAlto));
        }
    }

    bool SobrePanel(Vector2 posicion)
    {
        var punto = new Vector2(posicion.x, Screen.height - posicion.y);
        return MarcoAtlasPC.Contains(punto)||BarraAtlasPC.Contains(punto)||
            (AbrirInspectorAtlas&&RectFicha.Contains(punto));
    }

    void DibujarFicha()
    {
        if(!AbrirInspectorAtlas)return;
        Rect exterior = RectFicha;
        RectColor(exterior,FondoAtlas);
        RectColor(new Rect(exterior.x, exterior.y, exterior.width, 3), Cian);
        float anchoSalir = EscalaContenedorUI(45f), altoSalir = EscalaContenedorUI(30f);
        var salir=new Rect(exterior.xMax-anchoSalir-10,exterior.y+8,anchoSalir,altoSalir);
        RectColor(salir,new Color(.15f,.24f,.30f));
        if(GUI.Button(salir,GUIContent.none,GUIStyle.none)){CerrarFicha();return;}
        EscribirOperacion(salir,"×",TallaTituloUI(21),Color.white,true,true);
        float altoCabecera = Mathf.Max(altoSalir + 10, EscalaContenedorUI(32f));
        EscribirOperacion(new Rect(exterior.x+14,exterior.y+9,exterior.width-anchoSalir-30,altoCabecera-6),
            seleccion!=null?"DETECCIÓN TÉRMICA":"RIESGO ESTIMADO",TallaLeyendaUI(13),Cian,true);
        GUILayout.BeginArea(new Rect(exterior.x+12,exterior.y+altoCabecera+4,exterior.width-24,exterior.height-altoCabecera-14));
        scrollFicha = GUILayout.BeginScrollView(scrollFicha);
        if(seleccion!=null)
        {
            Etiqueta(seleccion.province,TallaTituloUI(23),Color.white,true);
            Etiqueta($"{seleccion.sensor} · {seleccion.acq_date} · {seleccion.acq_time_local} local",TallaCuerpoUI(14),TextoSuave);
            Etiqueta("Confianza "+ConfianzaAtlas(seleccion.confidence_level),TallaCuerpoUI(14),Color.white);
            Etiqueta($"{seleccion.latitude:F3}°, {seleccion.longitude:F3}°",TallaLeyendaUI(13),TextoSuave);
            if(marcaActiva&&grupos[marcaActiva].Count>1)
                Etiqueta($"{grupos[marcaActiva].Count} detecciones agrupadas · pulsa la baliza para alternar",TallaLeyendaUI(13),TextoSuave);
        }
        else Etiqueta(detalle,TallaCuerpoUI(15),Color.white);
        int nivel = NivelSeleccionado;
        if (nivel > 0)
        {
            GUILayout.FlexibleSpace();
            if (BotonOperativo("Explorar el terreno",true)) EntrarDesdeFicha();
        }
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    static string ConfianzaAtlas(string valor)
    {
        switch(valor?.ToLowerInvariant())
        {
            case "h":case "high":return "alta";
            case "l":case "low":return "baja";
            case "n":case "nominal":return "nominal";
            default:return string.IsNullOrEmpty(valor)?"sin dato":valor;
        }
    }

    void CrearFichaVR()
    {
        fichaVR = Nodo("Ficha del foco", mandos);
        fichaVR.localPosition = new Vector3(2.20f, 2.10f, -1.43f);
        var fondo = CajaFichaVR("Fondo", Vector3.zero, new Vector3(1.16f, .55f, .045f), "162831");
        fondo.GetComponent<Collider>().enabled = false;
        textoFichaVR = TextoFichaVR("", new Vector3(0, .095f, -.031f), .0152f);
        botonExplorarFichaVR=CajaFichaVR("Orden_FOCO", new Vector3(-.11f, -.175f, -.032f), new Vector3(.86f, .12f, .04f), "236B63");
        accesoFichaVR = TextoFichaVR("", new Vector3(-.11f, -.175f, -.055f), .0162f);
        CajaFichaVR("Orden_CERRAR", new Vector3(.445f, -.175f, -.032f), new Vector3(.20f, .12f, .04f), "384B54");
        TextoFichaVR("×", new Vector3(.445f, -.175f, -.055f), .0205f);
        fichaVR.gameObject.SetActive(false);
    }

    GameObject CajaFichaVR(string nombre, Vector3 posicion, Vector3 tamano, string color)
    {
        var objeto = GameObject.CreatePrimitive(PrimitiveType.Cube);
        objeto.name = nombre;
        objeto.transform.SetParent(fichaVR, false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = tamano;
        objeto.GetComponent<Renderer>().sharedMaterial = sala.Tinta(color);
        return objeto;
    }

    TextMesh TextoFichaVR(string texto, Vector3 posicion, float tamano)
    {
        var nodo = Nodo("Texto de ficha", fichaVR);
        nodo.localPosition = posicion;
        var malla = nodo.gameObject.AddComponent<TextMesh>();
        malla.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        malla.GetComponent<Renderer>().sharedMaterial = malla.font.material;
        malla.anchor = TextAnchor.MiddleCenter;
        malla.alignment = TextAlignment.Center;
        malla.fontSize = 48;
        malla.characterSize = tamano;
        malla.color = Cian;
        malla.text = texto;
        return malla;
    }

    void ActualizarFichaVR()
    {
        if (!fichaVR) return;
        bool mostrar=AbrirInspectorAtlas&&!habitat;
        fichaVR.gameObject.SetActive(mostrar);
        if (!mostrar) return;
        fichaVR.localScale = Vector3.one * (letrasGrandes ? 1.26f : 1.13f);
        botonExplorarFichaVR.SetActive(seleccion!=null);
        accesoFichaVR.gameObject.SetActive(seleccion!=null);
        if(seleccion!=null)
        {
            textoFichaVR.text=seleccion.province+"\n"+seleccion.sensor+" · "+seleccion.acq_date;
            accesoFichaVR.text=NivelSeleccionado>0?"Explorar este foco":"Nivel no disponible";
        }
        else textoFichaVR.text=detalle;
    }
}



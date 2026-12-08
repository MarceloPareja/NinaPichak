using System;
using UnityEngine;

public partial class GuardiaFC
{
    Transform fichaVR;
    TextMesh textoFichaVR;
    TextMesh accesoFichaVR;

    int NivelSeleccionado => seleccion != null ? Array.IndexOf(ids, seleccion.region_id) : -1;

    void EntrarDesdeFicha()
    {
        int nivel = NivelSeleccionado;
        if (nivel > 0) AbrirTerreno(nivel, false, seleccion);
    }

    void CerrarFicha()
    {
        if (marcaActiva) marcaActiva.GetComponent<Renderer>().sharedMaterial = sala.punto;
        seleccion = null;
        marcaActiva = null;
        detalle = "";
        sala.lectura.text = nombres[region] + (riesgo ? "   /   PREDICCIÓN" : "   /   DETECCIONES");
        ActualizarFichaVR();
    }

    Rect RectFicha => new Rect(Screen.width - AnchoPanel - 12, Screen.height - 210, AnchoPanel, 194);
    Rect RectControles => new Rect(12, 12, AnchoPanel, Screen.height - 24);

    bool SobrePanel(Vector2 posicion)
    {
        var punto = new Vector2(posicion.x, Screen.height - posicion.y);
        return (consultaAbierta ? RectControles.Contains(punto) : RectAcceso.Contains(punto)) || (seleccion != null && RectFicha.Contains(punto));
    }

    void DibujarFicha()
    {
        if (seleccion == null) return;
        Rect exterior = RectFicha;
        RectColor(exterior, new Color(.017f, .067f, .087f, .98f));
        RectColor(new Rect(exterior.x, exterior.y, exterior.width, 3), Cian);
        GUILayout.BeginArea(new Rect(exterior.x + 12, exterior.y + 10, exterior.width - 24, exterior.height - 20));
        GUILayout.BeginHorizontal();
        Etiqueta("FOCO DE CALOR", 11, Cian, true);
        GUILayout.FlexibleSpace();
        if (Boton("Cerrar"))
        {
            CerrarFicha();
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
            return;
        }
        GUILayout.EndHorizontal();
        Etiqueta(detalle, 13, Color.white);
        int nivel = NivelSeleccionado;
        if (nivel > 0)
        {
            GUILayout.FlexibleSpace();
            if (Boton("Explorar este foco · " + nombres[nivel], true)) EntrarDesdeFicha();
        }
        GUILayout.EndArea();
    }

    void CrearFichaVR()
    {
        fichaVR = Nodo("Ficha del foco", mandos);
        fichaVR.localPosition = new Vector3(-1.9f, 2.93f, -.92f);
        var fondo = CajaFichaVR("Fondo", Vector3.zero, new Vector3(1.12f, .52f, .045f), "162831");
        fondo.GetComponent<Collider>().enabled = false;
        textoFichaVR = TextoFichaVR("", new Vector3(0, .09f, -.031f), .014f);
        CajaFichaVR("Orden_FOCO", new Vector3(-.11f, -.169f, -.032f), new Vector3(.84f, .11f, .04f), "236B63");
        accesoFichaVR = TextoFichaVR("", new Vector3(-.11f, -.169f, -.055f), .015f);
        CajaFichaVR("Orden_CERRAR", new Vector3(.438f, -.169f, -.032f), new Vector3(.19f, .11f, .04f), "384B54");
        TextoFichaVR("×", new Vector3(.438f, -.169f, -.055f), .019f);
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
        bool mostrar = seleccion != null && !habitat;
        fichaVR.gameObject.SetActive(mostrar);
        if (!mostrar) return;
        int nivel = NivelSeleccionado;
        textoFichaVR.text = seleccion.province + "\n" + seleccion.sensor + " · " + seleccion.acq_date;
        accesoFichaVR.text = nivel > 0 ? "Explorar este foco" : "Nivel no disponible";
    }
}



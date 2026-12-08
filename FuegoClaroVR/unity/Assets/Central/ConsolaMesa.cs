using UnityEngine;

public partial class GuardiaFC
{
    bool consultaAbierta;
    bool infoEraVisible;
    bool nieblaSala;
    Color colorNieblaSala;
    FogMode modoNieblaSala;
    float inicioNieblaSala, finNieblaSala;

    void PrepararConsola()
    {
        foreach (Transform item in transform)
        {
            if (item.name.StartsWith("Orden_") || item.name == "Rotulo TODOS" ||
                item.name == "Rotulo VIIRS" || item.name == "Rotulo MODIS" || item.name == "Rotulo ACTUALIZAR")
                item.gameObject.SetActive(false);
        }
        var tecla = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tecla.name = "Orden_CONSULTA";
        tecla.transform.SetParent(transform, false);
        tecla.transform.localPosition = new Vector3(-1.6f, 1.09f, -.42f);
        tecla.transform.localRotation = Quaternion.Euler(27, 0, 0);
        tecla.transform.localScale = new Vector3(1.38f, .30f, .13f);
        tecla.GetComponent<Renderer>().sharedMaterial = sala.Tinta("176961");

        var rotulo = new GameObject("Rótulo de consulta").AddComponent<TextMesh>();
        rotulo.transform.SetParent(transform, false);
        rotulo.transform.SetPositionAndRotation(tecla.transform.position - tecla.transform.forward * .067f, tecla.transform.rotation);
        rotulo.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        rotulo.GetComponent<Renderer>().sharedMaterial = rotulo.font.material;
        rotulo.fontSize = 62;
        rotulo.characterSize = .021f;
        rotulo.anchor = TextAnchor.MiddleCenter;
        rotulo.color = Cian;
        rotulo.text = "CONSULTAR DATOS";
        MostrarConsulta(false);
    }

    void MostrarConsulta(bool abrir)
    {
        consultaAbierta = abrir;
        sala.fuente.gameObject.SetActive(abrir);
        sala.lectura.gameObject.SetActive(abrir);
        if (abrir) scroll = Vector2.zero;
    }

    Rect RectAcceso => new Rect(14, Screen.height - 50, 166, 36);

    void PrepararRecorrido(int nivel)
    {
        cieloSala = RenderSettings.skybox;
        despejeSala = sala.vista.clearFlags;
        AplicarCielo(nivel);
        infoEraVisible = consultaAbierta;
        MostrarConsulta(false);
        nieblaSala = RenderSettings.fog;
        colorNieblaSala = RenderSettings.fogColor;
        modoNieblaSala = RenderSettings.fogMode;
        inicioNieblaSala = RenderSettings.fogStartDistance;
        finNieblaSala = RenderSettings.fogEndDistance;
        if (mapaMat) mapaMat.DisableKeyword("NIEBLA_TERRENO");
        if (biomaMat) biomaMat.EnableKeyword("NIEBLA_TERRENO");
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(.62f, .77f, .82f);
        RenderSettings.fogStartDistance = 108;
        RenderSettings.fogEndDistance = 440;
    }

    void RestaurarSala()
    {
        OcultarAmbiente();
        RenderSettings.skybox = cieloSala;
        sala.vista.clearFlags = despejeSala;
        RenderSettings.fog = nieblaSala;
        RenderSettings.fogColor = colorNieblaSala;
        RenderSettings.fogMode = modoNieblaSala;
        RenderSettings.fogStartDistance = inicioNieblaSala;
        RenderSettings.fogEndDistance = finNieblaSala;
        MostrarConsulta(infoEraVisible);
    }
}




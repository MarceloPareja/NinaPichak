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
        MostrarConsulta(false);
    }

    void MostrarConsulta(bool abrir)
    {
        consultaAbierta = abrir;
        sala.fuente.gameObject.SetActive(abrir);
        sala.lectura.gameObject.SetActive(abrir);
        if (abrir) scroll = Vector2.zero;
    }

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




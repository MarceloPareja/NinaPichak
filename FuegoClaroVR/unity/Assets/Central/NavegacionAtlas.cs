using UnityEngine;
using UnityEngine.XR;

public partial class GuardiaFC
{
    const float AlturaMesa = 1.16f;
    const float AlturaMaximaAtlas = 4.25f;
    const float CampoBase = 56f;
    Bounds limitesAtlas;

    void RestablecerVista(float angulo = 53f)
    {
        int nivelAnterior=NivelAgrupacion;
        zoom = 1;
        azimut = 0;
        inclinacion = angulo;
        pan = Vector3.zero;
        Transformar();
        if(!riesgo&&nivelAnterior!=NivelAgrupacion)Puntos(true);
    }

    void Transformar()
    {
        Quaternion rotacion = Quaternion.Euler(-inclinacion, azimut, 0);
        Vector3 e = limitesAtlas.extents;
        float semialtura = Mathf.Abs((rotacion * Vector3.right).y) * e.x
            + Mathf.Abs((rotacion * Vector3.up).y) * (e.y + .075f / escala)
            + Mathf.Abs((rotacion * Vector3.forward).y) * e.z;
        float maximo = (AlturaMaximaAtlas - AlturaMesa) * .5f / Mathf.Max(semialtura, .01f);
        // El visor puede agrandar el objeto, así que también reservamos espacio frente a los muros.
        Vector3 margen = e + Vector3.one * (.075f / escala);
        Vector3 derecha = rotacion * Vector3.right, arriba = rotacion * Vector3.up, frente = rotacion * Vector3.forward;
        float ancho = Vector3.Dot(new Vector3(Mathf.Abs(derecha.x), Mathf.Abs(arriba.x), Mathf.Abs(frente.x)), margen);
        float fondo = Vector3.Dot(new Vector3(Mathf.Abs(derecha.z), Mathf.Abs(arriba.z), Mathf.Abs(frente.z)), margen);
        maximo = Mathf.Min(maximo, 4.8f / Mathf.Max(ancho, .01f), 4.2f / Mathf.Max(fondo, .01f));
        bool vr = XRSettings.isDeviceActive;
        float escalaFisica = Mathf.Min(escala * (vr ? zoom : 1), maximo);
        float radio = semialtura * escalaFisica;
        float altura = Mathf.Clamp(2.42f, AlturaMesa + radio, AlturaMaximaAtlas - radio);
        pivot.localPosition = new Vector3(.42f, altura, -.08f);
        pivot.localRotation = rotacion;
        pivot.localScale = Vector3.one * escalaFisica;
        contenido.localPosition = -centro;
        AplicarCamaraAtlas();
    }

    void AplicarCamaraAtlas()
    {
        if (XRSettings.isDeviceActive || libre || habitat) return;
        sala.vista.transform.localPosition = new Vector3(-.22f, 2.38f, 0) + pan;
        sala.vista.fieldOfView = 2 * Mathf.Atan(Mathf.Tan(CampoBase * Mathf.Deg2Rad / 2) / zoom) * Mathf.Rad2Deg;
    }

    void Zoom(float factor)
    {
        int nivelAnterior=NivelAgrupacion;
        zoom = Mathf.Clamp(zoom * factor, .65f, 3.4f);
        Transformar();
        if(!riesgo&&nivelAnterior!=NivelAgrupacion)Puntos(true);
    }
}


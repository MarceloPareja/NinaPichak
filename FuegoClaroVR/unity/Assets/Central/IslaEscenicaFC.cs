using UnityEngine;

public partial class PaisajeFC
{
    float CostaIsla(float x, float z)
    {
        var p = new Vector2(x + 7 * Mathf.Sin(faseAgua), z - 6);
        float aspecto=entradaPorFoco?Mathf.Lerp(1.05f,1.57f,rasgo):1.19f;
        var ejes = new Vector2(Vector2.Dot(p, valleNorte), Vector2.Dot(p, new Vector2(-valleNorte.y, valleNorte.x)) * aspecto);
        float angulo = Mathf.Atan2(ejes.y, ejes.x);
        float borde = 169 + 15 * Mathf.Sin(2 * angulo + faseAgua) + 13 * Mathf.Cos(3 * angulo - .68f)
            + 8 * Mathf.Sin(5 * angulo - faseAgua * .6f);
        if(entradaPorFoco)
        {
            borde=Mathf.Min(184,borde-(formaDelPaisaje==2?12:6)
                +Mathf.Lerp(7,22,rasgo)*Mathf.Cos((formaDelPaisaje==0?2:formaDelPaisaje==1?3:1)*angulo+faseAgua));
        }
        return borde - ejes.magnitude;
    }

    float PerfilIsla(float x, float z, float dem)
    {
        float costa = CostaIsla(x, z);
        float playa = Mathf.Clamp(costa * .17f, -4.5f, 6f);
        float relieve = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(9, 56, costa));
        float loma = Mathf.PerlinNoise(ox + x / 76, oz + z / 76);
        float interior = 3.2f + Mathf.Max(0, dem) * .53f + loma * 9f;
        float suelo = Mathf.Lerp(playa, interior, relieve);

        // Dos islotes bajos prolongan la silueta del archipiélago fuera de la zona jugable.
        var a = valleNorte * 244;
        var b = new Vector2(-valleNorte.y, valleNorte.x) * -239 - valleNorte * 27;
        return Mathf.Max(suelo, Mathf.Max(PerfilIslote(x, z, a, 24), PerfilIslote(x, z, b, 17)));
    }

    static float PerfilIslote(float x, float z, Vector2 centro, float radio)
    {
        float dx = (x - centro.x) * .84f, dz = z - centro.y;
        float borde = radio - Mathf.Sqrt(dx * dx + dz * dz);
        return Mathf.Clamp(borde * .24f, -4.5f, 6.5f);
    }
}

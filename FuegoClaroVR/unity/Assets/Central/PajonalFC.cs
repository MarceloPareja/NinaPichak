using UnityEngine;

public partial class PaisajeFC
{
    void Mata(Vector3 pie, float alto, int hojas)
    {
        Color sombra = new Color(.15f,.22f,.06f);
        Color oliva = new Color(.39f,.48f,.15f);
        Color dorado = new Color(.72f,.53f,.21f);
        float giro = R(0, 6.28f);
        for (int i = 0; i < hojas; i++)
        {
            float a = giro + i * 2.4f;
            var rumbo = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 lado = Vector3.Cross(Vector3.up, rumbo);
            float h = alto * R(.52f,1.22f);
            var baseHoja = pie + rumbo * (alto * R(.06f,.28f));
            var centro = baseHoja + Vector3.up * (.68f * h) + rumbo * (.24f * h);
            var punta = baseHoja + Vector3.up * (.79f * h) + rumbo * (.75f * h);
            float ancho = h * R(.040f,.075f);
            var izq = centro - lado * ancho;
            var der = centro + lado * ancho;
            Color color = Color.Lerp(oliva, dorado, R(0,1) * R(0,1));
            Tri(baseHoja, izq, der, Color.Lerp(sombra,color,.53f), new Vector3(0,.42f,.42f));
            Tri(baseHoja, der, izq, Color.Lerp(sombra,color,.44f), new Vector3(0,.42f,.42f));
            Tri(izq, punta, der, color, new Vector3(.42f,1,.42f));
            Tri(der, punta, izq, color * .86f, new Vector3(.42f,1,.42f));
        }
    }

    void PajonalCercano()
    {
        if (region != 2) return;
        for (int grupo = 0; grupo < 38; grupo++)
        {
            var eje=(puntoBarrio-Inicio).normalized;
            var borde=new Vector2(eje.y,-eje.x);
            var centro=Senda(.12f+grupo*.020f)+borde*(grupo%2==0?1:-1)*R(2.5f,11f);
            for (int i = 0; i < 3; i++)
            {
                float px=centro.x+R(-1.1f,1.1f), pz=centro.y+R(-1.2f,1.2f);
                if (!LugarParaPlanta(new Vector2(px,pz),out Vector3 pie)) continue;
                Mata(pie, R(.53f, 1.09f), 11);
            }
        }
    }
}




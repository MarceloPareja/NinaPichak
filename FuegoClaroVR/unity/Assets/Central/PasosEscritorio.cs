using UnityEngine;

public partial class GuardiaFC
{
    float fasePasos;
    float intensidadPasos;

    void CamaraEscritorio(Vector3 desplazamiento, Vector2 direccion, bool correr)
    {
        if(movimientoReducido)
        {
            intensidadPasos=0;
            sala.vista.transform.localPosition=new Vector3(0,1.72f,0);
            sala.vista.transform.localRotation=Quaternion.Euler(pitch,0,0);
            return;
        }
        bool caminando = desplazamiento.sqrMagnitude > .000001f;
        float objetivo = caminando ? 1 : 0;
        intensidadPasos = Mathf.MoveTowards(intensidadPasos, objetivo, Time.deltaTime * 6);
        if (caminando) fasePasos += Time.deltaTime * (correr ? 12f : 8.2f);
        float lateral = Mathf.Sin(fasePasos);
        float subir = Mathf.Cos(fasePasos * 2);
        sala.vista.transform.localPosition = new Vector3(lateral * .025f * intensidadPasos,
            1.72f + subir * .024f * intensidadPasos, 0);
        sala.vista.transform.localRotation = Quaternion.Euler(pitch + subir * .27f * intensidadPasos,
            0, (lateral * .9f - direccion.x * .65f) * intensidadPasos);
    }
}

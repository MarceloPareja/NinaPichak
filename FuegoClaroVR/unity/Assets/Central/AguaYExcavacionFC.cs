using UnityEngine;

public partial class GuardiaFC
{
    void DibujarManguera()
    {
        hoseLinea.enabled=habitat.TieneBase&&tieneManguera;
        if(!hoseLinea.enabled)return;
        Vector3 tubo=habitat.transform.TransformPoint(habitat.TuboManguera);
        Vector3 punto=boquilla.position-boquilla.forward*.30f;
        Vector3 lateral=Vector3.Cross(Vector3.up,punto-tubo).normalized;
        float curva=Mathf.Min(1.55f,Vector3.Distance(tubo,punto)*.14f);
        for(int i=0;i<hoseLinea.positionCount;i++)
        {
            float t=i/(hoseLinea.positionCount-1f);
            Vector3 p=Vector3.Lerp(tubo,punto,t)+lateral*Mathf.Sin(t*Mathf.PI*2)*curva;
            var local=p-habitat.transform.position;
            float suelo=habitat.PisoCaminar(local.x,local.z)+habitat.transform.position.y;
            p.y=Mathf.Lerp(suelo+.057f,p.y,1-Mathf.SmoothStep(0,1,Mathf.Min(t,1-t)*9));
            hoseLinea.SetPosition(i,p);
        }
    }

    void DibujarGotas(Ray rayo,float delta)
    {
        int cantidad=Mathf.Clamp(Mathf.RoundToInt(delta*165),1,8);
        float alcance=(muestrasAgua-1)*.033f;
        for(int i=0;i<cantidad;i++)
        {
            // El núcleo sigue la misma parábola que las gotas de borde.
            var disp=Random.insideUnitSphere;
            gotasManguera.Emit(new ParticleSystem.EmitParams {
                position=boquilla.position+disp*.024f,velocity=rayo.direction*21+disp*.77f,
                startLifetime=Mathf.Max(.040f,alcance*Random.Range(.70f,.99f)),startSize=Random.Range(.018f,.050f)},1);
        }
        if(!choqueAgua)return;
        for(int i=0;i<cantidad;i++)
        {
            Vector3 abanico=Random.insideUnitSphere;
            abanico.y=Mathf.Abs(abanico.y)*1.5f+.20f;
            salpicaduraManguera.Emit(new ParticleSystem.EmitParams {
                position=trayectoria[muestrasAgua-1]+Vector3.up*.055f,velocity=abanico*Random.Range(1.3f,3.1f),
                startLifetime=Random.Range(.21f,.53f),startSize=Random.Range(.026f,.073f)},1);
        }
    }

    void AnimarPalada(float avance,Vector3 suelo,Vector3 frente)
    {
        float fase=avance*3;
        float golpe=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.17f,.56f,Mathf.Repeat(fase,1)));
        giroPalaVisual=Mathf.Lerp(-31,43,golpe)+Mathf.SmoothStep(0,1,Mathf.InverseLerp(.64f,1,Mathf.Repeat(fase,1)))*-51;
        modeloPala.localRotation=Quaternion.Euler(giroPalaVisual,0,Mathf.Sin(fase*6.28f)*11);
        int paladas=Mathf.FloorToInt(fase+.42f);
        if(paladas<=paladasVistas)return;
        paladasVistas=paladas;
        Vector3 lado=Vector3.Cross(Vector3.up,frente).normalized;
        for(int i=0;i<18;i++)
        {
            Vector3 dispersion=Random.insideUnitSphere;
            tierraPala.Emit(new ParticleSystem.EmitParams {
                position=suelo+Vector3.up*.07f+dispersion*.13f,
                velocity=Vector3.up*Random.Range(1.4f,3)+lado*Random.Range(1.1f,2.3f)+dispersion*.65f,
                startLifetime=Random.Range(.29f,.75f),startSize=Random.Range(.034f,.115f)},1);
        }
    }
}

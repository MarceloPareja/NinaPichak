using UnityEngine;

public partial class PaisajeFC
{
    Vector2 ElegirDesembarco(Vector2 pie,Vector2 mirada)
    {
        Vector2 preferido=pie+mirada*1.05f;
        Vector2 mejor=centroResguardo;
        float coste=float.PositiveInfinity;
        for(int i=0;i<10;i++)
        {
            float a=i*2.39996f;
            var p=preferido+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(i==0?0:.38f+i*.13f);
            p=centroResguardo+Vector2.ClampMagnitude(p-centroResguardo,radioResguardo-.70f);
            if(!TierraParaAnimal(p,PisoCaminar(p.x,p.y)))continue;
            float valor=(p-preferido).sqrMagnitude;
            foreach(var otro in animales)
                if(otro!=aCargo&&(p-otro.punto).sqrMagnitude<.88f*.88f)valor+=3.3f;
            if(valor>=coste)continue;
            coste=valor;mejor=p;
        }
        return mejor;
    }

    void EmpezarAnimacion(AnimalRescate a,TrasladoFauna clase)
    {
        var animal=a.modelo.transform;
        a.inicioTraslado=animal.position;a.giroInicial=animal.rotation;a.escalaInicial=animal.localScale.x;
        a.relojTraslado=0;a.traslado=clase;
        a.modelo.SonidoDeTraslado();
    }

    void ActualizarTraslado(AnimalRescate a,float delta,Vector2 jugador,Transform soporte,bool vr,Transform manoDeApoyo)
    {
        var animal=a.modelo.transform;
        a.relojTraslado+=delta;
        if(a.traslado==TrasladoFauna.Depositar)
        {
            float u=Mathf.Clamp01(a.relojTraslado/.66f),t=Mathf.SmoothStep(0,1,u);
            animal.SetPositionAndRotation(Vector3.Lerp(a.inicioTraslado,a.aterrizaje,t)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.105f),
                Quaternion.Slerp(a.giroInicial,a.giroAterrizaje,t));
            animal.localScale=Vector3.one*Mathf.Lerp(a.escalaInicial,1,t);
            a.cargaVisual=1-t;
            a.modelo.Pose(delta,0,false,a.cargaVisual,false);
            if(u>=1)CompletarEntrega(a);
            return;
        }

        a.punto=jugador;
        if(!EnResguardo(a.punto)&&FrenteCercano(a.punto,7f,out _))a.exposicion+=delta;
        float escala=Mathf.Clamp((vr?.56f:.52f)/Mathf.Max(.65f,a.modelo.Estatura),.44f,vr?.86f:.79f);
        float balance=0.018f*Mathf.Sin(relojFauna*5.4f);
        Vector3 giroPlano=Vector3.ProjectOnPlane(soporte.forward,Vector3.up);
        if(giroPlano.sqrMagnitude<.04f)giroPlano=Vector3.forward;
        Quaternion giro=vr?Quaternion.LookRotation(giroPlano)*Quaternion.Euler(4,65,-5):
            soporte.rotation*Quaternion.Euler(4,104,-8);
        Vector3 centro=soporte.TransformPoint(vr?new Vector3(.04f,.076f,.176f):new Vector3(-.035f,-.35f+balance,.95f));
        if(vr&&manoDeApoyo&&manoDeApoyo.gameObject.activeInHierarchy)
        {
            Vector3 apoyoEsperado=centro+giro*Vector3.forward*.23f;
            float cercania=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.11f,.41f,Vector3.Distance(manoDeApoyo.position,apoyoEsperado)));
            centro+=Vector3.ClampMagnitude(manoDeApoyo.position-apoyoEsperado,.18f)*cercania*.33f;
        }
        Vector3 carga=centro-giro*(a.modelo.CentroApoyo*escala);
        if(a.traslado==TrasladoFauna.Alzar)
        {
            float u=Mathf.Clamp01(a.relojTraslado/(vr?.58f:.70f)),t=Mathf.SmoothStep(0,1,u);
            animal.SetPositionAndRotation(Vector3.Lerp(a.inicioTraslado,carga,t)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.155f),
                Quaternion.Slerp(a.giroInicial,giro,t));
            animal.localScale=Vector3.one*Mathf.Lerp(a.escalaInicial,escala,t);
            a.cargaVisual=t;
            if(u>=1)a.traslado=TrasladoFauna.EnBrazos;
        }
        else
        {
            float ajuste=1-Mathf.Exp(-delta*(vr?34:23));
            animal.SetPositionAndRotation(Vector3.Lerp(animal.position,carga,ajuste),Quaternion.Slerp(animal.rotation,giro,ajuste));
            a.cargaVisual=1;
        }
        a.modelo.Pose(delta,0,false,a.cargaVisual,false);
    }

    void CompletarEntrega(AnimalRescate a)
    {
        Vector3 p=a.aterrizaje-transform.position;
        a.origen=a.punto=a.destino=new Vector2(p.x,p.z);
        a.rescatado=true;a.pausa=1.6f;a.alerta=0;a.reaccion=0;a.velocidad=0;a.buscarRumbo=true;
        if(a.exposicion<.65f)AnimalesSinExposicion++;
        AnimalesRescatados++;
        aCargo=null;frenteSucio=true;
    }
}

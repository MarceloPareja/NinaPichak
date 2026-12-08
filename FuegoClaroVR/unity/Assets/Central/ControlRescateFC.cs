using UnityEngine;
using UnityEngine.XR;
using XRFeatures=UnityEngine.XR.CommonUsages;

public partial class GuardiaFC
{
    bool previoRescateVR;
    string estadoRescate="";

    void ControlRescatePC(bool interactuar,float delta)
    {
        var vista=sala.vista.transform;
        var rayo=new Ray(vista.position,vista.forward);
        if(interactuar)habitat.IntentarRescate(rayo,sala.puesto.position);
        habitat.ActualizarRescate(delta,sala.puesto.position,vista,false);
        ActualizarBrazosRescate(false);
        estadoRescate=habitat.InstruccionRescate(rayo,sala.puesto.position);
    }

    void ControlRescateVR(InputDevice mano,float delta)
    {
        bool pulsado=(mano.TryGetFeatureValue(XRFeatures.triggerButton,out bool boton)&&boton)
            ||(mano.TryGetFeatureValue(XRFeatures.trigger,out float gatilloIzquierdo)&&gatilloIzquierdo>.60f);
        bool manoSeguida=manoIzquierda!=null&&manoIzquierda.raiz.gameObject.activeInHierarchy;
        var vista=sala.vista.transform;
        var soporte=manoSeguida?manoIzquierda.raiz:vista;
        AplicarRescateVR(pulsado,soporte,manoSeguida,delta);
    }

    void AplicarRescateVR(bool pulsado,Transform soporte,bool manoSeguida,float delta)
    {
        var vista=sala.vista.transform;
        var rayo=new Ray(soporte.position,soporte.forward);
        if(pulsado&&!previoRescateVR)habitat.IntentarRescate(rayo,vista.position);
        previoRescateVR=pulsado;
        habitat.ActualizarRescate(delta,vista.position,soporte,manoSeguida,manoDerecha?.raiz);
        ActualizarBrazosRescate(true);
        estadoRescate=habitat.InstruccionRescate(rayo,vista.position);
    }
}

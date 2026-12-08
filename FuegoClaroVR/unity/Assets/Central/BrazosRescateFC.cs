using UnityEngine;

public partial class GuardiaFC
{
    Transform brazosRescatePC,brazosRescateVR;
    Transform mangaPCIzq,mangaPCDer,mangaVRIzq,mangaVRDer;
    ManoGuante guanteRescatePCIzq,guanteRescatePCDer;

    Transform CrearManga(Transform padre,bool izquierda)
    {
        if(!mallaGuante)mallaGuante=CrearMallaGuante();
        var manga=Nodo(izquierda?"Manga izquierda":"Manga derecha",padre);
        var tela=sala.Tinta("58402B");
        var refuerzo=sala.Tinta("332B29");
        var reflectante=sala.Tinta("F4C26B");
        PiezaGuante(manga,"Manga acolchada",Vector3.zero,Vector3.one,tela);
        PiezaGuante(manga,"Refuerzo",new Vector3(0,0,-.18f),new Vector3(1.06f,1.06f,.45f),refuerzo);
        PiezaGuante(manga,"Cinta reflectante",new Vector3(0,0,.12f),new Vector3(1.04f,1.04f,.13f),reflectante);
        return manga;
    }

    void ActualizarBrazosRescate(bool vr)
    {
        var modelo=habitat.AnimalEnBrazos;
        if(!modelo)
        {
            OcultarBrazosRescate();
            return;
        }
        var vista=sala.vista.transform;
        var animal=modelo.transform;
        Vector3 apoyo=animal.TransformPoint(modelo.CentroApoyo);
        float avance=habitat.ApoyoEnBrazos;
        if(vr)
        {
            if(brazosRescatePC)brazosRescatePC.gameObject.SetActive(false);
            if(!brazosRescateVR)
            {
                brazosRescateVR=Nodo("Apoyo del rescate RV",sala.puesto);
                mangaVRIzq=CrearManga(brazosRescateVR,true);
                mangaVRDer=CrearManga(brazosRescateVR,false);
            }
            brazosRescateVR.gameObject.SetActive(true);
            ApoyarGuanteVR(manoIzquierda,mangaVRIzq,vista,apoyo,true,avance);
            ApoyarGuanteVR(manoDerecha,mangaVRDer,vista,apoyo,false,avance);
            return;
        }
        if(brazosRescateVR)brazosRescateVR.gameObject.SetActive(false);
        if(!brazosRescatePC)
        {
            brazosRescatePC=Nodo("Brazos de rescate PC",vista);
            mangaPCIzq=CrearManga(brazosRescatePC,true);
            mangaPCDer=CrearManga(brazosRescatePC,false);
            guanteRescatePCIzq=CrearGuante(true,brazosRescatePC,false);
            guanteRescatePCDer=CrearGuante(false,brazosRescatePC,false);
        }
        brazosRescatePC.gameObject.SetActive(true);
        float separacion=Mathf.Clamp(modelo.Estatura*.28f,.17f,.37f)*animal.localScale.x;
        PonerGuantePC(guanteRescatePCIzq,mangaPCIzq,vista,apoyo-animal.forward*separacion,true,avance);
        PonerGuantePC(guanteRescatePCDer,mangaPCDer,vista,apoyo+animal.forward*separacion,false,avance);
    }

    static void PonerGuantePC(ManoGuante guante,Transform manga,Transform vista,Vector3 apoyo,bool izquierda,float avance)
    {
        float lado=izquierda?-1:1;
        Vector3 codo=vista.TransformPoint(new Vector3(lado*.34f,-.66f,.37f));
        Vector3 reposo=vista.TransformPoint(new Vector3(lado*.37f,-.77f,.47f));
        Vector3 mano=apoyo-vista.up*.022f-vista.forward*.158f+vista.right*(lado*.047f);
        mano=vista.position+Vector3.ClampMagnitude(mano-vista.position,1.12f);
        float elevar=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.72f,avance));
        Vector3 posicion=Vector3.Lerp(reposo,mano,elevar);
        Vector3 orientar=vista.forward-vista.right*(lado*.41f)+vista.up*.25f;
        guante.raiz.SetPositionAndRotation(posicion,Quaternion.LookRotation(orientar,-vista.up));
        guante.raiz.gameObject.SetActive(true);
        PoseGuante(guante,izquierda,.08f+.44f*elevar,.13f*elevar);
        PonerManga(manga,codo,guante.raiz.TransformPoint(new Vector3(0,0,-.07f)),vista.up,.112f);
    }

    static void ApoyarGuanteVR(ManoGuante guante,Transform manga,Transform vista,Vector3 apoyo,bool izquierda,float avance)
    {
        if(guante==null||!guante.raiz.gameObject.activeInHierarchy)
        {
            manga.gameObject.SetActive(false);
            return;
        }
        var mano=guante.raiz;
        float cerca=izquierda?1:1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.23f,.48f,Vector3.Distance(mano.position,apoyo)));
        float sostener=cerca*avance;
        PoseGuante(guante,izquierda,Mathf.Max(guante.agarre,sostener*.56f),guante.gatillo);
        Vector3 hombro=vista.position+Vector3.up*(-.42f)+vista.right*(izquierda?-.24f:.24f);
        Vector3 muneca=mano.TransformPoint(new Vector3(0,0,-.08f));
        Vector3 antebrazo=muneca-hombro;
        bool dibujar=sostener>.13f&&antebrazo.sqrMagnitude<1.12f*1.12f&&antebrazo.sqrMagnitude>.15f*.15f;
        manga.gameObject.SetActive(dibujar);
        if(dibujar)PonerManga(manga,muneca-Vector3.ClampMagnitude(antebrazo,.38f),muneca,vista.up,.092f);
    }

    static void PonerManga(Transform manga,Vector3 codo,Vector3 muneca,Vector3 arriba,float ancho)
    {
        Vector3 brazo=muneca-codo;
        manga.SetPositionAndRotation((codo+muneca)*.5f,Quaternion.LookRotation(brazo,arriba));
        manga.localScale=new Vector3(ancho,ancho*.88f,brazo.magnitude+.035f);
    }

    void OcultarBrazosRescate()
    {
        if(brazosRescatePC)brazosRescatePC.gameObject.SetActive(false);
        if(brazosRescateVR)brazosRescateVR.gameObject.SetActive(false);
    }
}

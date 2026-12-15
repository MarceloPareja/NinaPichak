using UnityEngine;

public partial class GuardiaFC
{
    Material cieloPaisaje;
    Material cieloSala;
    CameraClearFlags despejeSala;
    Color cieloCenit, cieloHorizonte, cieloNube;
    static readonly string[] CenitRegional={"","286EAF","4256A3","226B83","17649D"};
    static readonly string[] HorizonteRegional={"","B7E4E9","D7CFE6","B9DFCE","A0DBF1"};
    static readonly string[] NubeRegional={"","FFF2D9","FFF1DF","EAF2D7","F2F7FF"};

    void AplicarCielo(int nivel)
    {
        if (!cieloPaisaje) cieloPaisaje = new Material(Resources.Load<Shader>("CieloRegional"));
        cieloCenit=Hex(CenitRegional[nivel]);
        cieloHorizonte=Hex(HorizonteRegional[nivel]);
        cieloNube=Hex(NubeRegional[nivel]);
        biomaMat.SetVector("_DistBruma",nivel==4?new Vector4(170,720,0,0):new Vector4(112,495,0,0));
        RenderSettings.skybox=cieloPaisaje;
    }

    void AjustarCielo()
    {
        float h=horaRecorrido;
        float dia=Mathf.SmoothStep(0,1,Mathf.InverseLerp(5.15f,7.45f,h))
            *(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(15.9f,18.1f,h)));
        float noche=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.8f,6.4f,h))
            +Mathf.SmoothStep(0,1,Mathf.InverseLerp(18.15f,20.05f,h));
        float lluvia=climaActual.Lluvia, nubes=climaActual.Nubes;
        Color cenit=Color.Lerp(new Color(.25f,.24f,.47f),cieloCenit,dia);
        cenit=Color.Lerp(cenit,new Color(.010f,.018f,.068f),noche);
        Color horizonte=Color.Lerp(new Color(1f,.58f,.33f),cieloHorizonte,dia);
        horizonte=Color.Lerp(horizonte,new Color(.058f,.094f,.19f),noche);
        horizonte=Color.Lerp(horizonte,new Color(.34f,.43f,.47f)*Mathf.Lerp(1,.24f,noche),lluvia*.74f);
        cenit=Color.Lerp(cenit,new Color(.18f,.26f,.30f)*Mathf.Lerp(1,.25f,noche),lluvia*.64f);
        Color nube=Color.Lerp(new Color(1f,.72f,.52f),cieloNube,dia);
        nube=Color.Lerp(nube,new Color(.045f,.062f,.119f),noche);
        nube=Color.Lerp(nube,new Color(.35f,.42f,.48f)*Mathf.Lerp(1,.29f,noche),lluvia*.80f);
        float humo=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.88f,humoCercano))*(movimientoReducido?.64f:1);
        Color naranja=Color.Lerp(new Color(.88f,.385f,.17f),new Color(.36f,.148f,.077f),noche);
        horizonte=Color.Lerp(horizonte,naranja,humo*.84f);
        cenit=Color.Lerp(cenit,naranja*.73f,humo*.55f);
        nube=Color.Lerp(nube,naranja*.82f,humo*.73f);
        float fase=(h-6)*Mathf.PI/12;
        var sol=new Vector3(Mathf.Cos(fase),Mathf.Sin(fase)*.85f,.31f).normalized;
        cieloPaisaje.SetColor("_Cenit",cenit);
        cieloPaisaje.SetColor("_Horizonte",horizonte);
        cieloPaisaje.SetColor("_Nube",nube);
        cieloPaisaje.SetFloat("_Cobertura",Mathf.Lerp(.63f,.27f,nubes));
        cieloPaisaje.SetVector("_Sol",new Vector4(sol.x,sol.y,sol.z,(1-noche)*(1-.88f*lluvia)));
        cieloPaisaje.SetFloat("_Noche",noche*(1-.79f*nubes));
        cieloPaisaje.SetVector("_VientoCielo",new Vector4(climaActual.Viento.x,climaActual.Viento.y,0,0));
        Color luz=Color.Lerp(new Color(.76f,.52f,.42f),Color.white,dia);
        luz=Color.Lerp(luz,new Color(.12f,.185f,.32f),noche);
        luz=Color.Lerp(luz,Color.Lerp(new Color(.87f,.61f,.42f),new Color(.35f,.17f,.12f),noche),humo*.67f);
        luz*=1-lluvia*.34f;
        biomaMat.SetColor("_AmbienteBioma",luz);
        biomaMat.SetColor("_Bruma",horizonte);
        biomaMat.SetVector("_VientoTerreno",new Vector4(climaActual.Viento.x,climaActual.Viento.y,0,0));
        bool isla=habitat.region==4;
        float brumaInicio=habitat.TienePanorama?215:isla?170:112;
        float brumaFin=habitat.TienePanorama?1320:isla?720:495;
        var brumaLocal=new Vector4(Mathf.Lerp(Mathf.Lerp(brumaInicio,42,lluvia),9,humo),
            Mathf.Lerp(Mathf.Lerp(brumaFin,232,lluvia),60,humo),0,0);
        biomaMat.SetVector("_DistBruma",brumaLocal);
        habitat.AmbienteDelAgua(luz,horizonte);
        habitat.AmbienteDelPanorama(luz,horizonte,brumaLocal,lluvia,humo);
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex,out Color color);
        return color;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public partial class PaisajeFC
{
    public Texture2D PlanoMinimapa { get; private set; }
    const int ResolucionMapa=176;

    void CrearPlanoMinimapa()
    {
        int n=ResolucionMapa;
        var coloresMapa=new Color32[n*n];
        var valores=new float[n*n];
        float min=float.MaxValue,max=float.MinValue;
        for(int j=0;j<n;j++)
        for(int i=0;i<n;i++)
        {
            float x=(i/(n-1f)*2-1)*Radio,z=(j/(n-1f)*2-1)*Radio;
            float h=Altura(x,z);
            valores[j*n+i]=h;
            if(x*x+z*z<=Radio*Radio){min=Mathf.Min(min,h);max=Mathf.Max(max,h);}
        }
        for(int j=0;j<n;j++)
        for(int i=0;i<n;i++)
        {
            float x=(i/(n-1f)*2-1)*Radio,z=(j/(n-1f)*2-1)*Radio;
            float d=new Vector2(x,z).magnitude;
            if(d>Radio){coloresMapa[j*n+i]=new Color32(16,29,34,255);continue;}
            float h=valores[j*n+i],pendiente=valores[j*n+Mathf.Max(0,i-1)]-h;
            float alto=Mathf.InverseLerp(min,max,h);
            Color col=Color.Lerp(new Color(.24f,.42f,.30f),new Color(.69f,.66f,.43f),alto);
            if(EnAgua(x,z,h))col=new Color(.10f,.44f,.56f);
            else
            {
                if(AguaOceano && h<2.0f)col=new Color(.75f,.66f,.43f);
                float intervalo=5;
                if(Mathf.Abs(Mathf.Repeat(h+intervalo*.5f,intervalo)-intervalo*.5f)<.24f)col*=.83f;
                col*=Mathf.Clamp(1+pendiente*.12f,.80f,1.18f);
                if(EnEdificio(x,z))col=new Color(.73f,.48f,.29f);
            }
            if(d>Radio-3)col=Color.Lerp(col,new Color(.53f,.77f,.67f),.65f);
            coloresMapa[j*n+i]=col;
        }
        for(int i=0;i<=110;i++)PintarPlano(coloresMapa,Senda(i/110f),new Color32(218,197,130,255),0);
        PintarPlano(coloresMapa,puntoBarrio,new Color32(253,187,89,255),2);
        if(TieneBase)PintarPlano(coloresMapa,PlanoDeBase,new Color32(148,228,255,255),2);
        if(hayPuente)PintarPlano(coloresMapa,new Vector2((puenteA+puenteB)*.5f,ZPuente),new Color32(247,208,149,255),2);
        PlanoMinimapa=new Texture2D(n,n,TextureFormat.RGBA32,false);
        PlanoMinimapa.name="Minimapa topográfico";
        PlanoMinimapa.filterMode=FilterMode.Bilinear;
        PlanoMinimapa.SetPixels32(coloresMapa);
        PlanoMinimapa.Apply(false,true);
    }

    static void PintarPlano(Color32[] pixeles,Vector2 p,Color32 color,int radio)
    {
        const int n=ResolucionMapa;
        int x=Mathf.RoundToInt((p.x/Radio+1)*.5f*(n-1)), z=Mathf.RoundToInt((p.y/Radio+1)*.5f*(n-1));
        for(int j=-radio;j<=radio;j++)
        for(int i=-radio;i<=radio;i++)
            if(x+i>=0&&x+i<n&&z+j>=0&&z+j<n)pixeles[(z+j)*n+x+i]=color;
    }

    void OnDestroy()
    {
        var collider=GetComponent<MeshCollider>();
        if(collider&&collider.sharedMesh)Destroy(collider.sharedMesh);
        var f=GetComponent<MeshFilter>();
        if(f&&f.sharedMesh)Destroy(f.sharedMesh);
        if(PlanoMinimapa)Destroy(PlanoMinimapa);
        if(mallaAgua)Destroy(mallaAgua);
        if(materialAgua)Destroy(materialAgua);
        if(mallaPanorama)Destroy(mallaPanorama);
        if(materialPanorama)Destroy(materialPanorama);
        if(mallaFuego)Destroy(mallaFuego);
        if(materialFuego)Destroy(materialFuego);
        if(materialHumo)Destroy(materialHumo);
        if(mallaSombra)Destroy(mallaSombra);
        if(materialSombra)Destroy(materialSombra);
        if(aguaAerea)Destroy(aguaAerea);
        if(mallaBalde)Destroy(mallaBalde);
        if(materialSuministro)Destroy(materialSuministro);
        if(mascaraGuardada)
            foreach(var filtro in mascaraGuardada.GetComponentsInChildren<MeshFilter>(true))Destroy(filtro.sharedMesh);
        DestruirPropagacion();
        DestruirZanjas();
    }
}

public partial class GuardiaFC
{
    bool minimapaOculto;
    GUIStyle etiquetaMapa;
    Texture2D flechaMapa;
    GameObject planoVR;
    Transform marcadorVR;
    Material materialPlanoVR;
    TextMesh estadoMapaVR;
    float LadoMinimapa => Mathf.Clamp(
        Mathf.Min(Screen.height * (letrasGrandes ? .29f : .26f), Screen.width * (letrasGrandes ? .35f : .32f)),
        letrasGrandes ? 148f : 130f, letrasGrandes ? 255f : 225f);

    Vector2 MarcaJugador()
    {
        return CoordenadaMinimapa(PosicionMision());
    }

    static Vector2 CoordenadaMinimapa(Vector2 p)
    {
        return new Vector2(Mathf.InverseLerp(-PaisajeFC.Radio,PaisajeFC.Radio,p.x),
            Mathf.InverseLerp(-PaisajeFC.Radio,PaisajeFC.Radio,p.y));
    }

    Rect VentanaMinimapa(Vector2 jugador)
    {
        if(misionGuiada==null)return new Rect(0,0,1,1);
        Vector2 destino=destinoMisionVisible?CoordenadaMinimapa(destinoMision):jugador;
        Vector2 distancia=destino-jugador;
        float lado=Mathf.Clamp(Mathf.Max(Mathf.Abs(distancia.x),Mathf.Abs(distancia.y))+.135f,.26f,1);
        Vector2 minimo=(destino+jugador)*.5f-Vector2.one*(lado*.5f);
        return new Rect(Mathf.Clamp(minimo.x,0,1-lado),Mathf.Clamp(minimo.y,0,1-lado),lado,lado);
    }

    static Vector2 EnVentanaMinimapa(Vector2 uv,Rect ventana)
        =>(uv-ventana.position)/ventana.width;

    Texture2D IconoObjetivoMision()
    {
        if(romboMision)return romboMision;
        const int n=28;
        romboMision=new Texture2D(n,n,TextureFormat.RGBA32,false){name="Rombo de objetivo guiado"};
        var pixeles=new Color32[n*n];
        for(int y=0;y<n;y++)
        for(int x=0;x<n;x++)
        {
            float d=Mathf.Abs(x-13.5f)+Mathf.Abs(y-13.5f);
            if(d>13f)continue;
            if(d>9.5f)pixeles[y*n+x]=new Color32(21,27,32,255);
            else if(d>5.8f||d<2.5f)pixeles[y*n+x]=new Color32(255,213,97,255);
        }
        romboMision.SetPixels32(pixeles);romboMision.Apply(false,true);
        return romboMision;
    }

    Texture2D FlechaMinimapa()
    {
        if(flechaMapa)return flechaMapa;
        const int n=20;
        flechaMapa=new Texture2D(n,n,TextureFormat.RGBA32,false);
        var pix=new Color32[n*n];
        for(int y=1;y<n-1;y++)
        for(int x=1;x<n-1;x++)
        {
            float ancho=(n-y)*.39f;
            if(Mathf.Abs(x-9.5f)>ancho || (y<5 && Mathf.Abs(x-9.5f)<(5-y)))continue;
            bool borde=Mathf.Abs(x-9.5f)>ancho-1.4f||y<=2;
            pix[y*n+x]=borde?new Color32(7,24,27,255):new Color32(225,255,239,255);
        }
        flechaMapa.SetPixels32(pix);flechaMapa.Apply();
        return flechaMapa;
    }

    void DibujarMinimapa()
    {
        if(minimapaOculto || !habitat.PlanoMinimapa)return;
        if(etiquetaMapa==null)
        {
            etiquetaMapa=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,richText=true};
        }
        etiquetaMapa.fontSize=TallaLeyendaUI(12);
        etiquetaMapa.normal.textColor=new Color(.87f,.94f,.94f);
        float lado=LadoMinimapa;
        float anchoMarco=Mathf.Max(lado+16,EscalaContenedorUI(188f));
        float cabMapa=etiquetaMapa.fontSize+8;
        float lineaMapa=etiquetaMapa.fontSize+5;
        bool guiada=misionGuiada!=null;
        float altoLeyenda=(guiada?4:3)*lineaMapa+8;
        var estadoPanel=RectPanelEstadoOperativo;
        float xMapa=Screen.width-anchoMarco-14;
        float yMapa=xMapa<estadoPanel.xMax+14?estadoPanel.yMax+10:16;
        var marco=new Rect(xMapa,yMapa,anchoMarco,cabMapa+lado+altoLeyenda);
        RectColor(marco,new Color(.025f,.075f,.087f,.95f));
        RectColor(new Rect(marco.x,marco.y,marco.width,2),new Color(.39f,.73f,.61f));
        GUI.Label(new Rect(marco.x+8,marco.y+3,anchoMarco-16,cabMapa),"<color=#D1F0E3>MAPA DEL SECTOR</color>",etiquetaMapa);
        var lienzo=new Rect(marco.x+(anchoMarco-lado)*.5f,marco.y+cabMapa,lado,lado);
        Vector2 jugador=MarcaJugador();
        Rect ventana=VentanaMinimapa(jugador);
        GUI.DrawTextureWithTexCoords(lienzo,habitat.PlanoMinimapa,ventana);
        if(habitat.MapaFuego)GUI.DrawTextureWithTexCoords(lienzo,habitat.MapaFuego,ventana);
        GUI.Label(new Rect(lienzo.center.x-6,lienzo.y+2,24,cabMapa),"<color=#E0F7E4>N</color>",etiquetaMapa);
        if(guiada&&destinoMisionVisible)
        {
            Vector2 objetivo=EnVentanaMinimapa(CoordenadaMinimapa(destinoMision),ventana);
            float x=lienzo.x+objetivo.x*lado,y=lienzo.y+(1-objetivo.y)*lado;
            GUI.DrawTexture(new Rect(x-12,y-12,24,24),IconoObjetivoMision());
        }
        Vector2 p=EnVentanaMinimapa(jugador,ventana);
        Vector2 pos=new Vector2(lienzo.x+p.x*lado,lienzo.y+(1-p.y)*lado);
        Matrix4x4 original=GUI.matrix;
        GUIUtility.RotateAroundPivot(sala.puesto.eulerAngles.y,pos);
        GUI.DrawTexture(new Rect(pos.x-8,pos.y-8,16,16),FlechaMinimapa());
        GUI.matrix=original;
        float pie=lienzo.yMax+3;
        GUI.Label(new Rect(marco.x+8,pie,anchoMarco-14,lineaMapa),"<color=#FF8055>●</color> Fuego   <color=#4EDDEF>—</color> Zanja",etiquetaMapa);
        GUI.Label(new Rect(marco.x+8,pie+lineaMapa,anchoMarco-14,lineaMapa),"<color=#FFDA55>◆</color> Animal   <color=#4EEF93>◇</color> Refugio",etiquetaMapa);
        GUI.Label(new Rect(marco.x+8,pie+lineaMapa*2,anchoMarco-14,lineaMapa),"<color=#94E4FF>■</color> Base   M Ocultar",etiquetaMapa);
        if(guiada)GUI.Label(new Rect(marco.x+8,pie+lineaMapa*3,anchoMarco-14,lineaMapa),"<color=#FFD561>◈</color> Objetivo   H Ayuda",etiquetaMapa);
    }

    void ActualizarPlanoVR()
    {
        var mano=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        bool mostrar=habitat && pantallaOperativa==PantallaOperativa.Cerrada &&
            mano.TryGetFeatureValue(UnityEngine.XR.CommonUsages.gripButton,out bool agarre) && agarre;
        MostrarMapaVR(mostrar);
    }

    void MostrarMapaVR(bool mostrar)
    {
        if(habitat)ActualizarGuiaMisionVR(mostrar);
        if(!mostrar){if(planoVR)planoVR.SetActive(false);return;}
        if(misionGuiada!=null&&panelOperativoVR)panelOperativoVR.gameObject.SetActive(false);
        if(!planoVR)
        {
            planoVR=GameObject.CreatePrimitive(PrimitiveType.Quad);
            planoVR.name="Minimapa VR";
            planoVR.GetComponent<Collider>().enabled=false;
            materialPlanoVR=new Material(Resources.Load<Shader>("PlanoFuegoVR"));
            planoVR.GetComponent<Renderer>().sharedMaterial=materialPlanoVR;
            planoVR.transform.localScale=new Vector3(.39f,.39f,.39f);
            var marca=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marca.GetComponent<Collider>().enabled=false;
            marca.GetComponent<Renderer>().sharedMaterial=sala.Tinta("C7FFB7");
            marcadorVR=marca.transform;
            marcadorVR.SetParent(planoVR.transform,false);
            marcadorVR.localScale=Vector3.one*.037f;
            estadoMapaVR=TextoFichaVR("",new Vector3(0,.81f,-.025f),.0112f);
            estadoMapaVR.transform.SetParent(planoVR.transform,false);
        }
        ActualizarTamanoMapaVR();
        var vista=sala.vista.transform;
        planoVR.SetActive(true);
        materialPlanoVR.SetTexture("_BaseMap",habitat.PlanoMinimapa);
        materialPlanoVR.SetTexture("_Frente",habitat.MapaFuego);
        materialPlanoVR.SetFloat("_HayFrente",habitat.MapaFuego?1:0);
        string alerta=misionGuiada!=null?AlertaDeRiesgo():"";
        estadoMapaVR.text=misionGuiada!=null?TituloGuiaMision()+"\n"+EstadoGuiaMision()+"\n"+
            (alerta.Length>0?alerta:InstruccionGuiaMision(true)):
            $"{(herramientaActiva==Herramienta.Agua?"Manguera":"Pala")} · Activos {habitat.SectoresArdiendo}\n"
            +$"A salvo {habitat.AnimalesRescatados}/{habitat.AnimalesTotales} · Gatillo izq. rescate\n"
            +"Agarre der. cambia · Gatillo usa\nX reporte  ·  A luz  B hora  Y clima";
        planoVR.transform.SetPositionAndRotation(vista.position+vista.forward*.74f-vista.right*.17f-vista.up*.24f,vista.rotation);
        Vector2 jugador=MarcaJugador();
        Rect ventana=VentanaMinimapa(jugador);
        materialPlanoVR.SetVector("_VentanaMapa",new Vector4(ventana.x,ventana.y,ventana.width,ventana.height));
        Vector2 objetivo=destinoMisionVisible?EnVentanaMinimapa(CoordenadaMinimapa(destinoMision),ventana):Vector2.zero;
        materialPlanoVR.SetVector("_ObjetivoMapa",new Vector4(objetivo.x,objetivo.y,destinoMisionVisible?1:0,0));
        Vector2 p=EnVentanaMinimapa(jugador,ventana);
        marcadorVR.localPosition=new Vector3(p.x-.5f,p.y-.5f,-.017f);
    }

    void ActualizarTamanoMapaVR()
    {
        if(planoVR)planoVR.transform.localScale=Vector3.one*(.39f*(letrasGrandes?1.24f:1.12f));
    }

    void DestruirMinimapa()
    {
        if(flechaMapa)Destroy(flechaMapa);
        if(romboMision)Destroy(romboMision);
        if(planoVR)Destroy(planoVR);
        if(materialPlanoVR)Destroy(materialPlanoVR);
    }
}

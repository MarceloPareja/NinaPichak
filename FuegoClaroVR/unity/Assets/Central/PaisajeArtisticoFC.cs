using UnityEngine;

public partial class PaisajeFC
{
    const float CostaArte = -63f;
    float orientacionMacizo;
    bool costaAdaptada;
    float faseAgua;
    float cotaRioOrigen, pendienteRio;
    Vector2 valleNorte;

    void PrepararArteGeografico()
    {
        faseAgua=R(-3,3);
        orientacionMacizo=R(21,154)*Mathf.Deg2Rad;
        valleNorte=new Vector2(Mathf.Cos(orientacionMacizo),Mathf.Sin(orientacionMacizo));
        if(region==3)
        {
            float sur=RelieveVisible(EjeRio(-145),-145);
            float centro=RelieveVisible(EjeRio(0),0);
            float norte=RelieveVisible(EjeRio(145),145);
            cotaRioOrigen=Mathf.Max(3f,Mathf.Min(centro,(sur+norte)*.5f)-2.8f);
            pendienteRio=Mathf.Clamp((norte-sur)/290f,-.012f,.012f);
        }
        if(region!=1)return;
        // En puntos interiores costeros se añade una bahía de práctica, fuera del claro.
        int marCercano=0;
        for(int z=-160;z<=160;z+=20)
        for(int x=-160;x<=160;x+=20)
            if(datosLocal.Elevacion(x,z)<.7f)marCercano++;
        costaAdaptada=geografia==null&&(marCercano<8||(entradaPorFoco&&marCercano>272));
    }

    public string AguaDelEscenario => region==4&&geografia==null ? "Isla escénica" : region==3 ? "Río escénico" : costaAdaptada ? (entradaPorFoco?"Litoral escénico":"Bahía escénica") : tieneAgua ? "Costa del relieve" : "";

    float Cresta(float x,float z)
    {
        if(region==4)return 0;
        var p=new Vector2(x,z);
        var transversal=new Vector2(-valleNorte.y,valleNorte.x);
        float largo=Vector2.Dot(p,valleNorte);
        float lateral=Vector2.Dot(p,transversal);
        float ladera=1-Mathf.SmoothStep(0,1,Mathf.Abs(largo-142)/141f);
        float valle=Mathf.SmoothStep(0,1,Mathf.InverseLerp(27,118,p.magnitude));
        float cumbres=.42f+.58f*Mathf.SmoothStep(0,1,1-Mathf.Abs(Mathf.Sin(lateral*.016f+faseAgua)));
        float aristas=.73f+.27f*Ruido(x,z,38);
        float escala=region==2?87:region==3?33:22;
        if(entradaPorFoco)
        {
            float centro=formaDelPaisaje==1?107:formaDelPaisaje==2?155:130;
            ladera=1-Mathf.SmoothStep(0,1,Mathf.Abs(largo-centro)/(formaDelPaisaje==1?115:148));
            float otra=1-Mathf.SmoothStep(0,1,Mathf.Abs(largo+centro*.87f)/106);
            ladera=Mathf.Max(ladera,otra*(formaDelPaisaje==0?.8f:.35f));
            escala*=formaDelPaisaje==1?.64f:formaDelPaisaje==2?1.12f:.86f;
        }
        return escala*ladera*cumbres*aristas*valle*(geografia!=null?.38f:1);
    }

    float LineaCosta(float z)
    {
        return entradaPorFoco?CostaDelFoco(z):CostaArte+10*Mathf.Sin(z*.023f+faseAgua)+5*Mathf.Sin(z*.051f-faseAgua);
    }

    float EjeRio(float z)
    {
        if(!entradaPorFoco)return -47+15*Mathf.Sin(z*.023f+faseAgua)+7*Mathf.Sin(z*.042f-faseAgua*.7f);
        return ladoCanal*(centroCanal+vaivenCanal*(19*Mathf.Sin(z*.018f+faseAgua)+6*Mathf.Sin(z*.047f-faseAgua*.7f)));
    }

    float MitadRio(float z)
    {
        float ancho=7.8f+2.2f*Mathf.Sin(z*.034f+faseAgua);
        return entradaPorFoco?ancho*Mathf.Lerp(.93f,1.54f,rasgo):ancho;
    }

    float CotaRio(float z) => cotaRioOrigen+pendienteRio*z;

    float AguaGeografica(float x,float z,float suelo)
    {
        if(region==4)return geografia==null?PerfilIsla(x,z,suelo):suelo;
        if(costaAdaptada)
        {
            float alMar=DistanciaALaCosta(x,z);
            float perfil=Mathf.Clamp(alMar*(entradaPorFoco&&formaDelPaisaje==2?.14f:.20f),-3f,7f);
            if(entradaPorFoco&&formaDelPaisaje==2)
            {
                float dunas=Mathf.SmoothStep(0,1,Mathf.InverseLerp(5,15,alMar))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(22,49,alMar)));
                perfil+=dunas*Mathf.SmoothStep(0,3.4f,Ruido(x,z,13));
            }
            float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(4,entradaPorFoco?57:43,alMar));
            if(entradaPorFoco && alMar>0)suelo=Mathf.Max(suelo,perfil);
            suelo=Mathf.Lerp(perfil,suelo,t);
        }
        if(region==3)
        {
            float distancia=Mathf.Abs(x-EjeRio(z));
            float ancho=MitadRio(z);
            if(distancia<ancho+49)
            {
                float nivel=CotaRio(z);
                float margen=nivel+Mathf.Lerp(-2.1f,1.45f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,ancho+3,distancia)));
                float terraza=Mathf.SmoothStep(0,1,Mathf.InverseLerp(ancho+3,ancho+36,distancia));
                float exterior=Mathf.SmoothStep(0,1,Mathf.InverseLerp(ancho+36,ancho+49,distancia));
                suelo=Mathf.Lerp(Mathf.Lerp(margen,Mathf.Max(suelo,nivel+1.45f),terraza),suelo,exterior);
            }
        }
        return suelo;
    }

    bool AguaOceano => (region==4&&geografia==null)||tieneAgua||costaAdaptada;

    bool EnCanal(float x,float z,float piso)
    {
        return region==3 && Mathf.Abs(x-EjeRio(z))<MitadRio(z)+2.4f && piso<CotaRio(z)+.13f;
    }

    Color PaletaSuelo(Vector3 p,Vector3 b,Vector3 c)
    {
        var normal=Vector3.Cross(b-p,c-p).normalized;
        p=(p+b+c)/3;
        float m=Ruido(p.x,p.z,24),grano=Ruido(p.x,p.z,43);
        float inclinacion=1-Mathf.Abs(normal.y);
        Color verde,oro,roca;
        switch(region)
        {
            case 1: verde=new Color(.17f,.39f,.13f);oro=new Color(.46f,.52f,.17f);roca=new Color(.37f,.28f,.19f);break;
            case 2: verde=new Color(.245f,.43f,.13f);oro=new Color(.52f,.49f,.20f);roca=new Color(.46f,.45f,.38f);break;
            case 3: verde=new Color(.07f,.27f,.10f);oro=new Color(.26f,.41f,.105f);roca=new Color(.27f,.24f,.16f);break;
            default: verde=new Color(.19f,.37f,.18f);oro=new Color(.47f,.51f,.22f);roca=new Color(.19f,.18f,.21f);break;
        }
        Color col=Color.Lerp(verde,oro,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.30f,.74f,m))*.68f);
        if(region==4)col=Color.Lerp(roca,col,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,.61f,grano))*.95f);
        float peñasco=Mathf.InverseLerp(.14f,.55f,inclinacion);
        if(region==2)peñasco=Mathf.Max(peñasco,Mathf.InverseLerp(baseClaro+34,baseClaro+99,p.y)*.67f);
        col=Color.Lerp(col,roca,peñasco*.87f);
        if(AguaOceano)
        {
            Color arena=region==4?Color.Lerp(new Color(.40f,.35f,.32f),new Color(.90f,.76f,.53f),
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(.34f,.61f,m))):new Color(.78f,.64f,.40f);
            if(region==1 && entradaPorFoco)
                arena=Color.Lerp(new Color(.63f,.49f,.34f),new Color(.94f,.79f,.49f),formaDelPaisaje*.38f+rasgo*.20f);
            col=Color.Lerp(arena,col,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.47f,3.65f,p.y)));
        }
        if(region==3)
        {
            float orilla=Mathf.Abs(p.x-EjeRio(p.z));
            col=Color.Lerp(new Color(.40f,.30f,.16f),col,Mathf.SmoothStep(0,1,Mathf.InverseLerp(MitadRio(p.z)*.84f,MitadRio(p.z)+4.6f,orilla)));
        }
        byte clase=Cobertura(p.x,p.z);
        if(clase!=0&&clase!=GeografiaFocoFC.Agua)
        {
            var cubierta=GeografiaFocoFC.Tono(clase,datosLocal.Elevacion(p.x,p.z),region);
            col=Color.Lerp(col,cubierta,clase==GeografiaFocoFC.Nieve?.96f:.38f);
        }
        return col*(.92f+.15f*grano);
    }
}

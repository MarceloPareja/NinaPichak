using UnityEngine;

public partial class PaisajeFC
{
    internal bool DentroDeBase(Vector2 p)
    {
        if(!TieneBase)return false;
        return baseIntervencion.Dentro(baseIntervencion.Local(new Vector3(p.x,baseIntervencion.pie.y,p.y)));
    }

    internal Vector2 EquipoDeMision(Suministro tipo)
    {
        Vector3 pos=puntosEquipo[(int)tipo];
        return new Vector2(pos.x,pos.z);
    }

    internal bool AnimalEntregado(AnimalFC tipo)
    {
        foreach(var a in animales)if(a.tipo==tipo)return a.rescatado;
        return true;
    }

    internal AnimalVisualFC BuscarAnimalDeMision(Vector2 desde,AnimalVisualFC preferido,out Vector2 punto,AnimalFC? especie=null)
    {
        AnimalRescate candidato=null;
        float mejor=float.MaxValue;
        foreach(var animal in animales)
        {
            if(animal.rescatado||animal==aCargo||!animal.modelo||(especie.HasValue&&especie.Value!=animal.tipo))continue;
            if(animal.modelo==preferido){candidato=animal;break;}
            float distancia=(animal.punto-desde).sqrMagnitude;
            if(distancia>=mejor)continue;
            candidato=animal;mejor=distancia;
        }
        punto=candidato==null?default:candidato.punto;
        return candidato?.modelo;
    }

    internal Vector2 PosicionFrenteGuiado(Vector2 desde)
    {
        return FrenteCercano(desde,Radio,out var frente)?frente:claroFuego;
    }

    internal Vector2 PuntoGuiaSeco(Vector2 referencia,Vector2 orientacion,float primero,bool haciaLaCosta=false)
    {
        Vector2 elegido=Inicio;
        float mejor=float.PositiveInfinity;
        for(int anillo=0;anillo<7;anillo++)
        for(int i=0;i<16;i++)
        {
            Vector2 p=referencia+RotarRumbo(orientacion,i*22.5f)*(primero+anillo*4);
            float h=Piso(p.x,p.y);
            if(!TierraParaAnimal(p,h)||!PasoInterior(p,out _))continue;
            float distancia=(p-claroFuego).magnitude;
            if(haciaLaCosta&&distancia<25)continue;
            float indicadorCosta=haciaLaCosta?Mathf.Clamp(CostaIsla(p.x,p.y),0,50):0;
            float valor=(p-referencia).magnitude+indicadorCosta*.75f+
                Mathf.Abs(Piso(p.x+1,p.y)-h)*3f+i*.12f;
            if(valor<mejor){mejor=valor;elegido=p;}
        }
        return elegido;
    }

    internal bool BuscarZanjaGuiada(Vector2 hacia,out TramoZanjaFC candidata)
    {
        candidata=default;
        var rumbo=(hacia-claroFuego).normalized;
        float mejor=float.PositiveInfinity;
        for(int radio=0;radio<8;radio++)
        for(int giro=0;giro<18;giro++)
        {
            Vector2 p=claroFuego+RotarRumbo(rumbo,giro*20)*(19+radio*5);
            var tramo=TramoZanjaFC.Desde(p);
            if(!PuedeCavar(tramo))continue;
            float d=(tramo.Centro-hacia).magnitude;
            if(d>=mejor)continue;
            mejor=d;candidata=tramo;
        }
        return !float.IsPositiveInfinity(mejor);
    }
}

public partial class GuardiaFC
{
    MisionGuiadaFC misionGuiada;
    ResultadoMisionGuiadaFC informeMision;
    AnimalVisualFC animalDeMision;
    bool destinoMisionVisible;
    Vector2 destinoMision;
    string lugarMision="";
    Texture2D romboMision;
    Transform guiaMisionVR;
    TextMesh textoMisionVR;
    static readonly Color ColorObjetivo=new Color(1f,.83f,.38f);
    Vector2 miradorMision,puestoCostero;
    TramoZanjaFC? zanjaMision;
    bool puestoCosteroListo;
    float buscarZanjaGuiadaDespues;

    public void IniciarMisionSierra()=>IniciarMision(2);

    public void IniciarMision(int nivel)
    {
        if(habitat||nivel<1||nivel>4)return;
        peticionTerreno++;
        CancelarAvisoTerreno();
        varianteTerreno=0;
        var coordenadas=referenciasRegion[nivel];
        var datos=RelieveLocalFC.Empaquetado("region-"+nivel)??
            RelieveLocalFC.DelAtlas(coordenadas.x,coordenadas.y,dem[nivel==4?1:0]);
        ConstruirEscenario(nivel,null,datos,true);
    }

    void PrepararMisionGuiada(bool guiada)
    {
        misionGuiada=guiada?new MisionGuiadaFC(habitat.region):null;
        informeMision=null;
        animalDeMision=null;
        destinoMisionVisible=false;
        OcultarGuiaMision();
        if(!guiada)return;
        zanjaMision=null;puestoCosteroListo=false;buscarZanjaGuiadaDespues=0;
        if(habitat.region==4)
        {
            var lejos=(habitat.Inicio-habitat.PosicionFrenteGuiado(habitat.Inicio)).normalized;
            miradorMision=habitat.PuntoGuiaSeco(habitat.Inicio,lejos,14,true);
            SeñalizarMirador();
        }
        minimapaOculto=false;
        ActualizarDestinoMision(PosicionMision());
    }

    void SeñalizarMirador()
    {
        var poste=Nodo("Punto de observación de fauna",habitat.transform);
        poste.localPosition=new Vector3(miradorMision.x,habitat.PisoCaminar(miradorMision.x,miradorMision.y),miradorMision.y);
        Vector2 salida=miradorMision-habitat.Inicio;
        if(salida.sqrMagnitude>.1f)poste.localRotation=Quaternion.LookRotation(new Vector3(salida.x,0,salida.y));
        PiezaEquipo(poste,PrimitiveType.Cube,new Vector3(0,.53f,0),new Vector3(.09f,1.05f,.09f),Quaternion.identity,sala.Tinta("435659"));
        PiezaEquipo(poste,PrimitiveType.Cube,new Vector3(0,.97f,0),new Vector3(.87f,.23f,.105f),Quaternion.identity,sala.Tinta("164651"));
        PiezaEquipo(poste,PrimitiveType.Cube,new Vector3(0,1.10f,-.06f),new Vector3(.87f,.029f,.025f),Quaternion.identity,sala.Tinta("E3B55F"));
        RotuloCentral(poste,"MIRADOR",new Vector3(0,.970f,-.062f),.014f,Color.white);
    }

    Vector2 PosicionMision()
    {
        var pos=habitat.transform.InverseTransformPoint(sala.puesto.position);
        return new Vector2(pos.x,pos.z);
    }

    void ActualizarMisionGuiada()
    {
        Vector2 jugador=PosicionMision();
        misionGuiada.Actualizar(paso=>CumpleObjetivo(paso,jugador));
        ActualizarDestinoMision(jugador);
        if(misionGuiada.Completa)FinalizarEjercicio();
    }

    bool CumpleObjetivo(MisionGuiadaFC.Objetivo paso,Vector2 jugador)
    {
        switch(paso)
        {
            case MisionGuiadaFC.Objetivo.Equipo:return tieneMascara;
            case MisionGuiadaFC.Objetivo.Aviso:return habitat.SolicitudAerea;
            case MisionGuiadaFC.Objetivo.Rescate:return habitat.AnimalesRescatados>=habitat.AnimalesTotales;
            case MisionGuiadaFC.Objetivo.Regreso:return habitat.DentroDeBase(jugador);
            case MisionGuiadaFC.Objetivo.Manguera:return tieneManguera;
            case MisionGuiadaFC.Objetivo.Pala:return tienePala;
            case MisionGuiadaFC.Objetivo.Zanja:return habitat.TramosCavados>0;
            case MisionGuiadaFC.Objetivo.Mirador:return Vector2.Distance(jugador,miradorMision)<3.6f;
            case MisionGuiadaFC.Objetivo.Tortuga:return habitat.AnimalEntregado(AnimalFC.Tortuga);
            case MisionGuiadaFC.Objetivo.FrenteCostero:
                if(habitat.SectoresApagados>0)return true;
                return habitat.SectoresArdiendo==0&&puestoCosteroListo&&Vector2.Distance(jugador,puestoCostero)<4;
            default:return false;
        }
    }

    void ActualizarDestinoMision(Vector2 jugador)
    {
        destinoMisionVisible=false;
        lugarMision="";
        if(misionGuiada.Completa)return;
        switch(misionGuiada.Actual)
        {
            case MisionGuiadaFC.Objetivo.Equipo:
            case MisionGuiadaFC.Objetivo.Pala:
                if(!habitat.TieneBase)break;
                bool dentro=habitat.DentroDeBase(jugador);
                bool pala=misionGuiada.Actual==MisionGuiadaFC.Objetivo.Pala;
                MarcarDestinoMision(dentro?habitat.EquipoDeMision(pala?PaisajeFC.Suministro.Pala:PaisajeFC.Suministro.Mascarilla)
                    :habitat.PlanoDeBase,dentro?(pala?"Pala":"Mascarilla"):"Base");
                break;
            case MisionGuiadaFC.Objetivo.Rescate:
            case MisionGuiadaFC.Objetivo.Tortuga:
                if(habitat.LlevaAnimal)
                {
                    if(habitat.BuscarRefugio(out var refugio))MarcarDestinoMision(refugio,"Refugio");
                }
                else
                {
                    AnimalFC? exclusiva=misionGuiada.Actual==MisionGuiadaFC.Objetivo.Tortuga?AnimalFC.Tortuga:(AnimalFC?)null;
                    animalDeMision=habitat.BuscarAnimalDeMision(jugador,animalDeMision,out var punto,exclusiva);
                    if(animalDeMision)MarcarDestinoMision(punto,animalDeMision.name);
                }
                break;
            case MisionGuiadaFC.Objetivo.Regreso:
                if(habitat.TieneBase)MarcarDestinoMision(habitat.PlanoDeBase,"Base");
                break;
            case MisionGuiadaFC.Objetivo.Manguera:
                MarcarDestinoMision(habitat.EquipoDeMision(PaisajeFC.Suministro.Manguera),"Toma exterior");
                break;
            case MisionGuiadaFC.Objetivo.FrenteCostero:
                if(!puestoCosteroListo)
                {
                    Vector2 baseMision=habitat.TieneBase?habitat.PlanoDeBase:habitat.Inicio;
                    Vector2 frente=habitat.PosicionFrenteGuiado(baseMision);
                    puestoCostero=habitat.PuntoGuiaSeco(frente,(baseMision-frente).normalized,9);
                    puestoCosteroListo=true;
                }
                MarcarDestinoMision(puestoCostero,"Acceso costero");
                break;
            case MisionGuiadaFC.Objetivo.Zanja:
                if((!zanjaMision.HasValue||!habitat.PuedeCavar(zanjaMision.Value))&&Time.time>=buscarZanjaGuiadaDespues)
                {
                    zanjaMision=habitat.BuscarZanjaGuiada(jugador,out var tramo)?tramo:(TramoZanjaFC?)null;
                    buscarZanjaGuiadaDespues=Time.time+.6f;
                }
                if(zanjaMision.HasValue)MarcarDestinoMision(zanjaMision.Value.Centro,"Cortafuego");
                break;
            case MisionGuiadaFC.Objetivo.Mirador:MarcarDestinoMision(miradorMision,"Mirador seco");break;
        }
    }

    void MarcarDestinoMision(Vector2 punto,string nombreLugar)
    {
        destinoMision=punto;lugarMision=nombreLugar;destinoMisionVisible=true;
    }

    string TituloGuiaMision()
    {
        int fase=misionGuiada.Completados;
        return $"{fase+1}/{misionGuiada.Pasos.Length}  {MisionGuiadaFC.Nombre(misionGuiada.Actual)}";
    }

    string InstruccionGuiaMision(bool vr)
    {
        switch(misionGuiada.Actual)
        {
            case MisionGuiadaFC.Objetivo.Equipo:
                if(!habitat.DentroDeBase(PosicionMision()))return "Entra en la base y busca la repisa";
                return vr?"Apunta a la mascarilla · pulsa stick der.":"Apunta a la mascarilla y pulsa G";
            case MisionGuiadaFC.Objetivo.Manguera:
                return vr?"Apunta a la toma · pulsa stick der.":"Apunta a la toma exterior y pulsa G";
            case MisionGuiadaFC.Objetivo.Pala:
                if(!habitat.DentroDeBase(PosicionMision()))return "Entra en la base y busca el soporte";
                return vr?"Apunta a la pala · pulsa stick der.":"Apunta a la pala y pulsa G";
            case MisionGuiadaFC.Objetivo.Zanja:
                return vr?"Con pala · apunta al suelo y mantén el gatillo der.":"Pulsa 2 y mantén el clic sobre el tramo marcado";
            case MisionGuiadaFC.Objetivo.FrenteCostero:
                if(habitat.SectoresArdiendo==0)return "Ve al acceso para confirmar el control";
                return vr?"Con manguera · apunta al frente y usa gatillo der.":"Pulsa 1 y mantén el clic sobre un sector activo";
            case MisionGuiadaFC.Objetivo.Mirador:return "Camina hasta el rombo del mirador";
            case MisionGuiadaFC.Objetivo.Aviso:
                return vr?"Pulsa stick izq. · confirma con gatillo der.":"Pulsa P y confirma el aviso con Enter";
            case MisionGuiadaFC.Objetivo.Rescate:
            case MisionGuiadaFC.Objetivo.Tortuga:
                string accion=habitat.LlevaAnimal?"Deja al animal en el refugio":"Apunta al animal y recógelo";
                return accion+(vr?" · Gatillo izq.":" · Q");
            default:
                return "Entra en la base para abrir el reporte";
        }
    }

    string EstadoGuiaMision()
    {
        int aSalvo=habitat.AnimalesRescatados, total=habitat.AnimalesTotales;
        if(!destinoMisionVisible)return misionGuiada.Actual==MisionGuiadaFC.Objetivo.Aviso
            ?"911 simulado · Puedes llamar desde aquí":"Busca suelo firme y despejado";
        if(misionGuiada.Actual==MisionGuiadaFC.Objetivo.Rescate||misionGuiada.Actual==MisionGuiadaFC.Objetivo.Tortuga)
            return $"{lugarMision} · {Vector2.Distance(PosicionMision(),destinoMision):F0} m · {aSalvo}/{total} a salvo";
        return lugarMision+" · "+RumboOperativo(destinoMision);
    }

    void ActualizarGuiaMisionVR(bool mapaAbierto)
    {
        if(misionGuiada==null||misionGuiada.Completa||mapaAbierto||pantallaOperativa!=PantallaOperativa.Cerrada)
        {
            OcultarGuiaMision();
            return;
        }
        if(!guiaMisionVR)
        {
            guiaMisionVR=Nodo("Objetivo guiado RV",transform);
            PiezaEquipo(guiaMisionVR,PrimitiveType.Cube,new Vector3(0,0,.015f),
                new Vector3(.90f,.31f,.032f),Quaternion.identity,sala.Tinta("142B35"));
            textoMisionVR=TextoFichaVR("",Vector3.zero,.0112f);
            textoMisionVR.transform.SetParent(guiaMisionVR,false);
            textoMisionVR.transform.localPosition=Vector3.back*.009f;
            textoMisionVR.color=Color.white;
        }
        ActualizarTamanoGuiaMisionVR();
        var vista=sala.vista.transform;
        guiaMisionVR.SetPositionAndRotation(vista.position+vista.forward*1.13f-vista.right*.30f-vista.up*.30f,vista.rotation);
        guiaMisionVR.gameObject.SetActive(true);
        textoMisionVR.text=TituloGuiaMision()+"\n"+InstruccionGuiaMision(true)+"\n"+
            EstadoGuiaMision()+"\nAgarre izq. · Abrir mapa";
    }

    void ActualizarTamanoGuiaMisionVR()
    {
        if(guiaMisionVR)guiaMisionVR.localScale=Vector3.one*(letrasGrandes?1.24f:1.12f);
    }

    void OcultarGuiaMision()
    {
        if(guiaMisionVR)guiaMisionVR.gameObject.SetActive(false);
    }
}

using UnityEngine;

public partial class PaisajeFC
{
    internal void MedirExposicion(Vector2 jugador,Vector2 viento,out float humo,out float calor)
    {
        humo=calor=0;
        if(propagacion==null||propagacion.Activas==0)return;
        int celda=PropagacionFC.Indice(jugador),x=celda%PropagacionFC.Lado,z=celda/PropagacionFC.Lado;
        Vector2 rumbo=viento.normalized;
        float velocidad=viento.magnitude;
        for(int j=Mathf.Max(0,z-8);j<=Mathf.Min(PropagacionFC.Lado-1,z+8);j++)
        for(int i=Mathf.Max(0,x-8);i<=Mathf.Min(PropagacionFC.Lado-1,x+8);i++)
        {
            int n=i+j*PropagacionFC.Lado;
            if(!propagacion.Arde(n))continue;
            Vector2 desde=jugador-(n==propagacion.Origen?claroFuego:PropagacionFC.Posicion(n));
            float d=desde.magnitude, intensidad=propagacion.Intensidad(n);
            calor=Mathf.Max(calor,(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.6f,18,d)))*intensidad);
            float aporte=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.2f,24,d)))*.68f;
            float axial=Vector2.Dot(desde,rumbo);
            if(axial>0&&velocidad>.35f)
            {
                float lateral=(desde-rumbo*axial).magnitude;
                float ancho=5.5f+axial*.28f;
                float pluma=Mathf.Clamp01(1-lateral/ancho)*(1-Mathf.InverseLerp(15,48+velocidad*1.6f,axial));
                aporte=Mathf.Max(aporte,pluma*(.58f+Mathf.Min(.34f,velocidad*.054f)));
            }
            humo+=aporte*intensidad;
        }
        humo=Mathf.Clamp01(humo);
    }
}

public partial class GuardiaFC
{
    float salud,oxigeno,hidratacion,quemaduras,temperaturaLocal,humoCercano,calorCercano;
    float relojExposicion,humoObjetivo,calorObjetivo;
    bool tienePala,tieneMascara,tieneManguera,retiradaMedica;
    float relojSuministros;
    string avisoSuministro;
    PaisajeFC.Suministro suministroActual;
    const float LongitudManguera=120;

    void IniciarCondiciones()
    {
        salud=oxigeno=hidratacion=100;
        quemaduras=humoCercano=calorCercano=humoObjetivo=calorObjetivo=relojExposicion=0;
        tienePala=tieneManguera=habitat.PuedeIntervenir&&!habitat.TieneBase;
        tieneMascara=false;
        retiradaMedica=false;
        avisoSuministro="";relojSuministros=0;suministroActual=PaisajeFC.Suministro.Nada;
    }

    void ActualizarCondiciones(float delta,Vector3 pie)
    {
        relojExposicion-=delta;
        if(relojExposicion<=0)
        {
            habitat.MedirExposicion(new Vector2(pie.x,pie.z),climaActual.Viento,out humoObjetivo,out calorObjetivo);
            if(habitat.BajoTecho(pie))humoObjetivo*=.56f;
            relojExposicion=.20f;
        }
        float mezcla=delta==0?1:1-Mathf.Exp(-delta*2.7f);
        humoCercano=Mathf.Lerp(humoCercano,humoObjetivo,mezcla);
        calorCercano=Mathf.Lerp(calorCercano,calorObjetivo,mezcla);
        temperaturaLocal=climaActual.Temperatura+8.5f*humoCercano+54*calorCercano;
        float humoRespirado=humoCercano*(tieneMascara?.42f:1);
        float respiracion=humoRespirado>.115f?-(humoRespirado-.115f)*11.2f:Mathf.Lerp(5.5f,0,humoRespirado/.115f);
        oxigeno=Mathf.Clamp(oxigeno+delta*respiracion,0,100);
        hidratacion=Mathf.Max(0,hidratacion-delta*(.042f+calorCercano*.42f+humoCercano*.12f+Mathf.Max(0,temperaturaLocal-27)*.009f));
        float danoTermico=Mathf.Max(0,calorCercano-.31f)*9.2f;
        quemaduras=Mathf.Min(100,quemaduras+delta*danoTermico);
        float danoRespiratorio=Mathf.Max(0,(35-oxigeno)/35)*5.7f;
        float danoPorSed=Mathf.Max(0,(12-hidratacion)/12)*1.9f;
        salud=Mathf.Max(0,salud-delta*(danoTermico+danoRespiratorio+danoPorSed));
        misionGuiada?.RegistrarExposicion(delta,humoCercano,calorCercano,oxigeno);
        relojSuministros=Mathf.Max(0,relojSuministros-delta);
        if(salud>0)return;
        retiradaMedica=true;
        FinalizarEjercicio();
    }

    float RitmoPorExposicion()
    {
        if(!habitat)return 1;
        return Mathf.Clamp(.52f+.48f*Mathf.Min(salud,Mathf.Min(oxigeno,hidratacion+23))*.01f,.52f,1);
    }

    bool MangueraAlcanza()
    {
        if(!habitat.TieneBase)return tieneManguera;
        Vector3 p=sala.puesto.position-habitat.transform.position-habitat.TuboManguera;
        return tieneManguera&&p.sqrMagnitude<LongitudManguera*LongitudManguera;
    }

    void TomarSuministro(bool usar,Transform vista)
    {
        suministroActual=PaisajeFC.Suministro.Nada;
        if(!habitat.TieneBase||habitat.LlevaAnimal)return;
        var ray=new Ray(vista.position,vista.forward);
        suministroActual=habitat.SuministroCercano(ray,sala.puesto.position-habitat.transform.position,tienePala,tieneMascara,tieneManguera);
        if(!usar||suministroActual==PaisajeFC.Suministro.Nada)return;
        switch(suministroActual)
        {
            case PaisajeFC.Suministro.Pala:
                tienePala=true;CambiarHerramienta(Herramienta.Pala);avisoSuministro="Pala equipada";break;
            case PaisajeFC.Suministro.Mascarilla:
                tieneMascara=true;avisoSuministro="Mascarilla colocada · Reduce el humo respirado";break;
            case PaisajeFC.Suministro.Agua:
                hidratacion=Mathf.Min(100,hidratacion+42);avisoSuministro="Agua bebida · Hidratación "+Mathf.RoundToInt(hidratacion)+" %";break;
            case PaisajeFC.Suministro.Manguera:
                tieneManguera=true;CambiarHerramienta(Herramienta.Agua);avisoSuministro="Manguera conectada a la toma de la base";break;
        }
        habitat.RetirarSuministro(suministroActual);
        relojSuministros=3.5f;
    }

    string NombreSuministro()
    {
        switch(suministroActual)
        {
            case PaisajeFC.Suministro.Pala:return "Recoger pala";
            case PaisajeFC.Suministro.Mascarilla:return "Colocarse mascarilla";
            case PaisajeFC.Suministro.Agua:return "Beber agua";
            case PaisajeFC.Suministro.Manguera:return "Conectar manguera";
            default:return "";
        }
    }
}

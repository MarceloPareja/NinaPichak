using System;
using UnityEngine;

sealed class MisionGuiadaFC
{
    public enum Objetivo { Equipo, Aviso, Rescate, Regreso, Manguera, FrenteCostero, Pala, Zanja, Mirador, Tortuga }
    public static readonly string[] Titulos={"","Defensa del acceso costero","Rescate en el páramo","Cortafuego en la ribera","Rescate insular"};
    public static readonly string[] Resumenes={"","Manguera y control del frente","Preparación y rescate","Zanja y evacuación","Observación y fauna"};
    static readonly Objetivo[][] Itinerarios={
        null,
        new[]{Objetivo.Manguera,Objetivo.Aviso,Objetivo.FrenteCostero,Objetivo.Regreso},
        new[]{Objetivo.Equipo,Objetivo.Aviso,Objetivo.Rescate,Objetivo.Regreso},
        new[]{Objetivo.Pala,Objetivo.Zanja,Objetivo.Rescate,Objetivo.Regreso},
        new[]{Objetivo.Mirador,Objetivo.Aviso,Objetivo.Tortuga,Objetivo.Rescate}
    };

    public readonly int Region;
    public readonly Objetivo[] Pasos;
    public int Completados { get; private set; }
    public Objetivo Actual=>Pasos[Completados];
    public bool Completa=>Completados>=Pasos.Length;
    public float SegundosDeRiesgo { get; private set; }
    public float OxigenoMinimo { get; private set; }=100;

    public MisionGuiadaFC(int region){Region=region;Pasos=Itinerarios[region];}

    public void Actualizar(Func<Objetivo,bool> cumplido)
    {
        while(!Completa&&cumplido(Actual))Completados++;
    }

    public void RegistrarExposicion(float delta,float humo,float calor,float oxigeno)
    {
        if(humo>.42f||calor>.36f)SegundosDeRiesgo+=delta;
        OxigenoMinimo=Mathf.Min(OxigenoMinimo,oxigeno);
    }

    public static string Nombre(Objetivo paso)
    {
        switch(paso)
        {
            case Objetivo.Equipo:return "Equípate en la base";
            case Objetivo.Aviso:return "Solicita apoyo al 911";
            case Objetivo.Rescate:return "Lleva los animales al refugio";
            case Objetivo.Regreso:return "Regresa a la base";
            case Objetivo.Manguera:return "Conecta la manguera";
            case Objetivo.FrenteCostero:return "Intervén en el acceso costero";
            case Objetivo.Pala:return "Recoge la pala";
            case Objetivo.Zanja:return "Abre un tramo de cortafuego";
            case Objetivo.Mirador:return "Llega al mirador seco";
            case Objetivo.Tortuga:return "Pon a salvo a la tortuga";
            default:return "Completa el ejercicio";
        }
    }

    public static string Consejo(Objetivo paso)
    {
        switch(paso)
        {
            case Objetivo.Equipo:return "Sigue el rombo hasta la base y recoge la mascarilla de la repisa.";
            case Objetivo.Aviso:return "Confirma el aviso en el teléfono del ejercicio para solicitar apoyo.";
            case Objetivo.Rescate:return "Sigue al animal marcado. Al cargarlo, el rombo cambia al refugio.";
            case Objetivo.Regreso:return "Entra en la base al terminar para cerrar la misión.";
            case Objetivo.Manguera:return "Busca la toma exterior de la base y conecta la manguera.";
            case Objetivo.FrenteCostero:return "Acércate al acceso marcado y comprueba el estado del frente.";
            case Objetivo.Pala:return "Busca la pala en el soporte junto a la entrada de la base.";
            case Objetivo.Zanja:return "Apunta al suelo en el tramo marcado y mantén pulsado hasta acabar.";
            case Objetivo.Mirador:return "Sigue el rombo hasta el punto de observación en tierra firme.";
            case Objetivo.Tortuga:return "Localiza a la tortuga y entrégala dentro del refugio marcado.";
            default:return "Sigue el objetivo activo del minimapa.";
        }
    }
}

sealed class ResultadoMisionGuiadaFC
{
    public readonly string Estado, Logro, Mejora, Titulo, Region;
    public readonly MisionGuiadaFC.Objetivo[] Pasos;
    public readonly int Completados;
    public readonly float SegundosDeRiesgo, OxigenoMinimo;
    public bool IncluyeRescate=>Array.IndexOf(Pasos,MisionGuiadaFC.Objetivo.Rescate)>=0;

    public ResultadoMisionGuiadaFC(MisionGuiadaFC mision,string region,ResultadoEjercicioFC informe,bool retirada,bool aviso,bool mascarilla)
    {
        Region=region;Titulo=MisionGuiadaFC.Titulos[mision.Region];Pasos=mision.Pasos;
        Estado=mision.Completa?"Misión completada":retirada?"Retirada por exposición":"Misión interrumpida";
        Completados=mision.Completados;SegundosDeRiesgo=mision.SegundosDeRiesgo;OxigenoMinimo=mision.OxigenoMinimo;
        if(mision.Region==1&&informe.Apagadas>0)
            Logro=$"Controlaste {informe.Apagadas} {(informe.Apagadas==1?"sector":"sectores")} con la manguera.";
        else if(mision.Region==1&&Completados>=3)
            Logro="Verificaste el acceso costero con el frente controlado.";
        else if(mision.Region==3&&informe.Tramos>0)
            Logro=$"Abriste {informe.Tramos} {(informe.Tramos==1?"tramo":"tramos")} de cortafuego y entregaste {informe.Rescatados} animales.";
        else if(informe.Rescatados>0)
            Logro=$"Pusiste a salvo {informe.Rescatados} de {informe.Animales} animales. {informe.TrasladosSeguros} traslados tuvieron baja exposición.";
        else if(Completados>0)
            Logro="Objetivo completado · "+MisionGuiadaFC.Nombre(Pasos[Completados-1])+".";
        else if(aviso)
            Logro="Confirmaste el aviso simulado desde el teléfono.";
        else if(mascarilla)
            Logro="Te colocaste la mascarilla en la base.";
        else
            Logro="Iniciaste el ejercicio. El primer destino queda marcado en el minimapa.";

        if(retirada||OxigenoMinimo<35||SegundosDeRiesgo>=12)
            Mejora="Cuando suba la exposición, vuelve a un lugar con aire limpio antes de retomar el objetivo.";
        else if(!mision.Completa)
            Mejora=MisionGuiadaFC.Consejo(mision.Actual);
        else if(informe.Litros>0&&informe.Precision<.55f)
            Mejora="Comprueba que el indicador detecte llamas al alcance antes de mantener abierto el chorro.";
        else if(informe.Rescatados>informe.TrasladosSeguros)
            Mejora="Usa el mapa para comparar una ruta al refugio con menor exposición.";
        else if(mision.Region==1)
            Mejora="Compara tu precisión con la manguera en otra partida y observa cuánto agua llegó al frente.";
        else if(mision.Region==3)
            Mejora="Comprueba en el mapa si tu cortafuego conecta con otro tramo y observa su efecto en el frente.";
        else
            Mejora="Prueba otra ruta al refugio y comprueba si puedes mantener los traslados con baja exposición.";
    }
}

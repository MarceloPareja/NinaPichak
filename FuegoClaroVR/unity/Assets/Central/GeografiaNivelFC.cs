using UnityEngine;

public partial class PaisajeFC
{
    const float RadioVisual = 300f;
    const int ResolucionSuelo = 96;
    RelieveLocalFC datosLocal;
    GeografiaFocoFC geografia;
    float minimoTierra;
    bool tieneAgua;
    Vector2 puntoBarrio;
    float amplitudSenda;
    float giroSenda;
    public Vector2 Inicio { get; private set; }
    public string FuenteRelieve => datosLocal.Fuente;
    public float ElevacionFoco => datosLocal.Elevacion(0,0);

    byte Cobertura(float x,float z)=>geografia?.Cobertura(x,z)??0;
    bool Glaciar(float x,float z)=>Cobertura(x,z)==GeografiaFocoFC.Nieve;
    bool PisoAlpino(float x,float z)=>geografia!=null && datosLocal.Elevacion(x,z)>3700;

    void PrepararGeografia(RelieveLocalFC datos)
    {
        datosLocal=datos;
        minimoTierra=float.MaxValue;
        int secos=0, sumergidos=0;
        for(int z=-220;z<=220;z+=20)
        for(int x=-220;x<=220;x+=20)
        {
            float elev=datos.Elevacion(x,z);
            if(elev>.7f){secos++;minimoTierra=Mathf.Min(minimoTierra,elev);}
            else sumergidos++;
        }
        tieneAgua=(region==1||region==4)&&sumergidos>=3;
        if(secos==0)minimoTierra=datos.Elevacion(0,0);
        else if(!tieneAgua && (region==2||region==3))
        {
            foreach(float altura in datos.Alturas)minimoTierra=Mathf.Min(minimoTierra,altura);
        }
        PrepararArteGeografico();
        amplitudSenda=R(3.2f,9.6f);
        giroSenda=R(-1.15f,1.15f);
        Inicio=BuscarSuelo(Vector2.zero,Radio-18);
        baseClaro=Perfil(Inicio.x,Inicio.y);

        if(entradaPorFoco)
        {
            SituarBarrioDelFoco();
            alturaBarrio=Perfil(puntoBarrio.x,puntoBarrio.y);
            return;
        }

        float esteBarrio=costaAdaptada?R(-36,-20):region==3?R(2,26):R(-27,32);
        var preferido=Inicio+new Vector2(esteBarrio,R(48,85));
        puntoBarrio=BuscarSuelo(Vector2.ClampMagnitude(preferido,Radio-38),Radio-31);
        if(Vector2.Distance(Inicio,puntoBarrio)<23)
        {
            var alterno=BuscarSuelo(Vector2.ClampMagnitude(Inicio+new Vector2(0,-61),Radio-38),Radio-31);
            if(Vector2.Distance(Inicio,alterno)>Vector2.Distance(Inicio,puntoBarrio))puntoBarrio=alterno;
        }
        alturaBarrio = Perfil(puntoBarrio.x,puntoBarrio.y);
    }

    float Perfil(float x,float z)=>AguaGeografica(x,z,RelieveVisible(x,z));

    float RelieveVisible(float x,float z)
    {
        float real=datosLocal.Elevacion(x,z);
        if(region==4)
        {
            // Muestreo adicional sobre la costa para amortiguar picos del DEM.
            float entorno=datosLocal.Elevacion(x-23,z)+datosLocal.Elevacion(x+23,z)
                +datosLocal.Elevacion(x,z-23)+datosLocal.Elevacion(x,z+23);
            real=real*.50f+entorno*.125f;
        }
        if(tieneAgua && real<=.7f) return Mathf.Lerp(-1.5f,.04f,Mathf.InverseLerp(-8,.7f,real));
        float diferencia=tieneAgua?Mathf.Max(0,real-.7f):Mathf.Max(0,real-minimoTierra);
        // Escala monotónica acotada. Conserva los accidentes y facilita caminar.
        float limite=region==4?25:region==2?98:region==3?52:45;
        float escala=region==4?(tieneAgua?.46f:.29f):region==2?.91f:.64f;
        float altura=comprimir(diferencia,escala,limite);
        float baseSeca=tieneAgua?.045f:5.5f;
        float detalle=(Ruido(x,z,28)-.5f)*(region==4?.35f:.85f);
        if(tieneAgua)detalle*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1,12,real));
        return baseSeca+altura+detalle+Cresta(x,z);
    }

    static float comprimir(float diferencia,float escala,float limite)
    {
        return (float)(limite*System.Math.Tanh(diferencia*escala/limite));
    }

    Vector2 BuscarSuelo(Vector2 preferido,float limite)
    {
        Vector2 mejor=preferido;
        float minimo=float.MaxValue;
        for(int anillo=0;anillo<=12;anillo++)
        for(int i=0;i<(anillo==0?1:16);i++)
        {
            float angulo=i*Mathf.PI/8;
            Vector2 candidato=preferido+new Vector2(Mathf.Cos(angulo),Mathf.Sin(angulo))*anillo*6f;
            if(candidato.sqrMagnitude>limite*limite)continue;
            float h=Perfil(candidato.x,candidato.y);
            if(h<.95f)continue;
            float pendiente=Mathf.Abs(Perfil(candidato.x+5,candidato.y)-Perfil(candidato.x-5,candidato.y))
                +Mathf.Abs(Perfil(candidato.x,candidato.y+5)-Perfil(candidato.x,candidato.y-5));
            float costo=anillo*3.8f+pendiente*1.7f;
            if(costo>=minimo)continue;
            minimo=costo;mejor=candidato;
        }
        return mejor;
    }

    float AdaptarEntorno(float x,float z,float suelo)
    {
        if(EnAgua(x,z,suelo))return suelo;
        float distancia=Vector2.Distance(new Vector2(x,z),Inicio);
        float claro=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(7,25,distancia));
        suelo=Mathf.Lerp(suelo,baseClaro,claro*.63f);
        return NivelarBarrio(suelo,x,z);
    }

    public bool EnAgua(float x,float z,float suelo)
    {
        return !SobrePuente(x,z) && ((AguaOceano&&suelo<.25f)||EnCanal(x,z,suelo));
    }

    float RumboEntrada()
    {
        Vector2 rumbo=puntoBarrio-Inicio;
        return Mathf.Atan2(rumbo.x,rumbo.y)*Mathf.Rad2Deg;
    }

    public float OrientacionEntrada => RumboEntrada();
}



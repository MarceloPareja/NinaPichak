using UnityEngine;

public partial class PaisajeFC
{
    bool entradaPorFoco;
    int formaDelPaisaje;
    float rasgo, giroSector, giroBarrio, sesgoSenda;
    Vector2 tierraCosta=Vector2.right, largoCosta=Vector2.up;
    float ladoCanal=1, centroCanal=-47, vaivenCanal=1;

    static readonly string[,] NombresFoco={
        {"","",""},
        {"Bahía de palmeras","Punta costera","Playa de dunas"},
        {"Valle de páramo","Lomas del páramo","Crestas andinas"},
        {"Ribera sinuosa","Valle fluvial","Curva del bosque"},
        {"Isla de lava","Isla de las ensenadas","Punta insular"}
    };

    public string NombreVariante
    {
        get
        {
            if(!entradaPorFoco)return "Mapa original";
            if(region==1&&!costaAdaptada)return tieneAgua?"Litoral del foco":"Interior de Costa";
            if(geografia!=null)
            {
                if(Glaciar(0,0))return "Entorno glaciar";
                if(region==2&&PisoAlpino(0,0))return "Páramo de altura";
                if(region==4)return tieneAgua?"Costa insular":"Interior insular";
            }
            return NombresFoco[region,formaDelPaisaje];
        }
    }

    void PrepararVarianteFoco()
    {
        if(!entradaPorFoco)return;
        // Una secuencia independiente mantiene intacta la generación de las referencias.
        var sector=new System.Random(semilla^0x47A3CD);
        formaDelPaisaje=sector.Next(3);
        rasgo=(float)sector.NextDouble();
        giroSector=(float)sector.NextDouble()*360;
        float angulo=giroSector*Mathf.Deg2Rad;
        tierraCosta=new Vector2(Mathf.Cos(angulo),Mathf.Sin(angulo));
        largoCosta=new Vector2(-tierraCosta.y,tierraCosta.x);
        giroBarrio=giroSector;
        sesgoSenda=(float)sector.NextDouble()*16-8;
        ladoCanal=sector.Next(2)==0?1:-1;
        centroCanal=Mathf.Lerp(-86,-46,(float)sector.NextDouble());
        vaivenCanal=Mathf.Lerp(.71f,1.62f,(float)sector.NextDouble());
    }

    float CostaDelFoco(float distancia)
    {
        float ondulacion=Mathf.Sin(distancia*.032f+faseAgua)*Mathf.Lerp(4,11,rasgo);
        switch(formaDelPaisaje)
        {
            case 0:
                float curva=(distancia-Mathf.Lerp(-27,35,rasgo))/72;
                return -74+50*Mathf.Exp(-curva*curva)+ondulacion;
            case 1:
                float punta=(distancia-Mathf.Lerp(-52,37,rasgo))/58;
                return -54-48*Mathf.Exp(-punta*punta)+ondulacion;
            default:
                return -68+Mathf.Sin(distancia*.020f+faseAgua)*22+ondulacion*.74f;
        }
    }

    float DistanciaALaCosta(float x,float z)
    {
        var p=new Vector2(x,z);
        float largo=Vector2.Dot(p,largoCosta);
        return Vector2.Dot(p,tierraCosta)-LineaCosta(largo);
    }

    Vector2 PuntoDeOrilla(float largo,float adentro)=>tierraCosta*(LineaCosta(largo)+adentro)+largoCosta*largo;

    Vector2 BarrioAPlano(float x,float z)
    {
        if(!entradaPorFoco)return puntoBarrio+new Vector2(x,z);
        float angulo=giroBarrio*Mathf.Deg2Rad;
        float c=Mathf.Cos(angulo),s=Mathf.Sin(angulo);
        return puntoBarrio+new Vector2(x*c+z*s,z*c-x*s);
    }

    void SituarBarrioDelFoco()
    {
        float a=giroSector*Mathf.Deg2Rad;
        var rumbo=new Vector2(Mathf.Sin(a),Mathf.Cos(a));
        if(region==1&&costaAdaptada)
            rumbo=(largoCosta*(rasgo<.5f?-1:1)-tierraCosta*(formaDelPaisaje==0?.31f:.62f)).normalized;
        if(region==3)
            rumbo=new Vector2(-ladoCanal*Mathf.Lerp(.15f,.45f,rasgo),Mathf.Abs(rumbo.y)>.1f?Mathf.Sign(rumbo.y):1).normalized;

        float distancia=Mathf.Lerp(54,91,rasgo);
        Vector2 mejor=BuscarSuelo(Inicio+rumbo*distancia,Radio-34);
        float mejorCosto=float.PositiveInfinity;
        for(int i=0;i<12;i++)
        {
            int paso=(i==0?0:(i+1)/2)*(i%2==0?-1:1);
            float angulo=paso*(Mathf.PI/6);
            Vector2 eje=new Vector2(rumbo.x*Mathf.Cos(angulo)-rumbo.y*Mathf.Sin(angulo),rumbo.x*Mathf.Sin(angulo)+rumbo.y*Mathf.Cos(angulo));
            Vector2 centro=BuscarSuelo(Vector2.ClampMagnitude(Inicio+eje*distancia,Radio-37),Radio-33);
            if((centro-Inicio).sqrMagnitude<33*33)continue;
            puntoBarrio=centro;
            float h=Perfil(centro.x,centro.y);
            float costo=i*6f,anterior=baseClaro;
            for(int n=1;n<=11;n++)
            {
                var p=Senda(n/12f);
                float piso=Perfil(p.x,p.y);
                if(piso<.6f||EnAgua(p.x,p.y,piso))costo+=125;
                costo+=Mathf.Max(0,Mathf.Abs(piso-anterior)-2.8f)*1.2f;
                anterior=piso;
            }
            for(int n=0;n<8;n++)
            {
                float arco=n*Mathf.PI/4;
                var lote=centro+new Vector2(Mathf.Cos(arco),Mathf.Sin(arco))*15f;
                float piso=Perfil(lote.x,lote.y);
                costo+=Mathf.Abs(h-piso)*.56f;
                if(piso<.7f||EnAgua(lote.x,lote.y,piso))costo+=55;
            }
            if(costo>=mejorCosto)continue;
            mejorCosto=costo;mejor=centro;
        }
        puntoBarrio=mejor;
        var acceso=puntoBarrio-Inicio;
        giroBarrio=Mathf.Atan2(acceso.x,acceso.y)*Mathf.Rad2Deg+Mathf.Lerp(-31,42,rasgo);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

// Modelo de ejercicio. El tiempo y las tasas están ajustados para una partida.
sealed class PropagacionFC
{
    public const int Lado=51;
    public const float Paso=2*PaisajeFC.Radio/Lado;
    public const float Intervalo=.5f;
    const float TransferenciaEntreSectores=1.08f;
    const int Total=Lado*Lado;
    readonly float[] reserva=new float[Total], capacidad=new float[Total], calor=new float[Total], aporte=new float[Total], altura=new float[Total], vigor=new float[Total];
    readonly float[] aportePrincipal=new float[Total];
    readonly float[] tiempoArdiendo=new float[Total];
    readonly byte[] estado=new byte[Total];
    readonly byte[] conexiones=new byte[Total];
    readonly float[] agua=new float[Total];
    readonly bool[] alcanzada=new bool[Total], apagadaPorJugador=new bool[Total];
    readonly int[] zanjas=new int[Total*8];
    readonly HashSet<int> tramosConEfecto=new HashSet<int>();
    static readonly Vector2Int[] Vecinos={
        new Vector2Int(-1,0),new Vector2Int(1,0),new Vector2Int(0,-1),new Vector2Int(0,1),
        new Vector2Int(-1,-1),new Vector2Int(-1,1),new Vector2Int(1,-1),new Vector2Int(1,1)
    };

    public int Activas { get; private set; }
    public int Afectadas { get; private set; }
    public int ApagadasPorJugador { get; private set; }
    public int ZanjasConEfecto=>tramosConEfecto.Count;
    public int Origen { get; }
    float humedadCombustible=.42f;

    public PropagacionFC(Vector2 origen,Func<Vector2,float> elevacion,Func<Vector2,float,float> combustible)
    {
        for(int i=0;i<Total;i++)
        {
            Vector2 p=Posicion(i);
            altura[i]=elevacion(p);
            capacidad[i]=reserva[i]=combustible(p,altura[i]);
        }
        Origen=Indice(origen);
        capacidad[Origen]=reserva[Origen]=Mathf.Max(.65f,reserva[Origen]);
        for(int i=0;i<Total;i++)
        {
            if(capacidad[i]<=.035f)continue;
            int x=i%Lado,z=i/Lado;
            for(int vecino=0;vecino<Vecinos.Length;vecino++)
            {
                var v=Vecinos[vecino];
                int a=x+v.x,b=z+v.y;
                if(a<0||b<0||a>=Lado||b>=Lado||capacidad[a+b*Lado]<=.035f)continue;
                var mitad=Posicion(i)+(Vector2)v*(Paso*.5f);
                if(combustible(mitad,elevacion(mitad))>.035f)conexiones[i]|=(byte)(1<<vecino);
            }
        }
        estado[Origen]=1;
        vigor[Origen]=1;
        alcanzada[Origen]=true;
        Activas=Afectadas=1;
    }

    public static int Indice(Vector2 p)
    {
        int x=Mathf.Clamp(Mathf.FloorToInt((p.x+PaisajeFC.Radio)/Paso),0,Lado-1);
        int z=Mathf.Clamp(Mathf.FloorToInt((p.y+PaisajeFC.Radio)/Paso),0,Lado-1);
        return x+z*Lado;
    }

    public static Vector2 Posicion(int i)=>new Vector2(((i%Lado)+.5f)*Paso-PaisajeFC.Radio,((i/Lado)+.5f)*Paso-PaisajeFC.Radio);
    public bool Arde(int i)=>estado[i]==1;
    public float Intensidad(int i)=>estado[i]==1?vigor[i]*Mathf.Clamp01(reserva[i]/Mathf.Max(.01f,capacidad[i])+.18f):0;
    public float Quemado(int i)=>!alcanzada[i]?0:Mathf.Clamp01(1-reserva[i]/Mathf.Max(.01f,capacidad[i]));
    public float Cota(int i)=>altura[i];

    public bool AplicarAgua(int i,float dosis,bool delJugador=true)
    {
        if(i<0||i>=Total||dosis<=0||capacidad[i]<=.035f)return false;
        agua[i]=Mathf.Min(1,agua[i]+dosis*.85f);
        calor[i]=Mathf.Max(0,calor[i]-dosis);
        if(estado[i]!=1)return false;
        vigor[i]=Mathf.Max(0,vigor[i]-dosis);
        if(vigor[i]>.065f)return true;
        estado[i]=reserva[i]>.035f?(byte)0:(byte)2;
        Activas--;
        if(delJugador&&!apagadaPorJugador[i]){apagadaPorJugador[i]=true;ApagadasPorJugador++;}
        return true;
    }

    public bool ZanjaPuedeCortar(TramoZanjaFC tramo)=>ProcesarZanja(tramo,false)>0;
    public int AñadirZanja(TramoZanjaFC tramo)=>ProcesarZanja(tramo,true);

    int ProcesarZanja(TramoZanjaFC tramo,bool registrar)
    {
        int borde=tramo.Vertical?tramo.X:tramo.Z, inicio=tramo.Vertical?tramo.Z:tramo.X;
        if(borde<1||borde>=Lado||inicio<0||inicio>=Lado)return 0;
        int cantidad=0;
        for(int a=Mathf.Max(0,inicio-1);a<=Mathf.Min(Lado-1,inicio+1);a++)
        for(int b=Mathf.Max(0,a-1);b<=Mathf.Min(Lado-1,a+1);b++)
        {
            int cruce=a+b+1;
            if(cruce<2*inicio||cruce>2*(inicio+1))continue;
            int izquierda=tramo.Vertical?borde-1+a*Lado:a+(borde-1)*Lado;
            int derecha=tramo.Vertical?borde+b*Lado:b+borde*Lado;
            var sentido=new Vector2Int(derecha%Lado-izquierda%Lado,derecha/Lado-izquierda/Lado);
            int salida=Array.IndexOf(Vecinos,sentido),regreso=Array.IndexOf(Vecinos,-sentido);
            if(((conexiones[izquierda]&(1<<salida))==0&&(conexiones[derecha]&(1<<regreso))==0)||zanjas[izquierda*8+salida]!=0)continue;
            cantidad++;
            if(registrar)
            {
                zanjas[izquierda*8+salida]=tramo.Clave;
                zanjas[derecha*8+regreso]=tramo.Clave;
            }
        }
        return cantidad;
    }

    public void Avanzar(Vector2 viento,float humedad,float lluvia,float grados)
    {
        float objetivo=Mathf.Clamp01(humedad*.78f+lluvia*.33f);
        humedadCombustible=Mathf.Lerp(humedadCombustible,objetivo,Intervalo*(lluvia>.1f?.12f:.053f));
        float humedo=humedadCombustible;
        float seco=Mathf.Clamp01(1-humedo+(grados-20)*.009f);
        float potencia=Mathf.Clamp(viento.magnitude/12,0,1.3f);
        Vector2 direccion=viento.normalized;
        Array.Clear(aporte,0,aporte.Length);
        Array.Clear(aportePrincipal,0,aportePrincipal.Length);
        for(int i=0;i<Total;i++)
        {
            if(estado[i]!=1)continue;
            int x=i%Lado,z=i/Lado;
            float tiempo=tiempoArdiendo[i]+=Intervalo;
            // El núcleo ya está establecido. Cada nuevo sector tarda en desarrollar su propio frente.
            float desarrollo=i==Origen
                ?Mathf.Lerp(.34f,1,Mathf.SmoothStep(0,1,Mathf.InverseLerp(6,22,tiempo)))
                :Mathf.Lerp(.10f,1,Mathf.SmoothStep(0,1,Mathf.InverseLerp(9,31,tiempo)));
            float energia=(.069f+.154f*seco)*Intensidad(i)*desarrollo*(1-lluvia*.38f);
            for(int vecino=0;vecino<Vecinos.Length;vecino++)
            {
                if((conexiones[i]&(1<<vecino))==0)continue;
                var v=Vecinos[vecino];
                int destino=x+v.x+(z+v.y)*Lado;
                if(estado[destino]!=0||reserva[destino]<=.035f)continue;
                int zanja=zanjas[i*8+vecino];
                if(zanja!=0)
                {
                    if(energia>.035f)tramosConEfecto.Add(zanja);
                    continue;
                }
                Vector2 rumbo=v;
                float distancia=rumbo.magnitude;
                float empuje=Vector2.Dot(rumbo/distancia,direccion)*potencia;
                float pendiente=(altura[destino]-altura[i])/(Paso*distancia);
                float ventaja=Mathf.Clamp(1+empuje*.91f+pendiente*.66f,.24f,2.8f);
                // La carga define cuánto dura la combustión. Una cubierta ligera también puede prender.
                float receptividad=Mathf.Lerp(.48f,1,Mathf.Sqrt(Mathf.Clamp01(reserva[destino])));
                float transferencia=energia*ventaja*receptividad*(1-agua[destino]*.94f)/distancia*TransferenciaEntreSectores;
                aporte[destino]+=transferencia;
                aportePrincipal[destino]=Mathf.Max(aportePrincipal[destino],transferencia);
            }
        }

        int vivas=0;
        for(int i=0;i<Total;i++)
        {
            agua[i]=Mathf.Max(0,agua[i]-Intervalo*.030f);
            if(estado[i]==1)
            {
                vigor[i]=Mathf.Clamp01(vigor[i]+Intervalo*(.074f*seco-lluvia*(.028f+.042f*humedo)));
                float consumo=(.0051f+.0077f*seco)*Mathf.Lerp(.40f,1,capacidad[i]);
                float actividad=Mathf.Lerp(.54f,1,Mathf.InverseLerp(0,22,tiempoArdiendo[i]));
                reserva[i]-=Intervalo*consumo*vigor[i]*actividad;
                if(reserva[i]<=.018f){reserva[i]=0;estado[i]=2;}
                else if(vigor[i]<.07f)estado[i]=2;
                else vivas++;
            }
            else if(estado[i]==0 && reserva[i]>.035f)
            {
                // Los sectores superpuestos comparten superficie de contacto.
                float entrada=Mathf.Min(aporte[i],aportePrincipal[i]*1.36f);
                float enfriamiento=(.016f+.073f*humedo+.046f*lluvia)*calor[i]+.008f;
                calor[i]=Mathf.Max(0,calor[i]+(entrada-enfriamiento)*Intervalo);
                if(calor[i]>=.77f+.57f*humedo+lluvia*.20f+agua[i]*.75f)
                {
                    estado[i]=1;vigor[i]=.73f;tiempoArdiendo[i]=0;vivas++;
                    if(!alcanzada[i]){alcanzada[i]=true;Afectadas++;}
                }
            }
        }
        Activas=vivas;
    }
}

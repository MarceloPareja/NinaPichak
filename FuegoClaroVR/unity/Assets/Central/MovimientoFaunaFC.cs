using UnityEngine;

public partial class PaisajeFC
{
    void ActualizarAnimalLibre(AnimalRescate a,float delta,bool recalcular)
    {
        bool asustadoAntes=a.alerta>0;
        a.alerta=Mathf.Max(0,a.alerta-delta);
        a.reaccion=Mathf.Max(0,a.reaccion-delta);
        a.pausa=Mathf.Max(0,a.pausa-delta);
        if(asustadoAntes&&a.alerta<=0)
        {
            a.origen=a.punto;a.destino=a.punto;a.pausa=.85f;
        }
        if(recalcular||a.buscarRumbo)
        {
            if(!a.rescatado&&FrenteCercano(a.punto,19f,out Vector2 llama))
            {
                if(!asustadoAntes)
                {
                    a.reaccion=.29f;
                    a.pausa=0;
                }
                a.alerta=1.31f;
                a.destino=RumboDeHuida(a,llama);
                Vector2 mira=llama-a.punto;
                var frente=a.modelo.transform.forward;
                a.mirada=Mathf.Clamp(Vector2.SignedAngle(new Vector2(frente.x,frente.z),mira),-42,42);
            }
            else if(a.alerta<=0)
            {
                if(a.pausa<=0&&(a.buscarRumbo||(a.destino-a.punto).sqrMagnitude<.17f))
                    a.destino=BuscarPaseo(a);
                a.mirada=0;
            }
            a.buscarRumbo=false;
        }

        Vector2 direccion=a.destino-a.punto;
        float deseada=0;
        if(a.reaccion<=0&&a.pausa<=0&&direccion.sqrMagnitude>.17f)
            deseada=a.alerta>0?VelocidadHuida(a.tipo):VelocidadPaseo(a.tipo);
        a.velocidad=Mathf.MoveTowards(a.velocidad,deseada,delta*(a.alerta>0?4.9f:2.5f));
        float avance=AvanzarFauna(a,direccion,delta);
        float mirar=a.reaccion>0?a.mirada:a.alerta>0?a.mirada*.31f:0;
        a.modelo.Pose(delta,avance,a.alerta>0,0,a.rescatado,mirar);
    }

    static float VelocidadPaseo(AnimalFC a)
    {
        return a==AnimalFC.Tortuga?.31f:a==AnimalFC.Iguana?.52f:a==AnimalFC.Pinzon?.68f
            :a==AnimalFC.Conejo?.94f:a==AnimalFC.Llama?1.03f:.82f;
    }

    static float VelocidadHuida(AnimalFC a)
    {
        return a==AnimalFC.Tortuga?.68f:a==AnimalFC.Iguana?1.79f:a==AnimalFC.Pinzon?1.72f
            :a==AnimalFC.Conejo?2.46f:a==AnimalFC.Perro?2.53f:2.17f;
    }

    Vector2 RumboDeHuida(AnimalRescate animal,Vector2 llama)
    {
        Vector2 desde=animal.punto;
        Vector2 lejos=(desde-llama).normalized;
        if(lejos.sqrMagnitude<.04f)lejos=(centroResguardo-desde).normalized;
        Vector2 mejor=desde;
        float mejorValor=float.NegativeInfinity;
        for(int j=0;j<2;j++)
        for(int k=0;k<11;k++)
        {
            float giro=(k==0?0:(k+1)/2*(k%2==0?-1:1))*27f;
            Vector2 direccion=RotarRumbo(lejos,giro);
            Vector2 destino=desde+direccion*(j==0?6.2f:2.8f);
            if(!TrayectoFauna(desde,destino,false))continue;
            float valor=Vector2.Distance(destino,llama)-Vector2.Distance(desde,llama);
            if(FrenteCercano(destino,14f,out Vector2 otra))
                valor-=Mathf.Max(0,12f-Vector2.Distance(destino,otra))*.47f;
            float regreso=(centroResguardo-desde).magnitude-(centroResguardo-destino).magnitude;
            valor+=regreso*.13f-Mathf.Abs(giro)*.013f;
            if((destino-animal.origen).sqrMagnitude>40*40)valor-=5.8f;
            if(valor<=mejorValor)continue;
            mejorValor=valor;mejor=destino;
        }
        return mejor;
    }

    Vector2 BuscarPaseo(AnimalRescate animal)
    {
        float fase=relojFauna*.67f+animal.fase;
        for(int i=0;i<9;i++)
        {
            float a=fase+i*2.39996f;
            float alcance=animal.rescatado?1.25f:2.65f+(i%3)*.58f;
            Vector2 p=animal.origen+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*alcance;
            if((p-animal.punto).sqrMagnitude<.32f||!TrayectoFauna(animal.punto,p,animal.rescatado))continue;
            if(FrenteCercano(p,14f,out _))continue;
            return p;
        }
        animal.pausa=1.1f;
        return animal.punto;
    }

    bool TrayectoFauna(Vector2 desde,Vector2 hasta,bool rescatado)
    {
        float paso=(hasta-desde).magnitude;
        int segmentos=Mathf.Max(1,Mathf.CeilToInt(paso/.85f));
        float antes=PisoCaminar(desde.x,desde.y);
        for(int j=1;j<=segmentos;j++)
        {
            var p=Vector2.Lerp(desde,hasta,j/(float)segmentos);
            float h=PisoCaminar(p.x,p.y);
            if(!TierraParaAnimal(p,h)||Mathf.Abs(h-antes)>.86f||(rescatado&&!EnResguardo(p,-.34f)))return false;
            antes=h;
        }
        return true;
    }

    float AvanzarFauna(AnimalRescate a,Vector2 direccion,float delta)
    {
        if(delta<=0||a.velocidad<.03f||direccion.sqrMagnitude<.05f)return 0;
        Vector2 nuevo=Vector2.MoveTowards(a.punto,a.destino,delta*a.velocidad);
        float h=PisoCaminar(nuevo.x,nuevo.y);
        if(!TierraParaAnimal(nuevo,h)||Mathf.Abs(PisoCaminar(a.punto.x,a.punto.y)-h)>delta*a.velocidad*1.23f+.03f
            ||(a.rescatado&&!EnResguardo(nuevo,-.21f)))
        {
            a.buscarRumbo=true;a.velocidad=0;
            return 0;
        }
        float velocidad=(nuevo-a.punto).magnitude/delta;
        a.punto=nuevo;
        var t=a.modelo.transform;
        t.localPosition=new Vector3(nuevo.x,h,nuevo.y);
        var giro=Quaternion.LookRotation(new Vector3(direccion.x,0,direccion.y));
        t.localRotation=Quaternion.Slerp(t.localRotation,giro,1-Mathf.Exp(-delta*(a.alerta>0?10:6.5f)));
        if((a.destino-nuevo).sqrMagnitude<.17f&&a.alerta<=0)
            a.pausa=.76f+1.45f*(.5f+.5f*Mathf.Sin(relojFauna*2.2f+a.fase));
        return velocidad;
    }

    static Vector2 RotarRumbo(Vector2 rumbo,float grados)
    {
        float a=grados*Mathf.Deg2Rad,c=Mathf.Cos(a),s=Mathf.Sin(a);
        return new Vector2(c*rumbo.x-s*rumbo.y,s*rumbo.x+c*rumbo.y);
    }
}

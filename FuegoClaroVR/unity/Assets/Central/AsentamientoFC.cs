using System.Collections.Generic;
using UnityEngine;

public partial class PaisajeFC
{
    float alturaBarrio;
    readonly List<Rect> huellas = new List<Rect>();
    public bool EnEdificio(float x, float z)
    {
        var punto = new Vector2(x,z);
        foreach (var area in huellas) if (area.Contains(punto)) return true;
        return false;
    }

    float NivelarBarrio(float suelo, float x, float z)
    {
        float d = (new Vector2(x,z)-puntoBarrio).magnitude;
        float mezcla = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(19, 34, d));
        return Mathf.Lerp(suelo, alturaBarrio, mezcla*.66f);
    }

    void Asentamiento()
    {
        bool urbano = (region == 1 || region == 4) && R(0,1)>.21f;
        if(entradaPorFoco&&region==1)
            urbano=formaDelPaisaje==1||(formaDelPaisaje==2&&rasgo>.40f);
        Color pavimento = urbano ? new Color(.23f,.273f,.29f) : new Color(.47f,.34f,.21f);
        CaminoBarrio(-22,22,-2.4f,2.4f,pavimento);
        if (urbano)
        {
            for(int x=-20;x<20;x+=4)
                CaminoBarrio(x,x+1.7f,-.065f,.065f,new Color(.87f,.67f,.20f),.055f);
            CaminoBarrio(-22,22,-3.6f,-2.4f,new Color(.46f,.49f,.50f));
            CaminoBarrio(-22,22,2.4f,3.6f,new Color(.46f,.49f,.50f));
        }
        int filas = region == 3 || R(0,1)<.20f ? 1 : 2;
        for (int fila=0; fila<filas; fila++)
        for (int parcela=0; parcela<3; parcela++)
        {
            float x = -11.4f+parcela*11.4f+R(-.45f,.45f);
            float z = fila == 0 ? 8.4f : -9.1f;
            if(parcela==1) x += fila==0 ? 5.7f : -5.7f;
            if(entradaPorFoco)
            {
                x+=(formaDelPaisaje-1)*1.7f*(parcela-1);
                z+=(parcela%2==0?1:-1)*(rasgo-.30f)*3.4f;
            }
            Vector3 pie = SueloVisual(BarrioAPlano(x,z));
            if (pie.y<.72f || CercaSenda(pie.x,pie.z,3.25f)) continue;
            bool edificio = urbano && fila == 0 && (region == 1 || parcela == 2);
            if(edificio)
                EdificioBarrio(pie, parcela==1?3:2, fila==0);
            else
                ViviendaBlender(pie,R(4.1f,5.3f),(fila==0?0:180)+giroBarrio);
        }
        for(int lado=-1; lado<=1; lado+=2)
        {
            Vector3 p=SueloVisual(BarrioAPlano(lado*20,4.4f));
            if(p.y<.64f)continue;
            if(urbano)
            {
                Bloque(p+Vector3.up*2,new Vector3(.16f,4,.16f),new Color(.12f,.18f,.21f));
                Bloque(p+new Vector3(0,3.8f,-.48f),new Vector3(.20f,.16f,1.05f),new Color(.16f,.22f,.24f));
                Bloque(p+new Vector3(0,3.71f,-.83f),new Vector3(.33f,.075f,.35f),new Color(.95f,.75f,.38f));
            }
            else
            {
                for(int i=0;i<5;i++) Bloque(p+new Vector3(0,.55f,1.5f*i),new Vector3(.15f,1.1f,.15f),Madera);
                Bloque(p+new Vector3(0,.61f,3),new Vector3(.13f,.15f,6.1f),Madera);
            }
        }
    }

    void CaminoBarrio(float x0,float x1,float z0,float z1,Color color,float altura=.042f)
    {
        for(float x=x0;x<x1-.001f;x+=2f)
        {
            float siguiente=Mathf.Min(x+2,x1);
            Vector3 a=SueloVisual(BarrioAPlano(x,z0)),b=SueloVisual(BarrioAPlano(x,z1));
            Vector3 c=SueloVisual(BarrioAPlano(siguiente,z0)),d=SueloVisual(BarrioAPlano(siguiente,z1));
            if(Mathf.Min(a.y,b.y,c.y,d.y)<.25f)continue;
            var elevacion=Vector3.up*altura;
            Tri(a+elevacion,b+elevacion,c+elevacion,color);
            Tri(c+elevacion,b+elevacion,d+elevacion,color*.96f);
        }
    }

    void EdificioBarrio(Vector3 pie,int pisos,bool haciaSur)
    {
        ConstruirInterior(pie,5.8f,5.5f,2.83f,(haciaSur?0:180)+giroBarrio,pisos);
        float a=giroBarrio*Mathf.Deg2Rad,c=Mathf.Abs(Mathf.Cos(a)),s=Mathf.Abs(Mathf.Sin(a));
        float x=2.98f*c+2.75f*s,z=2.98f*s+2.75f*c;
        huellas.Add(new Rect(pie.x-x,pie.z-z,2*x,2*z));
    }

    void ViviendaBlender(Vector3 pie,float altura,float giro)
    {
        ConstruirInterior(pie,altura*1.04f,altura*.99f,Mathf.Max(2.52f,altura*.54f),giro,1);
        float radio=altura*.68f;
        huellas.Add(new Rect(pie.x-radio,pie.z-radio,2*radio,2*radio));
    }
}





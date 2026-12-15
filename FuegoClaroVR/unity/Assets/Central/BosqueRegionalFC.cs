using UnityEngine;

public partial class PaisajeFC
{
    static readonly Color VerdePaloSanto = new Color(.255f,.46f,.20f);
    public int ArbolesBosque { get; private set; }

    void PlantarBosque()
    {
        float paso = region == 3 ? 10.1f : region == 4 ? 9.5f : 11f;
        int frondososBlender = region == 3 ? 12 : 9;
        const float alcance = Radio + 54;
        for (float z = -alcance; z < alcance; z += paso)
        for (float x = -alcance; x < alcance; x += paso)
        {
            var lugar = new Vector2(x + R(-4.4f,4.4f), z + R(-4.4f,4.4f));
            float radio2 = lugar.sqrMagnitude;
            if (radio2 > alcance * alcance || (lugar - Inicio).sqrMagnitude < 14 * 14
                || (lugar - puntoBarrio).sqrMagnitude < 20 * 20) continue;
            if (EnEdificio(lugar.x,lugar.y) || CercaSenda(lugar.x,lugar.y,4.6f) || EnClaroFuego(lugar,7.2f) || EnResguardo(lugar,1.2f)) continue;
            Vector3 p = SueloVisual(lugar);
            if (p.y < .72f || EnAgua(p.x,p.z,p.y)) continue;
            byte cubierta=Cobertura(p.x,p.z);
            if(cubierta==GeografiaFocoFC.Nieve)continue;
            float mancha = Ruido(p.x,p.z,36);
            float pendiente = Mathf.Abs(Piso(p.x+3,p.z)-p.y)+Mathf.Abs(Piso(p.x,p.z+3)-p.y);
            bool cercano = (lugar-Inicio).sqrMagnitude < 81*81 || CercaSenda(p.x,p.z,22);
            float planta = R(0,1), giro = R(0,2*Mathf.PI);
            bool vegetacionDeAltura=PisoAlpino(p.x,p.z)&&cubierta!=GeografiaFocoFC.Bosque;
            if (vegetacionDeAltura || (region == 2 && (p.y > baseClaro+36 || pendiente > 4.7f || mancha < .42f)))
            {
                if(radio2 < Radio*Radio && planta < .58f && cubierta!=GeografiaFocoFC.SueloDesnudo)
                {
                    vegetalActual=new Vector4(p.x,p.y,p.z,1);
                    Mata(p,R(.59f,1.21f),cercano?10:6);
                    vegetalActual=default;
                }
                continue;
            }
            if (region == 4 && (p.y < 2.2f || planta < .21f))
            {
                if (p.y > 1.18f && mancha > .39f && planta < .61f) CactusIsla(p,R(1.5f,3.2f),giro);
                else Volumen(p,R(.45f,1.53f),R(.24f,.61f),giro,new Color(.25f,.23f,.22f));
                continue;
            }
            float densidad=Mathf.Lerp(.35f,1f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.26f,.68f,mancha)));
            switch(cubierta)
            {
                case GeografiaFocoFC.Bosque:densidad=Mathf.Max(densidad,.77f);break;
                case GeografiaFocoFC.Pastos:case GeografiaFocoFC.Cultivos:densidad*=.41f;break;
                case GeografiaFocoFC.SueloDesnudo:case GeografiaFocoFC.Urbano:densidad*=.19f;break;
            }
            if (planta > densidad) continue;

            p.y -= .12f;
            ArbolesBosque++;
            float altura = region == 3 ? R(7.5f,16.4f) : region == 4 ? R(3.8f,7.9f) : R(4.5f,10.5f);
            vegetalActual=new Vector4(p.x,p.y,p.z,2);
            if ((region == 1 && (p.y<3.5f || planta<.18f)) || (region == 3 && planta<.12f))
                Palmera(p,altura,giro);
            else if (region == 2 && cercano && planta < .39f)
                ColocarModelo(ModeloBlender.PinoBlender,p,altura,giro*Mathf.Rad2Deg);
            else if (region != 4 && cercano && planta>.2f && frondososBlender>0)
            {
                ColocarModelo(ModeloBlender.ArbolBlender,p,altura,giro*Mathf.Rad2Deg);
                frondososBlender--;
            }
            else Arbol(p,altura,giro,region==2 && planta<.76f,cercano);
            vegetalActual=default;

            if (cercano && mancha>.43f)
            {
                Vector3 sotobosque=SueloVisual(p.x+Mathf.Cos(giro)*2.2f,p.z+Mathf.Sin(giro)*2.2f);
                if(sotobosque.y>.68f&&!CercaSenda(sotobosque.x,sotobosque.z,2.2f)
                    &&!EnEdificio(sotobosque.x,sotobosque.z)&&!EnAgua(sotobosque.x,sotobosque.z,sotobosque.y))
                {
                    vegetalActual=new Vector4(sotobosque.x,sotobosque.y,sotobosque.z,1);
                    if(region==2)Mata(sotobosque,R(.51f,.88f),8);
                    else if(region==4)CactusIsla(sotobosque,R(1.0f,1.9f),giro);
                    else Helecho(sotobosque,R(.6f,1.4f));
                    vegetalActual=default;
                }
            }
        }
    }

    void CactusIsla(Vector3 pie, float alto, float giro)
    {
        SombraVegetal(pie,alto*.44f);
        Color verde=new Color(.25f,.57f,.30f);
        var eje=new Vector3(Mathf.Cos(giro),0,Mathf.Sin(giro));
        var arriba=pie+Vector3.up*(alto*.37f);
        Segmento(pie,arriba,alto*.064f,alto*.044f,5,new Color(.37f,.30f,.20f));
        CopaFacetada(arriba+Vector3.up*alto*.18f,alto*.22f,alto*.31f,giro,verde,.31f,6);
        for(int lado=-1;lado<=1;lado+=2)
        {
            Vector3 rama=arriba+eje*(lado*alto*.24f)+Vector3.up*(alto*(lado==1?.32f:.20f));
            Segmento(arriba,rama,alto*.044f,alto*.028f,5,verde*.78f);
            CopaFacetada(rama+Vector3.up*alto*.13f,alto*.145f,alto*.215f,giro,verde*(lado==1?1.10f:.85f),.29f,5);
            if(lado==1 && alto>2.1f)
                Volumen(rama+Vector3.up*alto*.35f,alto*.052f,alto*.045f,giro,new Color(.90f,.47f,.13f));
        }
    }
}

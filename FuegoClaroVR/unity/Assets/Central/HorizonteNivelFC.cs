using UnityEngine;

public partial class PaisajeFC
{
    void HorizonteRegional(Color tierra)
    {
        const int lados=144, anillos=6;
        const float fondo=545;
        for(int i=0;i<lados;i++)
        {
            float a=i*Mathf.PI*2/lados,b=(i+1)*Mathf.PI*2/lados;
            var u=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            var v=new Vector2(Mathf.Cos(b),Mathf.Sin(b));
            float hu=Altura(u.x*(RadioVisual-1.2f),u.y*(RadioVisual-1.2f))-.08f;
            float hv=Altura(v.x*(RadioVisual-1.2f),v.y*(RadioVisual-1.2f))-.08f;
            float fondoU=hu>0?hu*.65f:hu,fondoV=hv>0?hv*.65f:hv;
            for(int j=0;j<anillos;j++)
            {
                float t=j/(float)anillos,s=(j+1f)/anillos;
                float ra=Mathf.Lerp(RadioVisual-2.2f,fondo,t),rb=Mathf.Lerp(RadioVisual-2.2f,fondo,s);
                var p=new Vector3(u.x*ra,Mathf.Lerp(hu,fondoU,t),u.y*ra);
                var q=new Vector3(v.x*ra,Mathf.Lerp(hv,fondoV,t),v.y*ra);
                var r=new Vector3(u.x*rb,Mathf.Lerp(hu,fondoU,s),u.y*rb);
                var w=new Vector3(v.x*rb,Mathf.Lerp(hv,fondoV,s),v.y*rb);
                Color col=AguaOceano&&Mathf.Min(hu,hv)<1.6f?new Color(.70f,.59f,.39f):tierra;
                Tri(p,q,r,col);Tri(q,w,r,col);
            }
        }
    }
}



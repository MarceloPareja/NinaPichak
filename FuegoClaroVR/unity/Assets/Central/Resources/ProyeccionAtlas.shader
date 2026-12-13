Shader "FuegoClaro/ProyeccionAtlas"
{
    Properties
    {
        _Placa ("Placa de proyección",Float)=0
        _Riesgo ("Capa de riesgo",Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _Placa,_Riesgo;
            struct A {float4 pos:POSITION; half4 color:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V {float4 pos:SV_POSITION;half3 color:COLOR;float2 uv:TEXCOORD0;float2 plano:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
            V vert(A a)
            {
                V o;UNITY_SETUP_INSTANCE_ID(a);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(a.pos.xyz);o.color=a.color.rgb;o.uv=a.uv;o.plano=a.pos.xz;return o;
            }
            float trama(float2 p,float paso)
            {
                float2 u=p*paso;
                float2 d=abs(frac(u+.5)-.5);
                return 1-min(smoothstep(.012,max(.026,fwidth(u.x)),d.x),smoothstep(.012,max(.026,fwidth(u.y)),d.y));
            }
            half4 frag(V i):SV_Target
            {
                if(_Placa>.5)
                {
                    float2 p=i.uv, borde=min(p,1-p);
                    float eje=trama(p,12)*.27+trama(p,4)*.45;
                    float bisel=1-smoothstep(.005,.013,min(borde.x,borde.y));
                    float escaner=exp(-abs(p.y-frac(_Time.y*.045))*25)*.26;
                    half3 baseCol=half3(.018,.059,.086)+half3(.05,.16,.20)*(eje+escaner);
                    return half4(baseCol+half3(.11,.48,.53)*bisel,1);
                }
                float altura=max(0,i.uv.x);
                float relieve=sqrt(saturate(altura/5750));
                float luz=saturate(dot(i.color,half3(.33,.48,.19))*1.35);
                half3 terreno=lerp(half3(.048,.35,.38),half3(.31,.85,.78),relieve)*( .63+.50*luz);
                terreno=lerp(terreno,i.color*.86+half3(.023,.041,.06),_Riesgo);
                float f=altura/340, d=abs(frac(f+.5)-.5);
                float linea=(1-smoothstep(.024,max(.046,fwidth(f)*.83),d))*step(28,altura);
                float rejilla=trama(i.plano,6);
                float banda=exp(-abs(frac(i.plano.y*.24-_Time.y*.029)-.5)*22)*.25;
                terreno+=half3(.19,.35,.33)*(linea*.34+rejilla*.11+banda*.22);
                return half4(terreno,1);
            }
            ENDHLSL
        }
    }
}

Shader "FuegoClaro/FuegoFacetas"
{
    Properties
    {
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Origen", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destino", Float) = 0
        [Toggle] _ZWrite ("Escribir profundidad", Float) = 1
        _Viento ("Viento hacia XZ", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+6" }
        Pass
        {
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _Viento;
            struct Entrada
            {
                float4 pos:POSITION;
                half4 color:COLOR;
                float4 control:TEXCOORD0;
                float3 centro:TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Salida
            {
                float4 pos:SV_POSITION;
                half4 color:COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Salida vert(Entrada v)
            {
                Salida o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p=v.pos.xyz;
                float tipo=v.control.x, y=v.control.y, fase=v.control.z, alcance=v.control.w;
                o.color=v.color;
                if(tipo<0.5)
                {
                    float llama=sin(_Time.y*7.1+fase)*.14+sin(_Time.y*12.3+fase*2)*.05;
                    p.y+=y*alcance*llama;
                    p.x+=(.45*sin(_Time.y*5.9+fase)+.28*sin(_Time.y*9.3+fase))*y*y;
                    p.z+=.42*sin(_Time.y*6.0+fase*2)*y*y;
                    p.xz+=_Viento.xy*y*y*(.043+.018*sin(fase+_Time.y*1.9));
                    o.color.rgb*=1.01+.16*sin(_Time.y*7.1+fase+y*1.4);
                }
                else
                {
                    bool humo=tipo<1.5;
                    float vida=frac(fase+_Time.y*(humo?.142:.35));
                    float crecer=humo?(.55+2.3*vida):smoothstep(0,.09,vida)*(1-smoothstep(.76,1,vida));
                    p=v.centro+(p-v.centro)*crecer;
                    p.y+=alcance*vida;
                    p.xz+=_Viento.xy*vida*(humo?1.31:.68);
                    p.x+=sin(fase*39.6+vida*6)*vida*1.1;
                    p.z+=sin(fase*78.6+vida*5)*vida*(humo?2.9:1.5);
                    if(humo)o.color.a=.31*smoothstep(0,.17,vida)*(1-smoothstep(.29,1,vida));
                    else o.color.rgb*=1.13+.44*sin(fase*30+vida*12);
                }
                o.pos=TransformObjectToHClip(p);
                return o;
            }

            half4 frag(Salida i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                return i.color;
            }
            ENDHLSL
        }
    }
}

Shader "FuegoClaro/PlanoFuegoVR"
{
    Properties {
        _BaseMap("Mapa",2D)="white" {}
        _Frente("Incendio",2D)="black" {}
        _HayFrente("Incendio activo",Float)=0
        _VentanaMapa("Ventana del mapa",Vector)=(0,0,1,1)
        _ObjetivoMapa("Objetivo activo",Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
            TEXTURE2D(_Frente);SAMPLER(sampler_Frente);
            float _HayFrente;
            float4 _VentanaMapa,_ObjetivoMapa;
            struct App { float4 pos:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            Out vert(App a)
            {
                Out o;
                UNITY_SETUP_INSTANCE_ID(a);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(a.pos.xyz);o.uv=a.uv;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 uv=_VentanaMapa.xy+i.uv*_VentanaMapa.zw;
                half3 terreno=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv).rgb;
                half4 frente=SAMPLE_TEXTURE2D(_Frente,sampler_Frente,uv);
                half3 color=lerp(terreno,frente.rgb,_HayFrente*frente.a);
                float2 d=abs(i.uv-_ObjetivoMapa.xy);
                float rombo=d.x+d.y;
                if(_ObjetivoMapa.z>.5 && rombo<.070 && (rombo>.026 || rombo<.013))
                    color=rombo>.054?half3(.07,.10,.12):half3(1,.84,.39);
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}

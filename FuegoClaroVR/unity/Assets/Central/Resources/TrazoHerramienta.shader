Shader "FuegoClaro/TrazoHerramienta"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+8" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Entrada { float4 pos:POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Salida { float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            Salida vert(Entrada v)
            {
                Salida o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(v.pos.xyz);o.color=v.color;o.uv=v.uv;
                return o;
            }
            half4 frag(Salida i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half onda=.70+.30*sin(i.uv.x*35-_Time.y*27);
                return half4(i.color.rgb*onda,i.color.a*(.53+.47*sin(saturate(i.uv.y)*3.14159)));
            }
            ENDHLSL
        }
    }
}

Shader "FuegoClaro/EquipoFacetado" {
    SubShader {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 pos:POSITION; half4 col:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 pos:SV_POSITION; half3 col:COLOR; UNITY_VERTEX_OUTPUT_STEREO };
            V vert(A a) {
                V o; UNITY_SETUP_INSTANCE_ID(a); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(a.pos.xyz);o.col=a.col.rgb;return o;
            }
            half4 frag(V i):SV_Target { return half4(i.col,1); }
            ENDHLSL
        }
    }
}

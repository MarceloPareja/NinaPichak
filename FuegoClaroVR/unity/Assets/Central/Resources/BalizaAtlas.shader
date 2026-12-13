Shader "FuegoClaro/BalizaAtlas"
{
    Properties { _ColorSenal("Señal",Color)=(1,.58,.31,1) }
    SubShader
    {
        Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
        Pass
        {
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            half4 _ColorSenal;
            struct A {float4 pos:POSITION;half4 col:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V {float4 pos:SV_POSITION;half4 col:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
            V vert(A a){V o;UNITY_SETUP_INSTANCE_ID(a);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.pos=TransformObjectToHClip(a.pos.xyz);o.col=a.col;return o;}
            half4 frag(V i):SV_Target
            {
                half3 color=lerp(half3(.043,.102,.126),_ColorSenal.rgb,i.col.r);
                return half4(lerp(color,half3(1,.967,.858),i.col.g),1);
            }
            ENDHLSL
        }
    }
}

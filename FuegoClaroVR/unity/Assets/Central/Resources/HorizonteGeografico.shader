Shader "FuegoClaro/HorizonteGeografico"
{
    Properties
    {
        _Luz("Luz ambiente", Color) = (1,1,1,1)
        _Cielo("Color de bruma", Color) = (.69,.81,.87,1)
        _BrumaLocal("Distancia de bruma cercana", Vector) = (112,495,0,0)
        _Visibilidad("Distancia visible", Float) = 42000
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Luz, _Cielo;
            float4 _BrumaLocal;
            float _Visibilidad;
            CBUFFER_END

            struct Entrada
            {
                float4 posicion : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Salida
            {
                float4 posicion : SV_POSITION;
                float3 mundo : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Salida Vert(Entrada v)
            {
                Salida o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.posicion=TransformObjectToHClip(v.posicion.xyz);
                o.mundo=TransformObjectToWorld(v.posicion.xyz);
                half luz=saturate(dot(normalize(v.normal),half3(-.36,.80,-.48)));
                o.color=half4(v.color.rgb*(.69+.35*luz),1);
                return o;
            }
            half4 Frag(Salida i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float distancia=distance(_WorldSpaceCameraPos,i.mundo);
                half lejana=.67*smoothstep(0,_Visibilidad*.82,distancia)
                           +.33*smoothstep(_Visibilidad*.38,_Visibilidad,distancia);
                half cercana=smoothstep(_BrumaLocal.x,_BrumaLocal.y,min(distancia,330));
                half bruma=cercana+(1-cercana)*lejana;
                return half4(lerp(i.color.rgb*_Luz.rgb,_Cielo.rgb,bruma),1);
            }
            ENDHLSL
        }
    }
}


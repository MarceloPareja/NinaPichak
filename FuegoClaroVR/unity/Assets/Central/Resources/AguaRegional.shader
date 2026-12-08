Shader "FuegoClaro/AguaRegional"
{
    Properties { _Horizonte ("Bruma del horizonte", Color) = (.64,.85,.94,1) _LuzAgua("Luz ambiental",Color)=(1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Horizonte;
            float4 _LuzAgua;
            CBUFFER_END
            struct App {float4 pos:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct Out {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
            Out vert(App a)
            {
                Out o;
                UNITY_SETUP_INSTANCE_ID(a);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(a.pos.xyz);
                o.world=TransformObjectToWorld(a.pos.xyz);
                o.uv=a.uv;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float2 p=i.world.xz;
                float profundidad=saturate(i.uv.x);
                float rio=i.uv.y;
                float distancia=distance(_WorldSpaceCameraPos,i.world);
                float2 eje=lerp(float2(.86,.43),float2(.12,.99),rio);
                float trazo=dot(p,eje)*1.31-_Time.y*(1.4+rio*1.7);
                trazo+=1.45*sin(dot(p,float2(.13,-.19)))+.54*sin(dot(p,float2(-.63,.32))-_Time.y*.65);
                float ola=sin(trazo);
                float ancho=max(.11,fwidth(trazo));
                float espuma=(1-smoothstep(.10,.10+ancho,1-ola));
                float calado=sin(dot(p,float2(.20,.21))-_Time.y*.7);
                float cerca=1-smoothstep(45,185,distancia);
                half3 turquesa=lerp(half3(.025,.53,.43),half3(.025,.46,.32),rio);
                half3 profundo=lerp(half3(.023,.19,.37),half3(.016,.22,.24),rio);
                half3 color=lerp(turquesa,profundo,profundidad)*(1+.10*calado+.045*ola*cerca);
                float orilla=1-smoothstep(.035,.23,profundidad);
                float luz=espuma*(.095+.30*orilla*(1-.53*rio))*cerca;
                color=lerp(color,half3(.70,.96,.87),luz);
                color=lerp(color*_LuzAgua.rgb,_Horizonte.rgb,smoothstep(105,545,distancia));
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}

Shader "FuegoClaro/LluviaFC"
{
    Properties { _TiempoLluvia("Viento y agua",Vector)=(0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+35" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _TiempoLluvia;
            struct Entrada { float4 pos:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Salida { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float alpha:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            Salida vert(Entrada v)
            {
                Salida o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p=v.pos.xyz;
                float velocidad=12+p.y*.24;
                p.y=frac((p.y-_Time.y*velocidad)/13)*13-6.5;
                p.xz=frac((p.xz+_TiempoLluvia.xy*_Time.y*.56)/24+.5)*24-12;
                p.xz-=_TiempoLluvia.xy*v.uv.y*.038;
                p.y+=v.uv.y*(.32+_TiempoLluvia.z*.28);
                float3 mundo=TransformObjectToWorld(p);
                float3 lateral=normalize(cross(float3(0,1,0),mundo-_WorldSpaceCameraPos)+float3(.0001,0,0));
                mundo+=lateral*(v.uv.x-.5)*.023;
                o.pos=TransformWorldToHClip(mundo);
                o.uv=v.uv;
                float d=length(p);
                o.alpha=_TiempoLluvia.z*.57*smoothstep(.8,2.2,d)*(1-smoothstep(9,15,d));
                return o;
            }
            half4 frag(Salida f):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(f);
                return half4(.65,.82,.92,f.alpha*sin(f.uv.y*3.14159));
            }
            ENDHLSL
        }
    }
}

Shader "FuegoClaro/CieloRegional"
{
    Properties
    {
        _Cenit ("Cenit", Color) = (.13,.49,.85,1)
        _Horizonte ("Horizonte", Color) = (.64,.85,.94,1)
        _Nube ("Nubes", Color) = (.99,.98,.91,1)
        _Cobertura ("Cobertura", Float) = .48
        _Sol ("Sol y brillo", Vector) = (-.36,.43,.82,1)
        _Noche ("Estrellas", Float) = 0
        _VientoCielo ("Viento del cielo", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            struct Entrada { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Salida { float4 pos:SV_POSITION; float3 dir:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            float4 _Cenit,_Horizonte,_Nube;
            float _Cobertura;
            float4 _Sol,_VientoCielo;
            float _Noche;
            Salida vert(Entrada v)
            {
                Salida o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.dir=v.vertex.xyz;
                return o;
            }
            float hash21(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
            float ruido(float2 p)
            {
                float2 i=floor(p), f=frac(p);
                float2 u=f*f*(3-2*f);
                return lerp(lerp(hash21(i),hash21(i+float2(1,0)),u.x),
                    lerp(hash21(i+float2(0,1)),hash21(i+1),u.x),u.y);
            }
            fixed4 frag(Salida i):SV_Target
            {
                float3 d=normalize(i.dir);
                float y=max(0,d.y);
                float3 cielo=lerp(_Horizonte.rgb,_Cenit.rgb,pow(saturate(y*1.24),.52));
                float2 p=d.xz/max(.13,y+.24)*3.0 + float2(_Time.y*.008,1.34)-_VientoCielo.xy*_Time.y*.00059;
                float n=.57*ruido(p)+.28*ruido(p*2.07+9.2)+.15*ruido(p*4.1-3.6);
                float nubes=smoothstep(_Cobertura,_Cobertura+.13,n)*smoothstep(.035,.23,y);
                float3 nube=lerp(_Nube.rgb*.67,_Nube.rgb,smoothstep(.48,.71,n));
                float sol=dot(d,normalize(_Sol.xyz));
                cielo+=float3(.16,.095,.035)*pow(saturate(sol),13)*_Sol.w;
                float2 campo=float2(atan2(d.x,d.z)*105,d.y*220);
                float estrella=step(.986,hash21(floor(campo)))*(1-smoothstep(.015,.12,length(frac(campo)-.5)));
                cielo+=estrella*smoothstep(.05,.45,d.y)*_Noche*.82;
                cielo=lerp(cielo,nube,nubes*.88);
                cielo=lerp(cielo,float3(1,.91,.68),smoothstep(.9975,.9987,sol)*.90*_Sol.w);
                float luna=dot(d,normalize(-_Sol.xyz+float3(.16,0,.18)));
                cielo=lerp(cielo,float3(.74,.84,.96),smoothstep(.9975,.9986,luna)*_Noche);
                return float4(cielo,1);
            }
            ENDCG
        }
    }
}

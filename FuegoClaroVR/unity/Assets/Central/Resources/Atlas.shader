Shader "FuegoClaro/Atlas" {
Properties {
    _Contours("Curvas",Float)=1 _Bruma("Bruma",Color)=(.62,.77,.82,1)
    _DistBruma("Distancia de bruma",Vector)=(108,440,0,0)
    _AmbienteBioma("Luz ambiental",Color)=(1,1,1,1)
    _Incendio("Estado del incendio",2D)="black" {}
    _MapaIncendio("Simulación activa",Float)=0
    _Zanjas("Cortes de terreno",2D)="black" {}
    _TieneZanjas("Zanjas del ejercicio",Float)=0
    _Linterna("Linterna",Vector)=(0,0,0,0)
    _DireccionLinterna("Orientación linterna",Vector)=(0,0,1,0)
    _VientoTerreno("Viento en terreno",Vector)=(0,0,0,0)
}
SubShader { Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.5
#pragma multi_compile_instancing
#pragma multi_compile_local _ NIEBLA_TERRENO
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct App {float4 pos:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float4 planta:TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Out {float4 pos:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; float2 local:TEXCOORD2; float3 planta:TEXCOORD3; UNITY_VERTEX_OUTPUT_STEREO};
TEXTURE2D(_Incendio);
SAMPLER(sampler_Incendio);
TEXTURE2D(_Zanjas);
SAMPLER(sampler_Zanjas);
float _Contours,_MapaIncendio,_TieneZanjas;
float4 _Bruma,_DistBruma,_AmbienteBioma,_Linterna,_DireccionLinterna,_VientoTerreno;
Out vert(App a) {Out o; UNITY_SETUP_INSTANCE_ID(a); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.planta=0;
#if defined(NIEBLA_TERRENO)
    if(a.planta.w>.5 && _MapaIncendio>.5) {
        float2 uvFuego=a.planta.xz/410+.5;
        float consumida=SAMPLE_TEXTURE2D_LOD(_Incendio,sampler_Incendio,uvFuego,0).r;
        float dano=smoothstep(.19,.83,consumida);
        float relativo=max(0,a.pos.y-a.planta.y);
        a.pos.y-=relativo*dano*(a.planta.w<1.5?.78:.19);
        o.planta=float3(a.planta.w,dano,relativo);
    }
    float fase=_Time.y*1.68 + a.pos.z*.13 + a.pos.x*.14;
    a.pos.xz+=(float2(sin(fase)*.064,cos(fase*.83)*.05)+_VientoTerreno.xy*(.013+.011*sin(fase)))*max(0,a.color.a);
#endif
    o.pos=TransformObjectToHClip(a.pos.xyz);o.color=a.color;o.uv=a.uv;o.world=TransformObjectToWorld(a.pos.xyz);o.local=a.pos.xz;return o;}
half4 frag(Out i):SV_Target {float f=i.uv.x/400;float d=abs(frac(f+.5)-.5);float contourMask=1-smoothstep(.007,max(.014,fwidth(f)*1.2),d);half3 color=i.color.rgb+contourMask*.16*_Contours*step(25,i.uv.x);
#if defined(NIEBLA_TERRENO)
float haze=smoothstep(_DistBruma.x,_DistBruma.y,distance(_WorldSpaceCameraPos,i.world));
float2 fuegoUv=i.local/410+.5;
if(_TieneZanjas>.5&&i.color.a<-.5)clip(.57-SAMPLE_TEXTURE2D(_Zanjas,sampler_Zanjas,fuegoUv).r);
half2 mapa=SAMPLE_TEXTURE2D(_Incendio,sampler_Incendio,fuegoUv).rg*_MapaIncendio;
float detalle=sin(i.local.x*1.7+sin(i.local.y*1.3))*cos(i.local.y*.81);
float quemado=smoothstep(.11,.72,mapa.x+detalle*.105);
color=lerp(color,half3(.12,.101,.084)*(1+detalle*.33),quemado*.92);
if(i.planta.x>.5) {
    float verde=smoothstep(0,.075,i.color.g-i.color.r*.96);
    float cubierta=i.planta.x<1.5?1:verde*smoothstep(.48,1.8,i.planta.z);
    clip(1-i.planta.y*cubierta-smoothstep(.15,.80,i.planta.y)*(.19+detalle*.26));
    color=lerp(color,half3(.087,.062,.052)*(1+detalle*.25),i.planta.y*.96);
}
half3 baseColor=color;
color*=_AmbienteBioma.rgb;
color+=baseColor*half3(1,.32,.065)*mapa.y*(.14+.30*(1-_AmbienteBioma.g))*(.91+.09*sin(_Time.y*7.4+i.local.x*.25));
float3 haz=i.world-_Linterna.xyz;
float t=length(haz);
float foco=smoothstep(.894,.975,dot(haz/max(.01,t),_DireccionLinterna.xyz));
color+=baseColor*half3(1,.91,.71)*foco*(1-smoothstep(3,26,t))*_Linterna.w*.94;
color=lerp(color,_Bruma.rgb,haze);
#endif
return half4(color,1);}
ENDHLSL
}}}







// Проём окна: за ним то же небо
Shader "Pharos/SkyWin"{SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass{Tags{"LightMode"="UniversalForward"} HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Sky.hlsl"
struct V{float4 h:SV_POSITION;float3 w:TEXCOORD0;};
V v(float4 p:POSITION){V o;o.w=TransformObjectToWorld(p.xyz);o.h=TransformWorldToHClip(o.w);return o;}
half4 f(V i):SV_Target{float3 d=normalize(i.w-_WorldSpaceCameraPos);d.y=max(d.y,.03)+.05;float3 c=skyc(normalize(d),_GT,1.);return half4(lerp(c*1.5+float3(.02,.05,.06),c*1.25,_Day),1);}
ENDHLSL}}}

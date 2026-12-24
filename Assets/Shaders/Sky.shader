Shader "Pharos/Sky"{SubShader{Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
Pass{HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Sky.hlsl"
struct V{float4 h:SV_POSITION;float3 d:TEXCOORD0;};
V v(float4 p:POSITION){V o;o.h=TransformObjectToHClip(p.xyz);o.d=p.xyz;return o;}
half4 f(V i):SV_Target{float3 d=normalize(i.d);float3 c=skyc(d,_GT,1.);if(d.y<0.)c=lerp(lerp(float3(.03,.035,.03),float3(.3,.27,.2),_Day),c,exp(d.y*9.));return half4(c,1);}
ENDHLSL}}}

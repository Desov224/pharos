Shader "Pharos/Bar"{Properties{_P("P",Float)=1 _El("Elite",Float)=0}SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent"} Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
Pass{Tags{"LightMode"="UniversalForward"} HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float _P,_El;
CBUFFER_END
struct V{float4 h:SV_POSITION;float2 u:TEXCOORD0;};
V v(float4 p:POSITION,float2 uv:TEXCOORD0){V o;o.u=uv;float4 m=mul(UNITY_MATRIX_V,float4(TransformObjectToWorld(float3(0,0,0)),1));m.xy+=p.xy*float2(.95,.09);o.h=mul(UNITY_MATRIX_P,m);return o;}
half4 f(V i):SV_Target{float2 b=step(float2(.02,.18),i.u)*step(i.u,float2(.98,.82));half3 c=i.u.x<.02+_P*.96?lerp(half3(.72,.07,.03),half3(1.,.45,.05),_El):half3(.05,.03,.025);return half4(c*b.x*b.y,.88);}
ENDHLSL}}}

// Светящиеся эффекты. _Kind: 0 частицы, 1 пламя, 2 круг-предупреждение, 3 след клинка, 4 простой цвет, 5 затенение у стен, 6 след стрелы и свет из окон, 7 полоса-предупреждение, 8 луч зеркала
Shader "Pharos/Fx"{Properties{[HDR]_C("Color",Color)=(1,1,1,1) _P("P",Float)=0 _Kind("Kind",Float)=0 _Seed("Seed",Float)=0 _S("Src",Float)=1 _D("Dst",Float)=1 _BaseMap("Map",2D)="white"{} _ZT("ZTest",Float)=4}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"} Cull Off ZWrite Off ZTest [_ZT] Blend [_S] [_D] Offset -1,-1
Pass{Tags{"LightMode"="UniversalForward"} HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Sky.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _C;float _P,_Kind,_Seed,_S,_D,_ZT;
CBUFFER_END
struct V{float4 h:SV_POSITION;float2 u:TEXCOORD0;half4 c:COLOR;};
V v(float4 p:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR){V o;o.u=uv;o.c=c;float3 w;
 if(_Kind>.5&&_Kind<1.5){float3 b=TransformObjectToWorld(float3(0,0,0));float s=length(float3(UNITY_MATRIX_M[0].x,UNITY_MATRIX_M[1].x,UNITY_MATRIX_M[2].x));float3 r=UNITY_MATRIX_V[0].xyz,up=normalize(lerp(UNITY_MATRIX_V[1].xyz,float3(0,1,0),.6));w=b+r*p.x*s+up*p.y*s;}else w=TransformObjectToWorld(p.xyz);
 o.h=TransformWorldToHClip(w);return o;}
half4 f(V i):SV_Target{float2 u=i.u;
 if(_Kind<.5){float d=length(u-.5)*2.;half a=(1.-smoothstep(.1,1.,d))*i.c.a;return half4(i.c.rgb*a,a);}
 if(_Kind<1.5){float t=_GT,p=_Seed+20.,y=u.y;float n=ns(float2(u.x*3.+p,y*2.6-t*2.4+500.))+.5*ns(float2(u.x*7.+p,y*6.-t*4.+700.));float x=(u.x-.5)*2.+(n-.75)*.9*y;float w=.72*sqrt(max(0.,1.-y))*smoothstep(-.05,.18,y);float d=1.-smoothstep(w*.2,w+.001,abs(x));float3 c=lerp(float3(1.,.16,.02),float3(1.,.72,.26),d*(1.-y*.7));return half4(c*d*2.6*_C.rgb,d);}
 if(_Kind<2.5){float d=length(u*2.-1.);float a=(1.-step(1.,d))*(.16+.3*(1.-step(_P,d))+.9*smoothstep(.9,.97,d));return half4(_C.rgb*a,1);}
 if(_Kind<3.5){float d=_P*1.7-u.x;float a=smoothstep(0.,.06,d)*(1.-smoothstep(0.,.75,d))*u.y*u.y*(1.-_P);return half4(_C.rgb*a*2.2,1);}
 if(_Kind<4.5)return half4(_C.rgb*_C.a,_C.a);
 if(_Kind<5.5){float a=pow(saturate(u.y),2.2)*.55;return half4(.045,.028,.016,_P>.5?pow(saturate(1.-length(u-.5)*2.),1.4)*.62:a);}
 if(_Kind<6.5)return half4(_C.rgb*u.y*(1.-abs(u.x-.5)*2.),1);
 if(_Kind<7.5){float e=abs(u.x-.5)*2.;float a=.16+.32*(1.-step(_P,u.y))+.8*smoothstep(.86,.96,e);return half4(_C.rgb*a,1);}
 {float d=abs(u.x-.5)*2.;return half4((_C.rgb*(1.-d*d)+(1.-smoothstep(0.,.35,d)))*_C.a,1);}}
ENDHLSL}}}

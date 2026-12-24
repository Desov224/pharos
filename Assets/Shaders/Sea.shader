Shader "Pharos/Sea"{SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10"}
Pass{Tags{"LightMode"="UniversalForward"} HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#pragma target 3.0
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Sky.hlsl"
float4 _WOff;float _Glow;
struct V{float4 h:SV_POSITION;float3 w:TEXCOORD0;};
V v(float4 p:POSITION){V o;float3 w=TransformObjectToWorld(p.xyz);w.y+=sin(w.x*.05+_GT*.8)*.7+sin(w.z*.07-_GT*.6)*.6+sin((w.x+w.z)*.13+_GT)*.3;o.w=w;o.h=TransformWorldToHClip(w);return o;}
float hh(float2 p){p+=2000.;float t=_GT;return ns(p*.09+t*.12)*1.6+ns(p*.25-t*.2+99.)*.7+ns(p*.8+t*.35)*.25+ns(p*2.1-t*.5+199.)*.1+ns(p*4.7+t*.8)*.045;}
half4 f(V i):SV_Target{float2 p=float2(-(i.w.x-_WOff.x),i.w.z-_WOff.z);float t=_GT,e=.35,h=hh(p);float3 n=normalize(float3(-(h-hh(p+float2(e,0))),e*1.35,h-hh(p+float2(0,e))));
 float3 dv=_WorldSpaceCameraPos-i.w;float d=length(dv);float3 v=dv/d;n=normalize(lerp(n,float3(0,1,0),smoothstep(60.,1300.,d)*.8));
 float fr=.03+.97*pow(1.-max(dot(n,v),0.),5.);float3 rr=reflect(-v,n);rr.y=abs(rr.y);
 float q=min(length(p),length(p-float2(-125.,20.))+26.),nr=1.-smoothstep(100.,230.,q+ns(p*.02+300.)*50.),cst=smoothstep(430.,640.,p.y+pow(abs(p.x)/1000.,2.)*260.+ns(p*.01+300.)*70.);
 float3 c=lerp(lerp(float3(.003,.02,.026),float3(.004,.065,.12),_Day),lerp(float3(.008,.055,.06),float3(.03,.3,.32),_Day),max(nr*.85,cst*.6));
 c+=lerp(float3(.004,.02,.02),float3(0.,.09,.08),_Day)*h*.35;c+=lerp(float3(0,.01,.01),float3(.01,.16,.13),_Day)*smoothstep(1.35,2.1,h)*(1.-smoothstep(40.,260.,d));
 c=lerp(c,skyc(rr,t,0.)*.78,fr);c+=lerp(float3(.75,.85,.8),float3(1.,.9,.7),_Day)*pow(max(dot(rr,_SunD.xyz),0.),lerp(90.,260.,_Day))*lerp(1.3,3.4,_Day);
 float sh=1.-smoothstep(112.,150.,q+ns(p*.12+t*.15+300.)*26.);float dm=(1.-smoothstep(5.,12.,abs(p.x)+ns(p*.3+t*.3+300.)*5.))*step(60.,p.y);
 float fo=ns(p*.35-t*.25+300.)*.45+ns(p*1.1+t*.2+300.)*.35+ns(p*3.1-t*.3+600.)*.3;c+=lerp(float3(.1,.16,.16),float3(.75,.8,.78),_Day)*max(sh*.8,dm*.75)*smoothstep(.6,.92,fo);
 c+=lerp(.02,.35,_Day)*smoothstep(1.85,2.2,h)*(1.-smoothstep(100.,500.,d));c+=float3(1.,.36,.1)*_Glow*(1.-_Day*.85)*.045*exp(-length(p)*.006)*(.3+h*.3);
 c=lerp(c,skyc(normalize(float3(-v.x,.012,-v.z)),t,0.),smoothstep(250.,2500.,d));return half4(c,1);}
ENDHLSL}}}

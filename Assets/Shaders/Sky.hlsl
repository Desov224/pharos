// Небо и облака: та же формула, что в версии на Three.js
float _Day;float4 _SunD;float _GT;
float h2(float2 p){p=fmod(p,997.);return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float ns(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(h2(i),h2(i+float2(1,0)),f.x),lerp(h2(i+float2(0,1)),h2(i+float2(1,1)),f.x),f.y);}
float3 skyc(float3 d,float t,float det){float3 sun=_SunD.xyz;float y=max(d.y,0.),m=max(dot(d,sun),0.);float2 q=d.xz/(y+.14);
 float cl=ns(q*1.6+t*.008+40.)*.52+ns(q*4.1-t*.012+80.)*.27+(det>.5?ns(q*9.3+t*.01+90.)*.13+ns(q*21.+200.)*.06+ns(q*47.+400.)*.03:.1);
 float3 N=lerp(float3(.025,.11,.125),float3(.002,.014,.026),smoothstep(0.,.5,y));float w=max(0.,dot(normalize(d.xz+1e-4),normalize(float2(-.6,.8))));N+=float3(.2,.075,.03)*pow(w,3.)*exp(-y*10.);
 if(det>.5){N+=float3(.95,1.,.9)*smoothstep(.9993,.9995,m)*(.75+.35*ns(d.zy*150.+300.));float2 sp=float2(atan2(d.z,d.x)*110.,d.y*150.)+400.,g=floor(sp);N+=step(.986,h2(g))*(1.-smoothstep(.04,.22,length((frac(sp)-.5)*float2(sqrt(1.-y*y),1.))))*smoothstep(.06,.35,y)*(.8+.6*sin(t*2.+h2(g+3.)*40.))*(1.-smoothstep(.45,.65,cl));}
 N+=float3(.1,.17,.16)*pow(m,60.);N+=float3(.05,.1,.1)*smoothstep(.5,.85,cl)*smoothstep(.02,.2,y)*(1.+4.*pow(m,8.));
 float3 D=lerp(float3(.5,.66,.74),float3(.045,.19,.46),pow(smoothstep(0.,.8,y),.55));D+=float3(1.,.78,.45)*(pow(m,900.)*14.+pow(m,10.)*.16);
 float sh=smoothstep(.5,.95,cl);D=lerp(D,lerp(float3(1.02,.97,.88),float3(.47,.54,.63),sh)+float3(.35,.25,.12)*pow(m,6.)*(1.-sh),smoothstep(.47,.72,cl)*smoothstep(.01,.17,y)*.92);
 return lerp(N,D,_Day);}

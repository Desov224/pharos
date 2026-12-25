// Основной материал: рельеф, маска металла, цвет вершин, перекраска ткани и золота, вспышка при ударе
Shader "Pharos/Lit"{
Properties{
 _BaseColor("Color",Color)=(1,1,1,1) _BaseMap("Map",2D)="white"{} [Normal]_BumpMap("Normal",2D)="bump"{} _BumpScale("Bump",Float)=1
 _MaskMap("Mask R metal G smooth B cloth A gold",2D)="black"{} _UseMask("Use mask",Float)=0
 _Metal("Metal",Range(0,1))=0 _Smooth("Smooth",Range(0,1))=.2 _Tile("Tile",Float)=1 _World("World tile",Float)=0
 _ClothTint("Cloth",Color)=(1,1,1,0) _GoldTint("Gold",Color)=(1,1,1,0) _Dirt("Dirt",Range(0,1))=0
 [HDR]_Emit("Emission",Color)=(0,0,0,0) _Flash("Flash",Color)=(0,0,0,0) [Enum(UnityEngine.Rendering.CullMode)]_Cull("Cull",Float)=2 _Wet("Wet",Float)=0
 _SkinTint("Skin",Color)=(1,1,1,0) _Statue("Statue",Range(0,1))=0 [HDR]_Crack("Cracks",Color)=(0,0,0,0) [HDR]_Rim("Rim",Color)=(0,0,0,0) _Wave("Wave",Float)=0 _CrackS("Crack scale",Float)=22}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
HLSLINCLUDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _BaseColor,_ClothTint,_GoldTint,_Emit,_Flash,_SkinTint,_Crack,_Rim;half _Statue,_Wave,_CrackS;half _BumpScale,_UseMask,_Metal,_Smooth,_Dirt,_Wet;float _Tile,_World;
CBUFFER_END
float _GT;
float hq(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float nq(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);return lerp(lerp(hq(i),hq(i+float2(1,0)),f.x),lerp(hq(i+float2(0,1)),hq(i+float2(1,1)),f.x),f.y);}
float3 wv(float3 w,float2 u){w+=float3(.35,.12,1.)*_Wave*u.x*sin(w.x*2.+w.z*2.-_GT*7.)*.16+float3(0,_Wave*u.x*sin(u.x*4.-_GT*5.)*.06,0);return w;}
ENDHLSL
Pass{Name "ForwardLit" Tags{"LightMode"="UniversalForward"} Cull [_Cull]
HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile _ _ADDITIONAL_LIGHTS
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
#pragma multi_compile_fog
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);TEXTURE2D(_BumpMap);SAMPLER(sampler_BumpMap);TEXTURE2D(_MaskMap);SAMPLER(sampler_MaskMap);
struct A{float4 p:POSITION;float3 n:NORMAL;float4 t:TANGENT;float2 uv:TEXCOORD0;half4 c:COLOR;};
struct V{float4 h:SV_POSITION;float2 uv:TEXCOORD0;float3 w:TEXCOORD1;half3 n:TEXCOORD2;half4 t:TEXCOORD3;half4 c:COLOR;half fog:TEXCOORD4;half3 sh:TEXCOORD5;};
V v(A i){V o;o.w=wv(TransformObjectToWorld(i.p.xyz),i.uv);o.h=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);o.t=half4(TransformObjectToWorldDir(i.t.xyz),i.t.w*GetOddNegativeScale());
 float3 an=abs(o.n);float2 wu=an.y>.6?o.w.xz:(an.x>an.z?o.w.zy:o.w.xy);o.uv=lerp(i.uv*_Tile,wu*_World,step(.0001,_World));o.c=i.c;o.fog=ComputeFogFactor(o.h.z);o.sh=SampleSH(o.n);return o;}
half4 f(V i,bool ff:SV_IsFrontFace):SV_Target{
 half4 b=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);half3 al=b.rgb*_BaseColor.rgb*i.c.rgb;half me=_Metal,sm=_Smooth;
 if(_UseMask>.5){half4 m=SAMPLE_TEXTURE2D(_MaskMap,sampler_MaskMap,i.uv);me=m.r;sm=m.g;half l=dot(al,half3(.3,.59,.11));half r=max(al.r,l);
  al=lerp(al,_ClothTint.rgb*r*3.1,m.b*_ClothTint.a);al=lerp(al,_GoldTint.rgb*(l*1.35),m.a*_GoldTint.a);
  half d=saturate(sin(i.uv.x*61.)*sin(i.uv.y*53.+i.uv.x*17.)*.5+.6);al*=lerp(1.,half3(.62,.55,.47)*(.6+.55*d),_Dirt);sm*=1.-_Dirt*.45;}
 half sk=_SkinTint.a;if(_UseMask>.5){half4 m=SAMPLE_TEXTURE2D(_MaskMap,sampler_MaskMap,i.uv);sk*=lerp((1.-m.b)*(1.-m.a),1.,_Statue);}{half l=dot(al,half3(.3,.59,.11));al=lerp(al,_SkinTint.rgb*(.35+l*1.9),sk);}
 me=lerp(me,.82,_Statue);sm=lerp(sm,.58+.12*b.g,_Statue);
 half3 nt=UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv),_BumpScale);half3 n=normalize(i.n);if(!ff)n=-n;half3 t=i.t.xyz-n*dot(i.t.xyz,n);half tl=dot(t,t);
 if(tl>1e-4){t*=rsqrt(tl);n=normalize(t*nt.x+cross(n,t)*i.t.w*nt.y+n*max(nt.z,.05));}
 InputData d=(InputData)0;d.positionWS=i.w;d.normalWS=n;d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(i.w);d.shadowCoord=TransformWorldToShadowCoord(i.w);d.fogCoord=i.fog;d.bakedGI=SampleSH(n);d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.h);d.shadowMask=half4(1,1,1,1);
 SurfaceData s=(SurfaceData)0;s.albedo=al;s.metallic=me;s.smoothness=sm;s.occlusion=1;s.alpha=1;s.normalTS=half3(0,0,1);s.emission=_Emit.rgb+_Flash.rgb*_Flash.a;
 if(_Crack.a>.001){float2 q=i.uv*_CrackS;float2 g=q+float2(nq(q*2.1),nq(q*2.1+37.))*.6;float r=abs(nq(g)-.5)*2.,r2=abs(nq(g*2.3+11.)-.5)*2.;float k=smoothstep(.085*_Crack.a,0.,r)+.6*smoothstep(.06*_Crack.a,0.,r2);float gl=smoothstep(.3*_Crack.a,0.,r)*.22;s.emission+=_Crack.rgb*(k+gl)*(.75+.25*sin(_GT*3.+q.y));s.albedo*=1.-saturate(gl*2.);}
 // Soft sky bounce on skin, plus a fine woven grain on dyed linen.
 if(_UseMask>.5){
  half4 detail=SAMPLE_TEXTURE2D(_MaskMap,sampler_MaskMap,i.uv);
  half weave=sin(i.uv.x*4200.)*sin(i.uv.y*4150.);
  s.albedo*=1.+.057*weave*detail.b*saturate(1.-length(fwidth(i.uv))*750.);
  s.emission+=s.albedo*(.13+.07*saturate(n.y))*(1.-detail.r)*(1.-_Statue);
 }
 s.emission+=_Rim.rgb*pow(1.-saturate(dot(n,d.viewDirectionWS)),2.6);
 half4 c=UniversalFragmentPBR(d,s);if(_Metal>.29 && _UseMask<.5){
  // Limit the white reflection from the procedural sky on aged metal.
  half3 warm=s.albedo*(.7h+.45h*saturate(n.y)+.3h*saturate(dot(n,d.viewDirectionWS)));
  half3 sheen=c.rgb/(1.+c.rgb);
  half rim=pow(1.-saturate(dot(n,d.viewDirectionWS)),3.);
  half3 tint=al/max(.13h,max(al.r,max(al.g,al.b)));
  half3 keyDir=normalize(half3(.45,.78,.41));
  half diffuse=saturate(dot(n,keyDir));
  half glint=pow(saturate(dot(n,normalize(d.viewDirectionWS+keyDir))),22.);
  c.rgb=warm*(.39+.61*diffuse)+sheen*tint*(.29+.33*diffuse)+rim*tint*.19+glint*half3(.53,.37,.15)+s.emission;
 }
 c.rgb=MixFog(c.rgb,i.fog);return half4(c.rgb,1);}
ENDHLSL}
Pass{Name "ShadowCaster" Tags{"LightMode"="ShadowCaster"} ColorMask 0 Cull [_Cull]
HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 _LightDirection;
float4 v(float4 p:POSITION,float3 n:NORMAL):SV_POSITION{float4 h=TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(p.xyz),TransformObjectToWorldNormal(n),_LightDirection));return ApplyShadowClamping(h);}
half4 f():SV_Target{return 0;}
ENDHLSL}
Pass{Name "DepthOnly" Tags{"LightMode"="DepthOnly"} ColorMask R Cull [_Cull]
HLSLPROGRAM
#pragma vertex v
#pragma fragment f
float4 v(float4 p:POSITION):SV_POSITION{return TransformObjectToHClip(p.xyz);}
half4 f():SV_Target{return 0;}
ENDHLSL}
Pass{Name "DepthNormals" Tags{"LightMode"="DepthNormals"} Cull [_Cull]
HLSLPROGRAM
#pragma vertex v
#pragma fragment f
struct V{float4 h:SV_POSITION;float3 n:TEXCOORD0;};
V v(float4 p:POSITION,float3 n:NORMAL){V o;o.h=TransformObjectToHClip(p.xyz);o.n=TransformObjectToWorldNormal(n);return o;}
half4 f(V i):SV_Target{return half4(normalize(i.n),0);}
ENDHLSL}
}}

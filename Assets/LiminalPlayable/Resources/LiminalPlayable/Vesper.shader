Shader "Liminal/Vesper" {
Properties { _Phase("Dawn",Float)=0 _Choice("First",Float)=0 }
SubShader { Tags {"RenderPipeline"="UniversalPipeline"} Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float _Phase,_Choice;
struct V{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
V vert(float4 p:POSITION,float3 n:NORMAL){V o;o.pos=TransformObjectToHClip(p.xyz);o.w=p.xyz;o.w=TransformObjectToWorld(p.xyz);o.n=TransformObjectToWorldNormal(n);return o;}
float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
half4 frag(V i):SV_Target{
float3 p=i.w-float3(480,0,0);
float grain=hash(floor(i.pos.xy))-.5;
float2 uv=float2(p.x+p.z*.77,p.y+p.z*.13);
float streak=hash(floor(uv*float2(19,.18)));
float3 dawn=lerp(float3(.045,.55,.98),float3(1,.085,.23),_Choice);
float3 night=float3(.019,.009,.075);
float3 c;
if(i.n.y>.9){
float d=abs(p.x+.4*sin(p.z*3)+grain*.6);
float reflection=saturate(1-d/(2+_Phase*10));
c=lerp(night,dawn,.12+reflection*.38)*(.7+.25*hash(floor(p.xz*float2(1,30))));
float2 tiles=abs(frac(p.xz/3)-.5);
c*=1-.64*step(.495,max(tiles.x,tiles.y));
}else{
float y=saturate((p.y+1)/30);
c=lerp(float3(.98,.33,.21),night,sqrt(y));
c=lerp(c,lerp(float3(1,.88,.54),dawn,y),_Phase);
float rad=length(p.xy-float2(0,5+_Phase*8));
if(rad<9+_Phase*6)c=lerp(float3(1,.79,.46),float3(1,.96,.88),_Phase);
if(abs(rad-10-_Phase*6)<.055)c=night;
}
return half4(c*(.97+.14*streak+grain*.34)+grain*.012,1);
}
ENDHLSL
} } }
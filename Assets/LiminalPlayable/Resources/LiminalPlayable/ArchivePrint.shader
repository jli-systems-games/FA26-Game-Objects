Shader "Liminal/ArchivePrint" {
Properties { _Mode("Plate",Float)=0 }
SubShader { Tags {"RenderPipeline"="UniversalPipeline"} Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float _Mode;
struct V{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
V vert(float4 p:POSITION,float3 n:NORMAL){V o;o.pos=TransformObjectToHClip(p.xyz);o.w=p.xyz;o.w=TransformObjectToWorld(p.xyz);o.n=TransformObjectToWorldNormal(n);return o;}
float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
half4 frag(V i):SV_Target{
float3 p=i.w-float3(240,0,0);
float grain=hash(floor(i.pos.xy))-.5;
float2 uv=float2(p.x+p.z*.77,p.y+p.z*.13);
float streak=hash(floor(uv*float2(19,.18)));
float3 c;
if(_Mode<.5){
float r=length(p.xy-float2(0,10));
c=lerp(float3(.86,.72,.51),float3(.29,.35,.36),saturate(p.y*.026));
if(r<9.8)c=float3(.91,.091,.035)*(1-.42*saturate(p.y/20));
if(r<8.95)c=float3(.032,.026,.029)+.08*saturate(1-p.y*.08);
if(abs(r-10.6)<.035)c*=.25;
}else if(_Mode<1.5){
float2 tile=abs(frac(p.xz/float2(3,5))-.5);
float l=.036+.085*saturate((p.z+18)/40);
l*=1-.6*step(.496,max(tile.x,tile.y));
l*=1-.55*smoothstep(6,13,abs(p.x));
c=float3(.75,.91,1)*l;
c+=float3(.17,.031,.008)*saturate(1-abs(p.x+grain*.8)/5)*saturate((p.z+10)/32);
}else{
float l=i.n.x<-.5?.16:(i.n.x>.5?.048:.019);
c=float3(.8,.92,1)*l+.12*saturate((p.z+4)/45);
if(_Mode>2.5)c*=.18;
}
return half4(c*(.97+.14*streak+grain*.34)+grain*.012,1);
}
ENDHLSL
} } }
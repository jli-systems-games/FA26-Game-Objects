Shader "Liminal/OffsetPress" {
Properties { _Ink("Ink",Color)=(.2,.2,.2,1) _Paper("Paper",Float)=0 }
SubShader { Tags {"RenderPipeline"="UniversalPipeline"} Pass {
Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float4 _Ink;float _Paper;
struct V{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
V vert(float4 p:POSITION,float3 n:NORMAL){V o;o.pos=TransformObjectToHClip(p.xyz);o.w=TransformObjectToWorld(p.xyz);o.n=TransformObjectToWorldNormal(n);return o;}
float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
half4 frag(V i):SV_Target{
float3 n=normalize(i.n);float3 p=i.w;
float d=distance(_WorldSpaceCameraPos,p);
float2 uv=float2(p.x+.81*p.z,p.y+.005*p.z);
float grit=hash(floor(i.pos.xy))-.5;
float l=dot(n,normalize(float3(-.54,.76,-.34)));
float band=.27+.35*step(-.08,l)+.44*step(.51,l);
float stripe=hash(floor(uv*float2(13,.23)));
float pigment=.9+.14*stripe+.18*grit;
float3 c=_Ink.rgb*pigment*band;
if(_Paper<.5){
 float2 grid=abs(frac(p.xz/float2(3.17,3.17))-.5);
 float lap=step(.48,abs(frac(uv.y*.48)-.5));
 c*=1-.24*lap;
 if(abs(n.y)>.91){
 float shadow=step(.52,frac((p.x+.63*p.z)*.083));
 c*=1-.22*shadow;
 c*=1-.25*step(.493,max(grid.x,grid.y));
 float track=abs(abs(p.x)-2.55);
 if(track<.065&&p.z<6&&p.z>-17&&frac(p.z*.45)<.72)c=float3(.94,.33,.04)*pigment;
 }
 c=lerp(c,float3(.48,.39,.31),1-exp(-d*d*.00043));
}else{
 c=_Ink.rgb*(.49+.22*step(.04,l)+.27*step(.52,l))*(.98+grit*.085);
 if(abs(n.y)>.93)c*=.81+.12*step(.25,frac((p.z+.28*p.x)*.19));
 c=lerp(c,float3(.72,.68,.86),1-exp(-d*d*.00048));
}
return half4(c,1);}
ENDHLSL
} } }

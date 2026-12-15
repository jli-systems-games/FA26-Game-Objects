Shader "Liminal/Palimpsest" {
Properties { _Ending("Ending",Float)=0 _Aspect("Aspect",Float)=1.78 _First("First",Float)=0 }
SubShader { Tags {"RenderPipeline"="UniversalPipeline"} Pass {
ZWrite Off Cull Off ZTest Always
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Ending,_Aspect,_First;
struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
V vert(appdata_img v){V o;o.p=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
half4 frag(V i):SV_Target{
float2 p=(i.uv-float2(.73,.52))*float2(_Aspect,1);
float t=_Time.y*.24;
float3 black=float3(.006,.009,.012),cream=float3(.89,.86,.75);
float3 c=black;
float grain=hash(floor(i.p.xy))-.5;
float3 hot=lerp(float3(1,.105,.018),float3(.95,.016,.24),_First);
float3 cool=lerp(float3(.06,.48,.99),float3(.32,.068,.95),_First);
float fade=smoothstep(.34,.55,i.uv.x);
for(int j=0;j<3;j++){
 float s=j-1;
 float2 q=p+float2(.077*s,.058*cos(t+s));
 q.x+=.082*sin(q.y*10+t+s*.71);
 q.y+=.044*sin(q.x*13-t);
 float d=length(q*float2(1.25,.8))+.017*sin(atan2(q.y,q.x)*5+t);
 float f=frac(d*65+.12*s);
 float3 ink=j==0?hot:j==1?cream:lerp(float3(.71,.96,.035),cool,_Ending);
 float mask=step(.091,d)*step(d,.307)*smoothstep(.15,.26,f)*(1-smoothstep(.64,.8,f));
 if(j!=1)mask*=lerp(step(0,q.y*s),1,_Ending);
 c=lerp(c,ink,mask*fade);
}
if(abs(p.x)<.001&&abs(p.y)>.39)c=cream;
if(abs(p.y)<.001&&abs(p.x)>.36&&abs(p.x)<.4)c=cream;
c+=grain*(.024+.22*c);
return half4(c,1);}
ENDHLSL
} } }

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
float chalk(float2 p){
 float2 b=floor(p),f=frac(p); f=f*f*(3-2*f);
 return lerp(lerp(hash(b),hash(b+float2(1,0)),f.x),lerp(hash(b+float2(0,1)),hash(b+1),f.x),f.y);
}
half4 frag(V i):SV_Target{
float3 n=normalize(i.n);float3 p=i.w;
float d=distance(_WorldSpaceCameraPos,p);
float2 uv=float2(p.x+.81*p.z,p.y+.005*p.z);
float2 stone=abs(n.y)>.7?p.xz:float2(p.x+.71*p.z,p.y);
float weather=chalk(stone*.42)*.55+chalk(stone*2.3)*.3+chalk(stone*11)*.15;
float closeup=1-smoothstep(.01,.052,max(length(ddx(stone)),length(ddy(stone))));
float pits=smoothstep(.65,.91,chalk(stone*38))*closeup;
float run=chalk(stone*float2(8,.29)+weather*.5);
float grainLayer=.62+.64*weather-.30*pits;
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
 if(track<.065&&p.z<6&&p.z>-17&&frac(p.z*.45)<.72)c=float3(.48,.39,.28)*pigment;
 }
 c*=grainLayer*(.65+.41*run);
 float oxide=smoothstep(.51,.74,run*.53+weather*.47)*saturate(1-abs(n.y));
 c=lerp(c,c*float3(1.12,.89,.74),oxide);
 float fog=1-exp(-d*d*.00055);
 float dust=chalk(float2(p.x*.08-_Time.y*.12,p.z*.22+p.y*.6));
 float light=pow(saturate(dot(normalize(p-_WorldSpaceCameraPos),normalize(float3(-.38,.14,1)))),5);
 c=lerp(c*float3(.81,.88,.99),float3(.245,.275,.30)+light*float3(.36,.36,.34),fog);
 c+=float3(.092,.099,.103)*exp(-abs(p.y)*.66)*dust*smoothstep(3,26,d);
 if(abs(n.y)>.91){
 float pools=smoothstep(.49,.55,weather);
 c+=pools*float3(.078,.084,.09)*pow(1-abs(dot(n,normalize(p-_WorldSpaceCameraPos))),3);
 }
 // Restrict the cold silver grade to the factory. Preserve warm valve markers.
 float value=dot(c,float3(.2126,.7152,.0722));
 float marker=smoothstep(.69,.9,min(_Ink.r,_Ink.g));
 float3 silver=value*lerp(float3(.78,.88,.96),float3(1.03,1.02,.99),smoothstep(.02,.44,value));
 c=lerp(silver,c,lerp(.19,.72,marker));
 c*=lerp(.68,1.0,smoothstep(.01,.32,value));
}else{
 c=_Ink.rgb*(.49+.22*step(.04,l)+.27*step(.52,l))*(.98+grit*.085);
 if(abs(n.y)>.93)c*=.81+.12*step(.25,frac((p.z+.28*p.x)*.19));
 c*=grainLayer;
 float shafts=smoothstep(.49,.57,frac(.057*p.x-.084*p.z+.03*p.y));
 c*=lerp(float3(.39,.46,.66),float3(1,.89,.73),shafts);
 if(abs(n.y)>.85){
   float3 pool=0;
   for(int j=0;j<3;j++){
     float2 site=j==0?float2(-14,18):(j==1?float2(14,-3):float2(-6,-25));
     float2 delta=p.xz-site;
     pool+=(j==0?float3(.19,.07,.85):(j==1?float3(.94,.085,.17):float3(.36,.74,.045)))*exp(-length(delta*float2(.6,.21)));
   }
   c+=pool*(.48+weather*.55);
 }
 c=lerp(c,float3(.57,.59,.78),1-exp(-d*d*.00073));
}
// A low bank of moving mist, with open air around nearby controls.
float2 drift=p.xz*.067+float2(.047,-.014)*_Time.y;
float veil=chalk(drift)+.38*chalk(drift*2.9+float2(0,_Time.y*.037));
float elevation=_Paper<.5?abs(p.y):abs(p.y+2.7);
float bank=exp(-elevation*.29)*smoothstep(.25,1.07,veil);
float reach=smoothstep(2.8,23.,d);
float density=_Paper<.5?.21:.095;
float3 mist=_Paper<.5?float3(.48,.53,.56):float3(.64,.66,.86);
c=lerp(c,mist,saturate(reach*(density+bank*.42)));
return half4(c,1);}
ENDHLSL
} } }

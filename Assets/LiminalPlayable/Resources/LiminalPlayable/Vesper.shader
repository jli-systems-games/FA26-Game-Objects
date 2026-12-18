Shader "Liminal/Vesper" {
Properties { _Phase("Sunset",Float)=0 _Choice("First",Float)=0 }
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
float3 view=normalize(i.w-_WorldSpaceCameraPos);
float3 sun=normalize(float3(.105,lerp(.235,-.026,_Phase),1));
float3 low=float3(.038,.047,.086);
float3 dusk=lerp(float3(.205,.175,.225),float3(.115,.15,.34),saturate(-_Choice));
dusk=lerp(dusk,float3(.37,.105,.128),saturate(_Choice));
float3 gold=float3(1,.49,.132);
float3 c;
if(i.n.y>.9){
 float ripple=hash(floor(float2(p.x*2.2,p.z*19)+float2(0,_Time.y*.65)));
 float3 ray=reflect(view,float3(0,1,0));
 float2 delta=ray.xy-sun.xy;
 float front=smoothstep(.05,.6,ray.z);
 float glint=front*exp(-abs(delta.x+.042*(ripple-.5))*17-abs(delta.y)*3);
 float band=step(abs(delta.x+.05*(ripple-.5)),.012+.085*ripple*ripple)*front;
 c=lerp(low,dusk,.14+.48*pow(1-saturate(ray.y),5));
 c+=gold*(glint*(.2+.58*ripple)+band*step(.62,ripple)*exp(-abs(delta.y)*6))*(1-.52*_Phase);
 float2 tile=abs(frac(p.xz/3)-.5);
 c*=1-.28*step(.494,max(tile.x,tile.y));
}else{
 float h=max(0.,view.y);
 float d=length(view-sun);
 float light=pow(saturate(dot(normalize(float3(view.x,.001,view.z)),float3(.104,0,.994))),6);
 c=lerp(dusk,low,smoothstep(.04,.79,h));
 c=lerp(c,float3(.92,.37,.145),exp(-h*7)*(.38+.57*light));
 c+=gold*(.48*exp(-d*5)+.65*exp(-d*17));
 float haze=sin(h*148.+.65*sin(view.x*12+_Time.y*.055)+sin(view.x*19.));
 c+=float3(.12,.064,.028)*smoothstep(.82,.96,haze)*exp(-h*6)*light;
 float disc=1-smoothstep(.112,.115,d);
 c=lerp(c,lerp(float3(1,.56,.19),float3(1,.97,.73),smoothstep(-.115,.05,view.y-sun.y)),disc);
}
return half4(c*(1+grain*.115)+grain*.006,1);
}
ENDHLSL
} } }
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
float3 amber=float3(1,.26,.074);
float3 mist=float3(.20,.115,.22);
float3 dark=float3(.009,.011,.034);
float2 q=p.xy-float2(-3,10);
float r=length(q);
float beam=pow(saturate(.5+.5*cos(p.z*.79+p.x*.44+p.y*.62)),8);
if(_Mode<.5){
    c=lerp(float3(.62,.18,.12),dark,smoothstep(0,26,p.y));
    c+=amber*.53*exp(-abs(r-9)*.27);
    c=lerp(c,float3(1,.69,.33),1-smoothstep(8.94,9.02,r));
    float eclipse=length(q-float2(.75,1.65));
    c=lerp(c,dark+.095*mist,1-smoothstep(8.86,8.94,eclipse));
    c+=float3(.52,.16,.08)*exp(-p.y*.22);
}else if(_Mode<1.5){
    float ripple=hash(floor(p.xz*float2(.9,31)))-.5;
    float2 tile=abs(frac(p.xz/float2(3,5))-.5);
    c=dark+.045*float3(.36,.43,.85)*(1+beam);
    float k=abs(p.x+2+1.6*ripple);
    c+=amber*exp(-k*.31)*smoothstep(-18,22,p.z)*(.33+.21*ripple);
    for(int j=0;j<3;j++){
        float2 v=p.xz-float2((j-1)*10,j==0?3:(j==1?-3:8));
        float3 tint=j==0?float3(.25,.08,1):(j==1?float3(1,.045,.125):float3(.55,.92,.06));
        c+=tint*(.31*exp(-length(v)*.75)+.18*exp(-abs(v.x+ripple*.72)*1.6-abs(v.y)*.18));
    }
    c*=1-.63*step(.495,max(tile.x,tile.y));
}else{
    float edge=saturate(dot(i.n,normalize(float3(-.48,.22,.85))));
    c=dark+float3(.032,.043,.097)*(.22+.65*step(.2,edge)+.53*step(.66,edge));
    c+=amber*(.14*beam+.23*edge)*saturate(.85+p.z*.02);
    if(_Mode>2.5)c*=.26;
    c+=mist*.52*exp(-max(0,p.y)*.32);
}
float dist=length(i.w-_WorldSpaceCameraPos);
if(_Mode>.5)c=lerp(c,mist,.63*smoothstep(7,54,dist));
return half4(c*(.935+.13*streak+grain*.19)+grain*.006,1);
}
ENDHLSL
} } }
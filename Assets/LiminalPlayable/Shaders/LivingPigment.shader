Shader "LiminalPlayable/LivingPigment"
{
 Properties { _ColorA("Core",Color)=(.76,.4,.48,1) _ColorB("Edge",Color)=(.27,.64,.57,1) _Growth("Awakening",Range(0,1))=0 }
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {Tags {"LightMode"="UniversalForward"} HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A{float4 p:POSITION;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;};
 CBUFFER_START(UnityPerMaterial) float4 _ColorA,_ColorB;float _Growth; CBUFFER_END
 V vert(A i){V o;o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(i.n);return o;}
 half4 frag(V i):SV_Target
 {
 float3 n=normalize(i.n);float facing=abs(dot(n,normalize(GetWorldSpaceViewDir(i.world))));
 float pattern=sin(i.world.x*1.7+i.world.z*.8)*sin(i.world.y*1.3-i.world.z*.6)*.10;
 float grain=(frac(sin(dot(floor(i.world*42),float3(12.9898,78.233,31.71)))*43758.5453)-.5)*.055;
 // Stable world-space grain: no frame-random noise, no emissive pulses.
 float mixValue=saturate((1-facing)*.8+pattern+grain);
 float3 pigment=lerp(_ColorA.rgb,_ColorB.rgb,mixValue);
 float light=dot(n,normalize(float3(-.4,-.8,.3)))*.5+.5;
 float band=.62+.15*smoothstep(.4,.43,light)+.17*smoothstep(.73,.76,light);
 float3 c=lerp(float3(.43,.47,.46),pigment,.30+_Growth*.70)*band;
 float depth=distance(GetCameraPositionWS(),i.world);c=lerp(c,unity_FogColor.rgb,1-exp(-depth*depth*.00009));return half4(c,1);
 }
 ENDHLSL}
 }
}

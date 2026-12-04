Shader "LiminalPlayable/PollutedSky"
{
 Properties {_Zenith("Overcast sky",Color)=(.19,.21,.22,1) _Horizon("Pollution",Color)=(.39,.405,.39,1)}
 SubShader {Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"} Cull Off ZWrite Off
 Pass {HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A{float4 vertex:POSITION;};struct V{float4 position:SV_POSITION;float3 ray:TEXCOORD0;};
 CBUFFER_START(UnityPerMaterial) float4 _Zenith,_Horizon; CBUFFER_END
 V vert(A i){V o;o.position=TransformObjectToHClip(i.vertex.xyz);o.ray=i.vertex.xyz;return o;}
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 float noise(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
 half4 frag(V i):SV_Target{float3 d=normalize(i.ray);float2 uv=d.xz/(abs(d.y)+.3)*2+float2(_Time.y*.006,0);float n=noise(uv)*.6+noise(uv*2.8)*.28+noise(uv*6.1)*.12;float3 c=lerp(_Horizon.rgb,_Zenith.rgb,smoothstep(-.05,.75,d.y));c*=.82+n*.26;return half4(c,1);}
 ENDHLSL }}
}

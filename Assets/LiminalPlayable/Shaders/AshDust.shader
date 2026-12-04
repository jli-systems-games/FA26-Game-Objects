Shader "LiminalPlayable/AshDust"
{
 Properties {_BaseColor("Ash",Color)=(.55,.52,.45,.2)}
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass {HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A {float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};struct V{float4 pos:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
 CBUFFER_START(UnityPerMaterial) float4 _BaseColor; CBUFFER_END
 V vert(A i){V o;o.pos=TransformObjectToHClip(i.vertex.xyz);o.color=i.color*_BaseColor;o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target{float2 p=(i.uv-.5)*2;float a=exp(-dot(p,p)*3)*saturate(1-dot(p,p));return half4(i.color.rgb,i.color.a*a);}
 ENDHLSL }}
}

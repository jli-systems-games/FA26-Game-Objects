Shader "LiminalPlayable/ConcreteIllustrated"
{
 Properties { _BaseMap("Concrete",2D)="white"{} _BaseColor("Pigment",Color)=(.7,.72,.67,1) _Industrial("Industrial weathering",Range(0,1))=0 }
 SubShader { Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}
 Pass { Tags {"LightMode"="UniversalForward"} HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct A {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct V {float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 world:TEXCOORD1;float2 uv:TEXCOORD2;float fog:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID};
 TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
 CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST,_BaseColor;float _Industrial; CBUFFER_END
 V vert(A i){V o;UNITY_SETUP_INSTANCE_ID(i);UNITY_TRANSFER_INSTANCE_ID(i,o);o.world=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.world);o.n=TransformObjectToWorldNormal(i.n);o.uv=TRANSFORM_TEX(i.uv,_BaseMap);o.fog=ComputeFogFactor(o.p.z);return o;}
 half4 frag(V i):SV_Target {UNITY_SETUP_INSTANCE_ID(i);float3 n=normalize(i.n);float light=dot(n,normalize(float3(-.4,.8,-.3)))*.5+.5;
 float band=.49+.16*smoothstep(.37,.40,light)+.20*smoothstep(.72,.75,light);
 float paper=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).r;
 float stain=sin(i.world.x*.57+i.world.z*.29)*sin(i.world.y*.11+i.world.z*.13)*.5+.5;
 float streak=pow(abs(sin(i.world.x*3.1+i.world.z*2.3)),14)*.10;
 float2 ground=i.world.xz;
 float pores=frac(sin(dot(floor(ground*31+i.world.y*11),float2(127.1,311.7)))*43758.5453);
 float grainVisibility=1-smoothstep(.018,.055,max(length(ddx(ground)),length(ddy(ground))));
 float casting=.95+.035*sin(ground.y*.48+sin(ground.x*.26)*2);
 casting-=.06*grainVisibility*smoothstep(.83,.99,pores);
 float3 white=_BaseColor.rgb*band*(.80+paper*.28)*casting;
 float3 worn=_BaseColor.rgb*band*(.58+paper*.45)*(1-stain*.20-streak);
 float3 c=lerp(white,worn,_Industrial);
 float rim=1-abs(dot(n,normalize(GetWorldSpaceViewDir(i.world))));c*=1-.16*smoothstep(.75,.94,rim);
 float depth=distance(GetCameraPositionWS(),i.world);c=lerp(c,unity_FogColor.rgb,1-exp(-depth*depth*.00009));return half4(c,1);}
 ENDHLSL }
 }
}


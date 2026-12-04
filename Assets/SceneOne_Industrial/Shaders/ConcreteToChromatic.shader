Shader "SceneOne/ConcreteToChromatic"
{
    Properties
    {
        _ConcreteColor("Concrete",Color)=(.29,.30,.29,1)
        _Pink("Inner pink",Color)=(.90,.39,.60,1)
        _Yellow("Mid yellow",Color)=(.78,.86,.12,1)
        _Green("Outer cyan green",Color)=(.02,.72,.42,1)
        _GrainTex("Surface grain",2D)="white"{}
        _Awaken("Awakening",Range(0,1))=0
        _GrainAmount("Colour grain",Range(0,.4))=.14
    }
    SubShader
    {
        Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
        Pass
        {
            Tags {"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct A{float4 positionOS:POSITION;float3 normalOS:NORMAL;float2 uv:TEXCOORD0;};
            struct V{float4 positionCS:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;float2 uv:TEXCOORD2;float fog:TEXCOORD3;};
            TEXTURE2D(_GrainTex);SAMPLER(sampler_GrainTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _ConcreteColor,_Pink,_Yellow,_Green,_GrainTex_ST;
            float _Awaken,_GrainAmount;
            CBUFFER_END
            V vert(A i){V o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.world=TransformObjectToWorld(i.positionOS.xyz);o.normal=TransformObjectToWorldNormal(i.normalOS);o.uv=TRANSFORM_TEX(i.uv,_GrainTex);o.fog=ComputeFogFactor(o.positionCS.z);return o;}
            half4 frag(V i):SV_Target
            {
                float3 n=normalize(i.normal),view=normalize(GetWorldSpaceViewDir(i.world));
                float grain=SAMPLE_TEXTURE2D(_GrainTex,sampler_GrainTex,i.uv).r;
                float t=saturate(pow(1-saturate(dot(n,view)),.65)+(grain-.7)*_GrainAmount*2);
                float3 chroma=lerp(_Pink.rgb,_Yellow.rgb,smoothstep(.0,.5,t));
                chroma=lerp(chroma,_Green.rgb,smoothstep(.45,.9,t));
                float3 cement=_ConcreteColor.rgb*(.72+grain*.38);
                float3 col=lerp(cement,chroma,_Awaken);
                Light l=GetMainLight();float diffuse=saturate(dot(n,l.direction));
                float3 lit=col*(.30+diffuse*.70)*lerp(float3(1,1,1),l.color,.55)+chroma*_Awaken*.13;
                return half4(MixFog(lit,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}

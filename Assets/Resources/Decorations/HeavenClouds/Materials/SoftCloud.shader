Shader "Heaven Clouds/Soft Cloud"
{
    Properties
    {
        _Sunlit ("Sunlit cloud", Color) = (1.0, 0.985, 0.95, 1.0)
        _Shade ("Cloud shadow", Color) = (0.58, 0.69, 0.84, 1.0)
    }
    CGINCLUDE
    #include "UnityCG.cginc"

    fixed4 _Sunlit;
    fixed4 _Shade;

    struct CloudVertex
    {
        float4 vertex : POSITION;
        float3 normal : NORMAL;
        float2 uv : TEXCOORD0;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct CloudOutput
    {
        float4 pos : SV_POSITION;
        half3 worldNormal : TEXCOORD0;
        half2 cloudUV : TEXCOORD1;
        UNITY_FOG_COORDS(2)
        UNITY_VERTEX_OUTPUT_STEREO
    };

    CloudOutput vert(CloudVertex v)
    {
        UNITY_SETUP_INSTANCE_ID(v);
        CloudOutput o;
        UNITY_INITIALIZE_OUTPUT(CloudOutput, o);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        o.pos = UnityObjectToClipPos(v.vertex);
        o.worldNormal = UnityObjectToWorldNormal(v.normal);
        o.cloudUV = v.uv;
        UNITY_TRANSFER_FOG(o, o.pos);
        return o;
    }

    fixed4 frag(CloudOutput i) : SV_Target
    {
        half3 sun = normalize(half3(-0.53h, 0.83h, -0.12h));
        half facing = saturate(0.50h + 0.50h * dot(normalize(i.worldNormal), sun));
        half cavity = 1.0h - saturate(i.cloudUV.x);
        half value = smoothstep(0.04h, 0.97h, 0.79h * facing + 0.21h * saturate(i.cloudUV.y) - 0.49h * cavity);
        fixed4 color = lerp(_Shade, _Sunlit, value);
        UNITY_APPLY_FOG(i.fogCoord, color);
        color.a = 1;
        return color;
    }
    ENDCG
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Back
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            ENDCG
        }
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="Always" }
            Cull Back
            ZWrite On
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            ENDCG
        }
    }
    Fallback Off
}

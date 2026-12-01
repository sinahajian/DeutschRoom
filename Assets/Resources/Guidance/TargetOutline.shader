Shader "DeutschRoom/TargetHelpOutline"
{
    Properties
    {
        _Color ("Guide blue", Color) = (0.10, 0.58, 1, 0.24)
        _Thickness ("Outline width", Float) = 0.012
        _Outline ("Expand outline", Float) = 0
        _StencilRef ("Guide mask bit", Float) = 64
        _StencilComp ("Guide mask compare", Float) = 8
        _StencilPass ("Guide mask operation", Float) = 2
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Overlay" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            ZWrite Off
            ZTest Always
            Cull [_Cull]
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil
            {
                Ref [_StencilRef]
                ReadMask [_StencilRef]
                WriteMask [_StencilRef]
                Comp [_StencilComp]
                Pass [_StencilPass]
            }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Thickness;
                float _Outline;
                float _Cull;
                float _StencilRef;
                float _StencilComp;
                float _StencilPass;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                if (_Outline > 0.5)
                    positionWS += TransformObjectToWorldNormal(input.normalOS) * _Thickness;
                output.positionCS = TransformWorldToHClip(positionWS);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target { return _Color; }
            ENDHLSL
        }
    }
}

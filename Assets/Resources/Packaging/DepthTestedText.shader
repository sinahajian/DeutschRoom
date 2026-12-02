Shader "DeutschRoom/Packaging Text"
{
    Properties { _MainTex ("Font atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input { float4 position : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Output { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            Output vert(Input v) { Output o; o.position=TransformObjectToHClip(v.position.xyz); o.uv=v.uv; o.color=v.color; return o; }
            half4 frag(Output i) : SV_Target { half4 c=i.color; c.a*=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a; return c; }
            ENDHLSL
        }
    }
}

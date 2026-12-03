Shader "DeutschRoom/Basin Water"
{
    Properties
    {
        _Tint("Water tint",Color)=(0.24,0.48,0.56,0.16)
        _Fill("Fill",Range(0,1))=1
        _Running("Running",Float)=0
        _Aspect("Aspect",Float)=1
        _DrainUV("Drain centre",Vector)=(0.5,0.5,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float4 _DrainUV;
                float _Fill,_Running,_Aspect;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                float2 p=(v.uv-_DrainUV.xy)*float2(_Aspect,1);
                float radius=length(p);
                v.positionOS.y-=0.004*(1-_Running)*(1-_Fill)*exp(-radius*25);
                o.world=TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(o.world);o.uv=v.uv;
                return o;
            }
            half4 Frag(Varyings i):SV_Target
            {
                float2 p=(i.uv-_DrainUV.xy)*float2(_Aspect,1);
                float radius=length(p);
                float wave=sin(radius*70-_Time.y*5);
                float glint=pow(saturate(wave),14)*(.015+.025*_Running)*exp(-radius*3);
                float fresnel=pow(1-saturate(normalize(GetWorldSpaceViewDir(i.world)).y),4);
                half3 colour=lerp(_Tint.rgb,half3(.85,.94,.96),glint+fresnel*.25);
                float fade=saturate(_Fill*30);
                float drain=1-(1-_Running)*(1-_Fill)*exp(-radius*35)*.6;
                return half4(colour,(_Tint.a+glint+fresnel*.08)*fade*drain);
            }
            ENDHLSL
        }
    }
}

Shader "DeutschRoom/HouseMirror"
{
    Properties
    {
        _ReflectionTex ("Reflection", 2D) = "black" {}
        _Tint ("Silvered glass tint", Color) = (0.93, 0.955, 0.95, 1)
        _EdgeColor ("Glass edge", Color) = (0.42, 0.55, 0.52, 1)
        _BevelWidth ("Bevel width (m)", Float) = 0.006
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_ReflectionTex); SAMPLER(sampler_ReflectionTex);
            // Deliberately outside UnityPerMaterial: _ReflectionVP is a per-frame matrix
            // that cannot be declared in Properties, so the SRP batcher would not upload it.
            float4x4 _ReflectionVP;
            float4 _MirrorNormal;
            float4 _MirrorSize;
            half4 _Tint;
            half4 _EdgeColor;
            float _BevelWidth;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 reflection : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 local : TEXCOORD2;
            };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(world);
                o.reflection = mul(_ReflectionVP, float4(world, 1));
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.local = v.positionOS.xy;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS);
                // Only the front face is silvered; the thin sides and back are plain glass edge.
                half front = saturate((dot(n, _MirrorNormal.xyz) - 0.85) * 8.0);

                Light light = GetMainLight();
                half3 edge = _EdgeColor.rgb * (SampleSH(n) + light.color * saturate(dot(n, light.direction)) * 0.6);

                float2 uv = i.reflection.xy / i.reflection.w * .5 + .5;
                // _ReflectionVP uses the render-texture GPU projection. Convert NDC
                // to the texture origin on Metal/D3D; OpenGL starts at the bottom.
                #if UNITY_UV_STARTS_AT_TOP
                    uv.y = 1.0 - uv.y;
                #endif
                half3 mirror = SAMPLE_TEXTURE2D(_ReflectionTex, sampler_ReflectionTex, uv).rgb * _Tint.rgb;

                // Narrow ground bevel around the glass: slightly darker, greener and less sharp.
                float2 toEdge = (0.5 - abs(i.local)) * _MirrorSize.xy;
                half bevel = 1.0 - smoothstep(0.0, _BevelWidth, min(toEdge.x, toEdge.y));
                mirror = lerp(mirror, mirror * 0.62 + edge * 0.18, bevel);

                return half4(lerp(edge, mirror, front), 1);
            }
            ENDHLSL
        }
    }
}

// Grass with noise patches, so it never repeats, and a dirt path and a pond painted by a mask that covers MapSize meters around the origin
Shader "ToonGround"
{
    Properties
    {
        _GrassMap("Grass Blades", 2D) = "white" {}
        _GrassColor("Grass Color", Color) = (0.486, 0.761, 0.259, 1)
        _GrassPatchColor("Grass Patch Color", Color) = (0.427, 0.702, 0.227, 1)
        _PatchSize("Patch Size (Meters)", Float) = 6
        _PatchThreshold("Patch Threshold", Range(0, 1)) = 0.62
        _DirtMap("Dirt", 2D) = "white" {}
        _WaterMap("Water", 2D) = "white" {}
        _MaskMap("Mask (R Path, G Pond)", 2D) = "black" {}

        [HideInInspector] [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [HideInInspector] _Cull("Cull", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "Ground"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vertex
            #pragma fragment Fragment

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "ToonMap.hlsl"

            TEXTURE2D(_GrassMap);
            SAMPLER(sampler_GrassMap);
            TEXTURE2D(_DirtMap);
            SAMPLER(sampler_DirtMap);
            TEXTURE2D(_WaterMap);
            SAMPLER(sampler_WaterMap);
            TEXTURE2D(_MaskMap);
            SAMPLER(sampler_MaskMap);

            half3 _GrassColor;
            half3 _GrassPatchColor;
            float _PatchSize;
            float _PatchThreshold;

            static const float MapSize = 100;
            static const float GrassSize = 6;
            static const float DirtSize = 5;
            static const float WaterSize = 6;
            static const float2 WaterSpeed = float2(0.02, 0.012);
            static const half RimStart = 0.38;
            static const half RimStrength = 0.75;
            static const half PatchCoverage = 0.31; // Of the default threshold

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vertex(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            // 0 outside and 1 inside, smoothed over a pixel
            half Edge(half edge, half value)
            {
                half width = max(fwidth(value), 0.0001);
                return smoothstep(edge - width, edge + width, value);
            }

            // Integer hash, the sine ones break down far from the origin
            float2 Gradient(float2 cell)
            {
                uint2 n = asuint(int2(cell));
                uint hash = n.x * 1597334673u ^ n.y * 3812015801u;
                hash = (hash ^ (hash >> 16)) * 2246822519u;
                float2 direction;
                sincos((hash >> 16) / 65536.0 * TWO_PI, direction.y, direction.x);
                return direction;
            }

            float GradientNoise(float2 position)
            {
                float2 cell = floor(position);
                float2 f = position - cell;
                float2 t = f * f * f * (f * (f * 6 - 15) + 10);
                float bottom = lerp(dot(Gradient(cell), f), dot(Gradient(cell + float2(1, 0)), f - float2(1, 0)), t.x);
                float top = lerp(dot(Gradient(cell + float2(0, 1)), f - float2(0, 1)), dot(Gradient(cell + 1), f - 1), t.x);
                return lerp(bottom, top, t.y);
            }

            half3 GrassColor(float2 position)
            {
                float2 cell = position / _PatchSize;
                float noise = 0.5 + GradientNoise(cell) + 0.25 * GradientNoise(cell * 2.03 + 17.3);
                half patch = Edge(_PatchThreshold, noise);

                // Far away the patches are only a few pixels wide and would shimmer
                float2 footprint = fwidth(cell);
                patch = lerp(patch, PatchCoverage, smoothstep(0.08, 0.25, max(footprint.x, footprint.y)));

                half3 blades = SAMPLE_TEXTURE2D(_GrassMap, sampler_GrassMap, position / GrassSize).rgb;
                return lerp(_GrassColor, _GrassPatchColor, patch) * blades;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float2 position = input.positionWS.xz;
                half3 grass = GrassColor(position);
                half3 dirt = SAMPLE_TEXTURE2D(_DirtMap, sampler_DirtMap, position / DirtSize).rgb;
                half3 water = SAMPLE_TEXTURE2D(_WaterMap, sampler_WaterMap, position / WaterSize + _Time.y * WaterSpeed).rgb;
                half2 mask = SAMPLE_TEXTURE2D(_MaskMap, sampler_MaskMap, position / MapSize + 0.5).rg;

                half3 color = grass * lerp(1, RimStrength, Edge(RimStart, max(mask.r, mask.g)));
                color = lerp(color, dirt, Edge(0.5, mask.r));
                color = lerp(color, water, Edge(0.5, mask.g));

                color = ApplyToonLight(color, float3(0, 1, 0), input.positionWS);
                return half4(ApplyFog(color, input.positionWS), 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Lit/DEPTHNORMALS"
    }
}

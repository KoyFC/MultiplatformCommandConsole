// Two flat tones and an outline around the silhouette, with a color and an alpha per renderer set with MeshRenderer.SetShaderUserValue
Shader "Toon"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _Cull("Cull", Float) = 2

        // Each model marks its pixels with a number and its outline is not drawn over them
        _StencilRef("Stencil Ref", Float) = 1
        // Zero removes the mark afterward, so another model with the same number keeps its outline
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilFail("Stencil Fail", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"

        static const float OutlineWidth = 0.03;
        static const float OutlinePull = 0.05;
        static const half4 OutlineColor = half4(0.03, 0.02, 0.02, 1);
        static const half ShadeStrength = 0.7;
        static const half LightThreshold = 0.6;

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 normalWS : TEXCOORD0;
            float2 uv : TEXCOORD1;
        };

        // The high byte of the user value. 0 means that nothing was set
        half GetRendererAlpha()
        {
            return unity_RendererUserValue == 0 ? 1.0 : (unity_RendererUserValue >> 24) / 255.0;
        }
        ENDHLSL

        Pass
        {
            Name "Toon"
            Tags { "LightMode" = "UniversalForward" }
            // With the MSAA of the RP assets the alpha is real transparency, with no sorting or other materials,
            // and the stencil of each sample keeps the outline from filling the body
            AlphaToMask On
            Stencil { Ref [_StencilRef] Pass Replace }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half3 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;

                // 0 means that no color was set
                uint packedColor = unity_RendererUserValue;
                if (packedColor != 0)
                    color *= SRGBToLinear(half3(packedColor & 0xFF, (packedColor >> 8) & 0xFF, (packedColor >> 16) & 0xFF) / 255.0);

                bool isLit = dot(normalize(input.normalWS), _MainLightPosition.xyz) > LightThreshold;
                return half4(isLit ? color : color * ShadeStrength, GetRendererAlpha());
            }
            ENDHLSL
        }

        // A bigger copy of the model where only the back faces are drawn, after the model and outside its mark
        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Front
            AlphaToMask On
            Stencil { Ref [_StencilRef] Comp NotEqual Fail [_StencilFail] }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            float4 Vertex(Attributes input) : SV_POSITION
            {
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz) + TransformObjectToWorldNormal(input.normalOS) * OutlineWidth;

                // Pulled toward the camera, so the ground does not cover it where the model touches it
                return TransformWorldToHClip(positionWS + GetWorldSpaceNormalizeViewDir(positionWS) * OutlinePull);
            }

            half4 Fragment() : SV_Target
            {
                return half4(OutlineColor.rgb, GetRendererAlpha());
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Lit/DEPTHNORMALS"
    }
}

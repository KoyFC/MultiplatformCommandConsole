// The two flat tones and outline of Toon.shader for the map, with shadows and fog
Shader "ToonEnvironment"
{
    Properties
    {
        [MainTexture] _BaseMap("Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _Cull("Cull", Float) = 2

        // Each model marks its pixels with a number and its outline is not drawn over them
        _StencilRef("Stencil Ref", Float) = 8
        // Zero removes the mark afterward, so another model with the same number keeps its outline
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilFail("Stencil Fail", Float) = 1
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

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 normalWS : TEXCOORD0;
            float2 uv : TEXCOORD1;
            float3 positionWS : TEXCOORD2;
        };
        ENDHLSL

        Pass
        {
            Name "Toon"
            Tags { "LightMode" = "UniversalForward" }
            Stencil { Ref [_StencilRef] Pass Replace }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "ToonMap.hlsl"

            Varyings Vertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half3 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb * _BaseColor.rgb;
                color = ApplyToonLight(color, input.normalWS, input.positionWS);
                return half4(ApplyFog(color, input.positionWS), 1);
            }
            ENDHLSL
        }

        // A bigger copy of the model where only the back faces are drawn, after the model and outside its mark
        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Front
            Stencil { Ref [_StencilRef] Comp NotEqual Fail [_StencilFail] }

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "ToonMap.hlsl"

            Varyings Vertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz) + TransformObjectToWorldNormal(input.normalOS) * OutlineWidth;
                output.positionWS = positionWS;

                // Pulled toward the camera, so the ground does not cover it where the model touches it
                output.positionCS = TransformWorldToHClip(positionWS + GetWorldSpaceNormalizeViewDir(positionWS) * OutlinePull);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(ApplyFog(OutlineColor.rgb, input.positionWS), 1);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/SHADOWCASTER"
        UsePass "Universal Render Pipeline/Lit/DEPTHONLY"
        UsePass "Universal Render Pipeline/Lit/DEPTHNORMALS"
    }
}

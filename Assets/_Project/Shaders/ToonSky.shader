// A cartoon sky with a sun, clouds and two layers of hills. The fog uses the near hill color, so the ground melts into them
Shader "ToonSky"
{
    Properties
    {
        _TopColor("Top", Color) = (0.25, 0.66, 0.96, 1)
        _HorizonColor("Horizon", Color) = (0.8, 0.94, 1, 1)
        _SunColor("Sun", Color) = (1, 0.93, 0.45, 1)
        _SunSize("Sun Radius (Degrees)", Float) = 4
        _SunElevation("Sun Elevation (Degrees)", Float) = 22
        _CloudColor("Cloud", Color) = (1, 1, 1, 1)
        _CloudShadeColor("Cloud Shade", Color) = (0.86, 0.93, 1, 1)
        _CloudThreshold("Cloud Threshold", Range(0, 1)) = 0.57
        _HillFarColor("Far Hills", Color) = (0.6, 0.82, 0.48, 1)
        _HillColor("Hills", Color) = (0.43, 0.7, 0.23, 1)
        _HillJaggedness("Hill Jaggedness", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _SunColor;
                float _SunSize;
                float _SunElevation;
                half4 _CloudColor;
                half4 _CloudShadeColor;
                float _CloudThreshold;
                half4 _HillFarColor;
                half4 _HillColor;
                float _HillJaggedness;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vertex(float4 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.direction = positionOS.xyz;
                return output;
            }

            // Positive values are inside, smoothed over a pixel
            float Fill(float value)
            {
                return saturate(value / max(fwidth(value), 0.0001) + 0.5);
            }

            float Hash(float3 p)
            {
                p = frac(p * 0.3183099 + 0.1);
                p *= 17.0;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(Hash(i), Hash(i + float3(1, 0, 0)), f.x),
                                 lerp(Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)), f.x), f.y),
                            lerp(lerp(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), f.x),
                                 lerp(Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)), f.x), f.y), f.z);
            }

            float Clouds(float3 p)
            {
                return Noise(p) * 0.72 + Noise(p * 2.03) * 0.22 + Noise(p * 4.01) * 0.06;
            }

            // Sine for round hills, triangle for mountains
            float Wave(float x)
            {
                float wave = sin(x);
                return lerp(wave, asin(wave) * 2 / PI, _HillJaggedness);
            }

            half3 DrawHills(half3 sky, half3 hill, float elevation, float height)
            {
                return lerp(sky, hill, Fill(height - elevation));
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float elevation = degrees(asin(direction.y));
                float azimuth = atan2(direction.x, direction.z);
                half3 color = lerp(_HorizonColor.rgb, _TopColor.rgb, saturate(elevation / 45));

                float2 sunAzimuth = normalize(_MainLightPosition.xz);
                float2 sunHeight;
                sincos(radians(_SunElevation), sunHeight.y, sunHeight.x);
                float3 sunDirection = float3(sunAzimuth.x * sunHeight.x, sunHeight.y, sunAzimuth.y * sunHeight.x);
                color = lerp(color, _SunColor.rgb, Fill(_SunSize - degrees(acos(saturate(dot(direction, sunDirection))))));

                float3 p = direction * float3(4, 8, 4) + float3(_Time.y * 0.02, 0, _Time.y * 0.01);
                float band = smoothstep(9, 15, elevation) * (1 - smoothstep(28, 36, elevation));
                float fade = (1 - band) * 0.35;
                float cloud = Fill(Clouds(p) - fade - _CloudThreshold);
                // The underside is where there is no cloud a bit below
                float lit = Fill(Clouds(p - float3(0, 0.45, 0)) - fade - _CloudThreshold);
                color = lerp(color, lerp(_CloudShadeColor.rgb, _CloudColor.rgb, lit), cloud * step(9, elevation));

                // Whole numbers of waves, so the hills close after a full turn
                float farHeight = 11.5 + 1.6 * Wave(azimuth * 5 + 1) + 0.8 * Wave(azimuth * 11 + 4);
                float nearHeight = 9.3 + 0.9 * Wave(azimuth * 7 + 2) + 0.4 * Wave(azimuth * 13);
                color = DrawHills(color, _HillFarColor.rgb, elevation, farHeight);
                color = DrawHills(color, _HillColor.rgb, elevation, nearHeight);

                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}

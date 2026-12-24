// Lighting shared by the map shaders, matches the two tones of Toon.shader
#ifndef TOON_MAP_INCLUDED
#define TOON_MAP_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

static const half ShadeStrength = 0.7;
static const half LightThreshold = 0.6;

// Only the hue of the light, its intensity would burn the flat colors
half3 GetLightTint()
{
    half3 color = _MainLightColor.rgb;
    return color / max(max(color.r, max(color.g, color.b)), 0.001);
}

half3 ApplyToonLight(half3 color, float3 normalWS, float3 positionWS)
{
    Light light = GetMainLight(TransformWorldToShadowCoord(positionWS), positionWS, half4(1, 1, 1, 1));
    bool isLit = dot(normalize(normalWS), light.direction) > LightThreshold && light.shadowAttenuation > 0.5;
    return color * GetLightTint() * (isLit ? 1.0 : ShadeStrength);
}

// Per pixel, the vertices of the ground are too far apart
half3 ApplyFog(half3 color, float3 positionWS)
{
    float depth = max(-TransformWorldToView(positionWS).z - _ProjectionParams.y, 0);
    return MixFog(color, ComputeFogFactorZ0ToFar(depth));
}

#endif

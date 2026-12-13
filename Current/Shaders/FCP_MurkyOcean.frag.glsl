#version 450

layout(location = 0) in vec4 vColor;
layout(location = 1) in vec2 vUv;       // x = adjusted elevation, y = raw elevation (negative under sea level)
layout(location = 2) in vec3 vWorldPos;

layout(location = 0) out vec4 outColor;

layout(set = 0, binding = 1) uniform FragmentUniforms
{
    vec4 SunDir;
    mat4 WorldToCamera;
    mat4 ViewProj;
} uFragment;

layout(set = 2, binding = 0) uniform MaterialUniforms
{
    float _FCPSoftOcean;
    vec4 _Color;      // @color @default = vec4(1.0, 1.0, 1.0, 1.0)
    vec4 _MainTex_ST; // @default = vec4(0.0, 0.0, 1.0, 1.0)
} uMaterial;

layout(set = 2, binding = 1) uniform sampler2D _MainTex;

layout(set = 2, binding = 2) uniform sampler2D _MacroTex; // global

const float BiomeTextureUVMultiplier = 40.0;
const float MacroTextureUVMultiplier = 3.0;

const float MaxSeaDepthAtElevation = -320.0;
const float MaxSeaDepthBiomeTexColMultiplier = 0.2;
const float SeaDepthPowFactor = 1.5;
const vec4  MaxSeaDepthColor = vec4(0.118, 0.153, 0.155, 1.0);

const float CoastMinElevation = -100.0;
const float CoastColorStrength = 0.07;

const vec3 NightColor = vec3(0.482, 0.603, 0.682);
const vec3 DayColor   = vec3(1.0, 1.0, 1.0);
const float DayNightStart = 0.45;
const float DayNightEnd   = 0.55;

const float WaterSpecularAttenuation = 0.15;
const float WaterShininess = 15.0;

vec2 sphereCoordsToUV(vec3 n)
{
    float ax = abs(n.x), ay = abs(n.y), az = abs(n.z);
    float maxAxis, uc, vc;
    if (ax >= ay && ax >= az) { maxAxis = ax; vc = n.y; uc = n.x > 0.0 ? -n.z : n.z; }
    else if (ay >= ax && ay >= az) { maxAxis = ay; uc = n.x; vc = n.y > 0.0 ? -n.z : n.z; }
    else { maxAxis = az; vc = n.y; uc = n.z > 0.0 ? n.x : -n.x; }
    return vec2(0.5 * (uc / maxAxis + 1.0), 0.5 * (vc / maxAxis + 1.0));
}

vec3 sunDiffuseLight(vec3 normal, vec3 lightDir)
{
    if (dot(lightDir, lightDir) < 1e-6)
        return DayColor;
    float light = 1.0 - (dot(normal, normalize(lightDir)) * 0.5 + 0.5);
    float t = (light - DayNightStart) / (DayNightEnd - DayNightStart);
    return mix(NightColor, DayColor, clamp(t, 0.0, 1.0));
}

vec4 oceanSpecularColor(vec3 normal, vec3 lightDir)
{
    vec3 viewDirection = -vec3(uFragment.WorldToCamera[0][2], uFragment.WorldToCamera[1][2], uFragment.WorldToCamera[2][2]); 
    return vec4(WaterSpecularAttenuation * pow(max(0.0, dot(reflect(-lightDir, normal), viewDirection)), WaterShininess));
}

void main()
{
    vec4 deepColor = mix(MaxSeaDepthColor, vec4(0.173, 0.204, 0.259, 1.0), 0.55 * uMaterial._FCPSoftOcean);
    vec3 normal = normalize(vWorldPos);
    vec2 uv = sphereCoordsToUV(normal) * vec2(1.0, -1.0); // unity textures are bottom up, repeat wrap does the rest

    vec4 fin = texture(_MainTex, uv * BiomeTextureUVMultiplier);
    // Soft keeps the vanilla texture and mixes in the murky texture's base tone.
    fin.rgb = mix(fin.rgb, vec3(0.15, 0.19, 0.16), 0.45 * uMaterial._FCPSoftOcean);
    fin *= texture(_MacroTex, uv * MacroTextureUVMultiplier);   // macro overlay, before sea depth (per getOceanColor)

    fin.rgb += vec3(0.013, 0.016, 0.030) * (1.0 - 0.55 * uMaterial._FCPSoftOcean);
    float elevY = min(vUv.y, 0.0);
    float depthFactor = pow(min(elevY / MaxSeaDepthAtElevation, 1.0), SeaDepthPowFactor);
    fin *= 1.0 - depthFactor * MaxSeaDepthBiomeTexColMultiplier;
    fin = mix(fin, deepColor, depthFactor);

    // Coast glow (shallow water brightens slightly).
    fin += (1.0 - min(elevY / CoastMinElevation, 1.0)) * CoastColorStrength;

    fin.rgb *= sunDiffuseLight(normal, uFragment.SunDir.xyz);
    fin += oceanSpecularColor(normal, uFragment.SunDir.xyz);
    fin.a = 1.0;
    outColor = fin;
}

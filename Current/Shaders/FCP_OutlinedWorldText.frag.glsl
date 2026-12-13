#version 450

layout(location = 1) in vec2 vUv;
layout(location = 0) out vec4 outColor;

layout(set = 2, binding = 0) uniform MaterialUniforms
{
    vec4 _Color;      // @color @default = vec4(1.0, 1.0, 1.0, 1.0)
    vec4 _MainTex_ST; // @default = vec4(0.0, 0.0, 1.0, 1.0)
} uMaterial;

layout(set = 2, binding = 1) uniform sampler2D _MainTex;

void main()
{
    float coverage = texture(_MainTex, vUv).a;
    // Keep the stroke inside each glyph so tightly packed atlas neighbours
    // cannot add stray marks or change the original silhouette.
    vec2 stepUV = 0.85 / vec2(textureSize(_MainTex, 0));
    float interior = coverage;
    const vec2 directions[4] = vec2[4](
        vec2(1, 0), vec2(0, 1), vec2(0.7071, 0.7071), vec2(0.7071, -0.7071));
    for (int i = 0; i < 4; ++i)
    {
        vec2 offset = directions[i] * stepUV;
        interior = min(interior, texture(_MainTex, vUv + offset).a);
        interior = min(interior, texture(_MainTex, vUv - offset).a);
    }

    vec3 ink = mix(vec3(1.0), vec3(0.045), interior / max(coverage, 0.001));
    outColor = vec4(ink, uMaterial._Color.a * coverage);
}

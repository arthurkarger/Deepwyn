#ifndef DEEPWYN_PLANE
#define DEEPWYN_PLANE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct Input { float3 pos: POSITION; float2 uv: TEXCOORD0; };
struct Pixel { float4 pos: SV_POSITION; float2 uv: TEXCOORD0; };
Pixel Vert(Input i) {
    Pixel o;
    o.pos=TransformObjectToHClip(i.pos);
    o.uv=i.uv;
    return o;
}
#endif

Shader "Deepwyn/Incident" {
 Properties { [PerRendererData] _MainTex("Incident RGB",2D)="white"{} }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "CanUseSpriteAtlas"="False"}
  Pass {
   Tags {"LightMode"="Universal2D"}
   Cull Off ZWrite Off Blend DstColor Zero ColorMask RGB
   HLSLPROGRAM
   #pragma vertex VS
   #pragma fragment PS
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   struct A {float3 p:POSITION; float2 uv:TEXCOORD0;};
   struct V {float4 p:SV_POSITION; float2 uv:TEXCOORD0;};
   V VS(A a){
       V o; o.p=TransformObjectToHClip(a.p); o.uv=a.uv; return o;
   }
   // Attenuate the already lit scene, including normal-mapped sprites.
   // Samples are world cells with overlapping gutters, independent of the camera.
   half4 PS(V i):SV_Target {
       return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
   }
   ENDHLSL
  }
 }
}

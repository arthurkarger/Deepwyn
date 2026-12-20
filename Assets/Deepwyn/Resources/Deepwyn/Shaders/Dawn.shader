Shader "Deepwyn/Dawn" {
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
  Pass {
   Tags { "LightMode"="Universal2D" }
   Cull Off ZWrite Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Sky
   #include "Plane.hlsl"
   CBUFFER_START(UnityPerMaterial)
   half4 _SkyTop, _SkyLow;
   CBUFFER_END
   half4 Sky(Pixel i):SV_Target {
       float band=floor(saturate((i.uv.y-.3)*1.47)*54.)/54.;
       return half4(lerp(_SkyLow.rgb,_SkyTop.rgb,band),1);
   }
   ENDHLSL
  }
 }
}

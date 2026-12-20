Shader "Deepwyn/Motes" {
 Properties { _MainTex("Particle",2D)="white"{} }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
  Pass {
   Tags { "LightMode"="Universal2D" }
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex VS
   #pragma fragment PS
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   struct Data {float4 p:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
   struct Frag {float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
   Frag VS(Data v){Frag o;o.p=TransformObjectToHClip(v.p.xyz);o.c=v.c;o.uv=v.uv;return o;}
   half4 PS(Frag i):SV_Target{return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.c;}
   ENDHLSL
  }
 }
}

Shader "Deepwyn/Cloth" {
 Properties { [PerRendererData] _MainTex("Fabric",2D)="white"{} }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "CanUseSpriteAtlas"="False"}
  Pass {
   Tags {"LightMode"="Universal2D"}
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex VS
   #pragma fragment PS
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   float4 _MainTex_TexelSize;
   float _Breeze;
   struct A {float3 p:POSITION; float4 c:COLOR; float2 uv:TEXCOORD0;};
   struct V {float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float phase:TEXCOORD1;};
   V VS(A a){
       V o; a.p=UnityFlipSprite(a.p,unity_SpriteProps.xy);
       o.p=TransformObjectToHClip(a.p);o.c=a.c*unity_SpriteColor;
       o.uv=a.uv;o.phase=TransformObjectToWorld(a.p).x*.6;
       return o;
   }
   half4 PS(V i):SV_Target {
       float t=_Time.y*3.2+i.phase;
       float flag=step(_MainTex_TexelSize.z,50.);
       float cloth=lerp(smoothstep(.06,.2,i.uv.x)*(1.-smoothstep(.77,.95,i.uv.x))*(1.-i.uv.y),smoothstep(.13,.94,i.uv.x),flag);
       float2 wave=float2(sin(t+i.uv.y*7.),cos(t-i.uv.x*6.));
       float2 p=i.uv+round(wave*cloth*(.9+_Breeze*1.5))*_MainTex_TexelSize.xy;
       return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,p)*i.c;
   }
   ENDHLSL
  }
 }
}

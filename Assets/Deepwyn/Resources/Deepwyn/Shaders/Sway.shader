Shader "Deepwyn/Sway" {
 Properties { [PerRendererData] _MainTex("Leaf",2D)="white"{} }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "CanUseSpriteAtlas"="False" }
  Pass {
   Tags { "LightMode"="Universal2D" }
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
   struct V {float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; float2 world:TEXCOORD1;};
   V VS(A a) {
       V o;
       a.p=UnityFlipSprite(a.p,unity_SpriteProps.xy);
       o.p=TransformObjectToHClip(a.p);
       o.c=a.c*unity_SpriteColor;
       o.uv=a.uv;o.world=TransformObjectToWorld(a.p).xy;
       return o;
   }
   half4 PS(V i):SV_Target {
       half4 leaf=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
       float mask=smoothstep(.22,.78,i.uv.y)*smoothstep(-.08,.015,leaf.g-leaf.r+.025);
       float gust=sin(i.world.y*1.65+_Time.y*1.54+i.world.x*.53)+.53*sin(_Time.y*2.33+i.world.x);
       float2 uv=i.uv+float2(round(gust*_Breeze*mask)*_MainTex_TexelSize.x,0);
       return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*i.c;
   }
   ENDHLSL
  }
 }
}

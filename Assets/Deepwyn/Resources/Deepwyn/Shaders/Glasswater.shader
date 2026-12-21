Shader "Deepwyn/Glasswater" {
 Properties { _MainTex ("World",2D)="black"{} }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
  Pass {
   Tags { "LightMode"="Universal2D" }
   ZTest Always ZWrite Off Cull Off
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex Vert
   #pragma fragment Lake
   #include "Plane.hlsl"
   TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   float4 _View; // centre and size in grid pixels
   float4 _Waves; // amplitude, frequency, horizontal drift, highlights
   float4 _Surface; // opacity, attenuation, reflection grid, rain
   float4 _Tint;
   float _Bloom;
   float _Shore;
   CBUFFER_END
   half3 readAt(float2 px) {
       return SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,(floor(px)+.5)/_View.zw,0).rgb;
   }
   float hash(float2 q){float3 p=frac(q.xyx*float3(.1031,.1030,.0973)); p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
   half4 Lake(Pixel i):SV_Target {
       float2 px=floor(i.uv*_View.zw);
       float2 world=px+_View.xy-.5*_View.zw;
       half3 dry=readAt(px);
       // One uninterrupted surface. Retire the shoreline under the cave lip.
       if(_Shore<=0.||world.x>=1508.)return half4(dry,1);
       float lineY=-12.;
       float depth=lineY-world.y;
       if(depth<0.)return half4(dry,1);
       float mask=_Shore*(1.-smoothstep(1438.,1508.,world.x));
       float t=_Time.y;
       float stripe=depth*_Waves.y;
       float crest=sin(stripe+t*1.25+world.x*.023)+.51*sin(stripe*2.36-t*1.84-world.x*.014);
       float spread=saturate(depth/49.);
       float2 uv=px+float2(0,2*depth);
       uv+=round(float2(_Waves.z*crest,_Waves.x*sin(stripe*1.18+t+crest))*spread);
       uv=floor(uv/_Surface.z)*_Surface.z;
       half3 c=readAt(uv);
       half3 light=0;
       if(_Bloom>.001) {
           half3 sides=readAt(uv+float2(2,0))+readAt(uv-float2(2,0));
           light=saturate(sides-1.28)*_Bloom;
       }
       half3 tint=_Tint.rgb;
       c=lerp(c+light,tint,saturate(_Surface.x+_Surface.y*depth/90.));
       float glint=step(1.41,crest)*step(.63,hash(float2(floor((world.x+3*t)/9.),world.y)));
       if(_Surface.w>.01) {
           float2 id=floor(world/float2(17,6));
           float f=hash(id);
           float age=frac(t*1.75+f*17.);
           float2 ring=(frac(world/float2(17,6))-.5)*float2(17,16);
           glint+=step(f,_Surface.w*.65)*(1.-age)*step(abs(length(ring)-age*6.),1.1);
       }
       c+=_Waves.w*(glint+step(depth,.1)*.29)*(.13+c);

       return half4(lerp(dry,c,mask),1);
   }
   ENDHLSL
  }
 }
}

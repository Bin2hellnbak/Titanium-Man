Shader "Iron Legacy/Arc discharge" {
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+12" "RenderType"="Transparent"}
 Pass {
  Blend One One
  Cull Off ZWrite Off ColorMask RGB
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct V {float4 p:SV_POSITION; float3 uv:TEXCOORD0; half4 c:COLOR;};
  V vert(float3 p:POSITION,float3 uv:TEXCOORD0,half4 c:COLOR) {
    V o;
    o.p=TransformWorldToHClip(p);
    o.uv=uv;
    o.c=c;
    return o;
  }
  half4 frag(V i):SV_Target {
    float radius=dot(i.uv.xy,i.uv.xy);
    float filament=exp2(-radius*158.);
    float halo=exp2(-radius*7.2);
    float pulse=.91+.09*cos(i.uv.z*2.4-_Time.y*39.);
    float edge=pow(saturate(1.-radius),2.);
    float3 light=i.c.rgb*(halo*.67+edge*.065+exp2(-radius*38.)*1.45);
    light+=filament*(i.c.rgb*2.35+float3(1.8,1.8,1.8));
    return half4(light*i.c.a*pulse,0);
  }
  ENDHLSL
 }
}
}

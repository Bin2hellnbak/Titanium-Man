Shader "Iron Legacy/Marine Air" {
Properties { _CloudField ("Cloud field", 2D)="gray"{} }
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" }
 ZWrite Off ZTest Always Cull Off
 HLSLINCLUDE
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 ENDHLSL
 Pass {
  HLSLPROGRAM
  #pragma target 3.5
  #pragma vertex Vert
  #pragma fragment March
  #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
  TEXTURE2D(_CloudField); SAMPLER(sampler_CloudField);
  float4 _QuaySun, _QuayCycle, _StormLight, _CloudDrift;

  half4 March(Varyings v):SV_Target {
    float2 uv=v.texcoord;
    float depth=SampleSceneDepth(uv);
    float3 path=ComputeWorldSpacePosition(uv,depth,UNITY_MATRIX_I_VP)-_WorldSpaceCameraPos;
    float dist=max(.001,length(path));
    float3 ray=path/dist;
    float len=min(dist,375.);
    float sun=saturate(dot(ray,_QuaySun.xyz));
    float rain=_QuayCycle.w, dusk=_QuayCycle.y, night=_QuayCycle.z;
    float density=(.00103+.0022*rain+.00051*dusk)*smoothstep(-2.07,-1.46,_WorldSpaceCameraPos.y);
    float3 scatter=unity_FogColor.rgb*(.70+.14*rain);
    float3 beam=lerp(float3(1,.91,.74),float3(1,.44,.16),dusk);
    beam*=(.12+pow(sun,9)*.86+pow(sun,64)*1.15)*(1-night)*(1-.84*rain);
    float jitter=frac(52.982*frac(dot(floor(v.positionCS.xy),float2(.06711056,.00583715))));
    float optical=0,lit=0;
    // Quadratic intervals concentrate density and shadow samples close to the eye.
    [unroll] for(int i=0;i<10;i++) {
        float ds=(2*i+1)*len*.01;
        float t=i*i*len*.01+ds*lerp(.19,.81,jitter);
        float3 p=_WorldSpaceCameraPos+ray*t;
        float layer=exp2(-max(p.y,0.)*.027);
        float2 q=(p.xz+p.y*float2(.48,-.32))*.0027+_CloudDrift.xy;
        float mist=SAMPLE_TEXTURE2D_LOD(_CloudField,sampler_CloudField,q,1).r;
        float mass=(.095+layer*(.25+1.55*smoothstep(.29,.78,mist)))*ds;
        float light=1.;
        #if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
        if(t<110.) {
            float4 shadow=TransformWorldToShadowCoord(p);
            light=lerp(SampleMainLightRealtimeShadow(shadow,true),1.,smoothstep(83.,110.,t));
        }
        #endif
        optical+=mass;
        lit+=light*mass;
    }
    float fraction=lit/max(.01,optical);
    float3 colour=scatter*(.61+.39*fraction)+beam*fraction+_StormLight.y*float3(.18,.24,.32);
    float opacity=1.-exp(-density*optical);
    return half4(colour*opacity,opacity);
  }
  ENDHLSL
 }
 Pass {
  Blend One OneMinusSrcAlpha
  ColorMask RGB
  HLSLPROGRAM
  #pragma target 3.5
  #pragma vertex Vert
  #pragma fragment ResolveMist
  half4 ResolveMist(Varyings v):SV_Target {
    // Reject background haze across foreground silhouettes and near optics.
    float eye=LinearEyeDepth(SampleSceneDepth(v.texcoord),_ZBufferParams);
    half4 fog=SAMPLE_TEXTURE2D_X(_BlitTexture,sampler_LinearClamp,v.texcoord);
    return fog*min(1.,max(eye-1.,0.)*.009/max(.0001,fog.a));
  }
  ENDHLSL
 }
}
}

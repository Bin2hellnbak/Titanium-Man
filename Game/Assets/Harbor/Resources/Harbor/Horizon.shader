Shader "Iron Legacy/Horizon" {
Properties { _MainTex ("Panorama",2D) = "white" {}
 _CloudField ("Cloud field",2D) = "gray" {} }
SubShader {
Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
Cull Off ZWrite Off
Pass {
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
TEXTURE2D(_CloudField); SAMPLER(sampler_CloudField);
float4 _CloudDrift;
float4 _QuayCycle, _QuaySun, _StormLight, _StormCloud, _MoonPhase;
struct V {float4 pos:SV_POSITION; float3 dir:TEXCOORD0;};
V vert(float4 p:POSITION) {V o; o.pos=TransformObjectToHClip(p.xyz); o.dir=p.xyz; return o;}
half4 frag(V i):SV_Target {
 float3 d=normalize(i.dir);
 float2 uv=float2(.5-atan2(d.z,d.x)*.159154943,.5+asin(clamp(d.y,-1.,1.))*.318309886);
 // Wrap longitude derivatives across the seam to avoid a bright mip stripe.
 float2 dx=ddx(uv),dy=ddy(uv);
 dx.x-=round(dx.x);
 dy.x-=round(dy.x);
 float3 sky=SAMPLE_TEXTURE2D_GRAD(_MainTex,sampler_MainTex,uv,dx,dy).rgb;
 float3 day=lerp(float3(.61,.735,.78),min(sky*1.1,5.),smoothstep(-.04,.24,d.y));
 float h=saturate(d.y);
 float3 blue=lerp(float3(.70,.88,1.13),float3(.035,.19,.51),1-exp(-4.4*h));
 day=lerp(day,blue,.44)+float3(.038,.074,.127)*smoothstep(.08,.63,h);
 float3 toward=normalize(_QuaySun.xyz);
 float alignment=dot(d,toward);
 float3 twilight=lerp(float3(1,.20,.052),float3(.098,.081,.24),smoothstep(0,.46,h));
 twilight *= (.52+.93*saturate(alignment))*(.57+.75*sqrt(saturate(sky.b)));
 float3 midnight=lerp(float3(.012,.033,.084),float3(.001,.003,.012),smoothstep(-.06,.78,h));
 midnight += min(.65,sky.b)*float3(.008,.012,.029);
 // Pin stars to the celestial sphere, including across the panorama seam.
 float3 cell=d*152;
 float3 index=floor(cell);
 float3 random=frac(index*float3(.11369,.13787,.09987));
 random+=dot(random,random.yzx+19.19);
 random=frac((random.xxy+random.yzz)*random.zyx);
 float dist=length(frac(cell)-(.16+.68*random));
 float star=(1-smoothstep(.012,.155,dist))*smoothstep(.944,1,random.y);
 midnight+=star*float3(.8,1,1.4)*smoothstep(.04,.42,h)*saturate(1.27-sky.b);

 float3 colour=lerp(day,midnight,_QuayCycle.x);
 colour=lerp(colour,twilight,_QuayCycle.y*.88);
 float separation=length(d-toward);
 colour+=float3(1,.52,.21)*(.68*exp(-6*separation)+4*(1-smoothstep(.022,.026,separation)))*smoothstep(-.06,.04,toward.y);
 float arc=length(d+toward);
 float fleck=.82+.12*sin(d.y*280+sin(d.x*370))*sin(d.z*196);
 float3 east=normalize(float3(toward.z,0,-toward.x)+float3(.0001,0,0));
 float3 north=cross(east,toward);
 float2 face=float2(dot(d,east),dot(d,north))/.031;
 float z=sqrt(saturate(1-dot(face,face)));
 float light=dot(float2(face.x,z),_MoonPhase.xy);
 float phase=.5+.5*_MoonPhase.y;
 float lit=smoothstep(-.042,.035,light);
 float disc=1.-smoothstep(.0295,.032,arc);
 float rock=fleck*(.9+.10*sin(face.y*22+sin(face.x*19))*sin(face.x*12+face.y*7));
 float3 moon=float3(.64,.78,1.)*rock*(.038+lit*(1.22+1.6*saturate(light)));
 colour=lerp(colour,moon,disc*_QuayCycle.z);
 colour+=float3(.46,.72,1.2)*(.22*exp(-14*arc)+.084*exp(-4*arc))*phase*_QuayCycle.z;
 // A drifting bank below the high panorama. Use a second projection for
 // torn edges, and sample towards the light for a silver lining.
 float2 uvCloud=d.xz*.19/(h+.11)+_WorldSpaceCameraPos.xz*.00034+_CloudDrift.xy;
 float2 detailUV=float2(uvCloud.y,-uvCloud.x)*4.+_CloudDrift.xy;
 float detail=SAMPLE_TEXTURE2D(_CloudField,sampler_CloudField,detailUV).r;
 float bank=SAMPLE_TEXTURE2D(_CloudField,sampler_CloudField,uvCloud).r+.32*(detail-.5);
 float wall=SAMPLE_TEXTURE2D(_CloudField,sampler_CloudField,uvCloud+toward.xz*.026).r;
 float cap=saturate(.49+(bank-wall)*3.5+.45*(detail-.5));
 float edge=1.-smoothstep(.52,.69,bank);
 float amount=smoothstep(.508,.66,bank)*smoothstep(.015,.22,h);
 float3 cumulus=lerp(float3(.31,.43,.61),float3(1.38,1.49,1.64),cap);
 float3 gold=lerp(float3(.154,.081,.133),float3(1.63,.49,.17),cap*cap);
 float3 clouds=lerp(cumulus,float3(.016,.033,.066)*(.46+cap)*(.65+phase),_QuayCycle.x);
 clouds=lerp(clouds,gold*(.45+.74*saturate(alignment)),_QuayCycle.y);
 clouds+=edge*float3(1,.71,.39)*exp(-4.*separation)*2.25*(1.-_QuayCycle.z);
 clouds+=edge*float3(.18,.26,.55)*exp(-5.*arc)*phase*_QuayCycle.z;
 colour=lerp(colour,clouds,amount*.84);
 float cloud=saturate(.16+sqrt(saturate(sky.r))*.65+.19*sky.b);
 float3 cover=lerp(float3(.43,.51,.58),float3(.095,.126,.16)+.23*cloud,smoothstep(0,.46,h));
 cover*=.59+.67*bank+.28*cap;
 // Let the last low light catch the underside of the rain deck.
 cover+=float3(.92,.262,.048)*exp(-3.1*separation)*_QuayCycle.y*(1.35-bank);
 cover*=1-.8*_QuayCycle.z;
 if(_StormLight.y>0.) {
   float3 source=_StormCloud.xyz-_WorldSpaceCameraPos;
   float dist=max(1.,length(source));
   float angle=max(0.,1.-dot(source/dist,d));
   float local=exp2(-angle*12.)+.63*exp2(-angle*72.);
   float backlight=.13+local*1.55;
   cover+=_StormLight.y*backlight*float3(.68,.8,1.)*(.45+cloud)*exp2(-dist*.001);
 }
 colour=lerp(colour,cover,saturate(_QuayCycle.w*1.24));
 return half4(colour,1);
}
ENDHLSL
}
}
}

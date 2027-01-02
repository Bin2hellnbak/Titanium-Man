Shader "Iron Legacy/City glazing" {
Properties {
    _MainTex ("Quay sky", 2D) = "white" {}
    _Tint ("Glass", Color) = (.44,.6,.68,1)
}
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 #include "SurfaceLight.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 CBUFFER_START(UnityPerMaterial)
 float4 _Tint;
 CBUFFER_END
 float4 _QuayCycle, _QuaySun;
 struct V {float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float2 uv:TEXCOORD2; half fog:TEXCOORD3;};
 V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0) {
    V o; o.p=TransformObjectToWorld(p); o.pos=TransformWorldToHClip(o.p);
    o.n=TransformObjectToWorldNormal(n);o.uv=uv;
    o.fog=ComputeFogFactor(o.pos.z);return o;
 }
 float hash(float2 p) {
    float3 a=frac(p.xyx*float3(.1031,.1030,.0973));
    a+=dot(a,a.yzx+33.33);
    return frac((a.x+a.y)*a.z);
 }
 // The walkable floor and its roof stay opaque. Project eight window
 // bays on each vertical face so mullions follow the physical columns.
 half4 frag(V i):SV_Target {
    float night=_QuayCycle.z;
    float3 v=GetWorldSpaceNormalizeViewDir(i.p);
    float3 n=normalize(i.n);
    float3 along=cross(float3(0,1,0),n);
    float facing=max(.025,dot(n,v));
    float bay=i.uv.x*8;
    float2 grid=float2(bay,i.p.y*.25);
    float2 cell=floor(grid)+float2(1,13)*floor(dot(i.p,n)*2+.01);
    float key=hash(cell), blind=hash(cell+19), light=hash(cell+7);
    float2 uv=frac(grid);
    // Correct for the cube's reversed UVs when the player moves sideways.
    float2 ds=float2(ddx(bay),ddy(bay));
    float signU=dot(ds,float2(dot(ddx(i.p),along),dot(ddy(i.p),along)))<0?-1:1;
    float2 ray=-float2(signU*dot(along,v),v.y*.73)/facing;
    float2 walls=(step(0,ray)-uv)/(ray+float2(.00001,.00001));
    float t=max(0,min(.94,min(walls.x,walls.y)));
    float2 room=uv+ray*t;
    float footprint=max(fwidth(bay),fwidth(grid.y));
    float detail=1-smoothstep(.035,.26,footprint);
    float2 edge=min(uv,1-uv);
    float frame=smoothstep(.017,.017+max(.006,footprint),edge.x);
    float sill=smoothstep(.10,.15,uv.y)*(1-smoothstep(.773,.79,uv.y));
    float mullion=1-smoothstep(.008,.012+footprint,abs(uv.x-.5));
    // Individual ceiling strips, privacy shades, a lower desk and back wall.
    float ceiling=step(.998,room.y);
    float strip=ceiling*step(abs(room.x-.5),.31)*step(abs(t-.45),.065);
    float desk=(1-step(.21+.09*blind,room.y))*step(.17,t);
    float shades=step(.81-.43*pow(blind,4),uv.y);
    float slats=.84+.16*cos(uv.y*181)*detail;
    float depth=(.23+.40*room.y+.15*step(.93,t))*(1-.75*desk);
    float3 warm=lerp(float3(1,.57,.26),float3(1,.83,.58),key);
    float3 lamps=lerp(warm,float3(.53,.76,1),smoothstep(.64,.77,key));
    float occupied=step(.55,light)+.09*step(light,.18);
    float3 roomLight=lamps*(.12+.77*hash(cell+4))*occupied;
    float3 interior=float3(.016,.022,.026)*(.46+depth)+roomLight*(.075+night*1.42)*(depth+strip*1.8);
    interior=lerp(interior,slats*(interior*.57+float3(.06,.067,.073)*(1-night)),shades*.84);
    // Reflect the same cloud panorama as the harbour. Adjacent panes have
    // slightly different normals. Fade tiny separators at flight distances.
    float3 r=reflect(-v,n);
    r.y=clamp(r.y+(key-.5)*.021,-.999,.999);
    float2 skyUV=float2(.5-atan2(r.z,r.x)*.159155,.5+asin(r.y)*.31831);
    float3 sky=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,skyUV,1.5).rgb;
    float skyline=(.05+.24*hash(floor(float2(dot(r,along)/facing*5, floor(dot(i.p,n)*.5)))));
    float horizon=smoothstep(-.06,.1,r.y-skyline*exp(-.028*i.p.y));
    float3 reflection=lerp(float3(.076,.106,.135),min(sky+.18,2.),horizon)*_Tint.rgb;
    reflection*=lerp(float3(1,1,1),float3(.042,.068,.148),_QuayCycle.x);
    reflection+=float3(.21,.078,.034)*_QuayCycle.y*horizon;
    Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
    float wet=_QuayCycle.w;
    float rough=lerp(.25+.16*key,.19,wet);
    float3 glint=QuayDirect(n,v,sun.direction,float3(0,0,0),0.,rough);
    float fresnel=lerp(.36+.09*key+.06*wet,.97,pow(1.-saturate(facing),5.));
    float3 colour=lerp(interior*1.29,reflection,fresnel)+glint*sun.color*sun.shadowAttenuation;
    float glass=lerp(.86,frame*(1-mullion*.89),detail)*lerp(.82,sill,.55+.45*detail);
    colour=lerp(float3(.024,.035,.047)*(1-.84*night),colour,glass);
    return half4(MixFog(colour,i.fog),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
}
}

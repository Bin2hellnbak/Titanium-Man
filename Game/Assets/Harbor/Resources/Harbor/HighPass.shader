Shader "Iron Legacy/High Pass" {
 Properties {
    _MainTex ("Stone",2D)="white" {}
    _Sand ("Dust",2D)="white" {}
 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
    HLSLPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
    #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
    #pragma multi_compile_fog
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
    #include "SurfaceLight.hlsl"
    TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
    TEXTURE2D(_Sand); SAMPLER(sampler_Sand);
    float4 _Wicks[25], _QuayCycle;
    float3 surfaceNormal(float3 n) { return n*rsqrt(max(dot(n,n),1.e-16)); }
    struct V {float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float2 track:TEXCOORD2; float fog:TEXCOORD3;};
    V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0) {
        V o;
        o.pos=TransformObjectToHClip(p);
        o.p=p; o.n=n; o.track=uv;
        o.fog=ComputeFogFactor(o.pos.z);
        return o;
    }
    // Each triangular cell blends the same three lattice anchors as its
    // neighbours. Rotate and offset at the anchor, keeping mip gradients
    // continuous across the cell boundary.
    float2 rotateUV(float2 v,float2 cs) {
        return float2(dot(v,cs),dot(v,float2(-cs.y,cs.x)));
    }
    float sampleStone(float2 uv,float2 anchor,float2 dx,float2 dy) {
        float3 seed=frac(anchor.xyx*float3(.1031,.1030,.0973));
        seed+=dot(seed,seed.yzx+33.33);
        float2 jitter=frac((seed.xx+seed.yz)*seed.zy);
        float2 cs=normalize(jitter-.5+float2(.0013,.0007));
        return SAMPLE_TEXTURE2D_GRAD(_MainTex,sampler_MainTex,rotateUV(uv,cs)+jitter,
            rotateUV(dx,cs),rotateUV(dy,cs)).r;
    }
    float stoneField(float2 uv) {
        float2 lattice=float2(uv.x-.57735*uv.y,1.1547*uv.y)*.81;
        float2 cell=floor(lattice), t=frac(lattice);
        float side=step(1.,t.x+t.y);
        float3 w=float3(abs(1.-t.x-t.y),abs(t-side));
        w*=w;
        w/=w.x+w.y+w.z;
        float2 dx=ddx(uv),dy=ddy(uv);
        return w.x*sampleStone(uv,cell+side,dx,dy)
             + w.y*sampleStone(uv,cell+float2(1,0),dx,dy)
             + w.z*sampleStone(uv,cell+float2(0,1),dx,dy);
    }
    half4 frag(V i):SV_Target {
        float3 p=i.p;
        float3 world=TransformObjectToWorld(p);
        float3 n=surfaceNormal(i.n);
        Light key=GetMainLight(TransformWorldToShadowCoord(world));
        if(i.track.y>2.) {
            float3 stem=i.track.y>3.5?float3(.122,.129,.048):float3(.32,.212,.084);
            float3 glow=SampleSH(n)+key.color*key.shadowAttenuation*.53;
            return half4(MixFog(glow*stem*i.track.x,i.fog),1);
        }
        float2 plane=p.xz+p.y*float2(.53,.84);
        float macro=SAMPLE_TEXTURE2D(_Sand,sampler_Sand,plane*.0163).r;
        float gravel=stoneField(plane*.54);
        float rock=stoneField((p.xz+float2(-.68,1.1)*p.y)*.124);
        // Project by slope so steep walls retain the ground texel density.
        float3 weights=n*n; weights*=weights;
        weights/=max(.001,weights.x+weights.y+weights.z);
        float wallX=stoneField(p.zy*.295);
        float wallZ=stoneField(p.xy*.295);
        rock=dot(weights,float3(wallX,rock,wallZ));
        gravel=dot(weights,float3(wallX,gravel,wallZ));
        float dust=lerp(macro,SAMPLE_TEXTURE2D(_Sand,sampler_Sand,
            rotateUV(plane,float2(.8,.6))*.231+macro*.12).r,.57);
        float grit=clamp(gravel*3.6,.26,1.9);
        float fold=clamp(rock*3.8,.22,2);
        float band=sin(p.y*2.3+p.z*.42+p.x*.57+rock*3+gravel*1.4);
        float r=abs(i.track.x+.14*(grit-1));
        float2 q=abs(p.xz-float2(28.,324.)+float2(10.,8.)*sin(p.zx*float2(.036,.032)))-float2(355.,111.);
        float loop=abs(length(max(q,0.))+min(max(q.x,q.y),0.)-42.);
        r=min(r,loop+.09*(grit-1));
        float trail=1-smoothstep(1.7,3.4,r+rock*.42);
        float rut=1-smoothstep(.10,.32,abs(r-.91));
        float raw=lerp(.48+.52*grit,.61+.39*fold,trail);
        float3 soil=float3(.46,.303,.165)*raw*(.72+.75*dust)*(.85+.26*trail-.22*rut);
        float3 rockTint=lerp(float3(.39,.24,.16),float3(.57,.37,.218),saturate(rock*1.6+.13*band));
        float3 cliff=rockTint*(.52+.48*fold)*(.70+.30*grit);
        float3 c=lerp(soil,cliff,smoothstep(.016,.23,1-n.y+.045*rock));
        if(i.track.y>0) {
            n=normalize(lerp(n,surfaceNormal(cross(ddy(world),ddx(world))),.27));
            c=cliff*i.track.y;
        }
        if(i.track.y<0) {
            float3 facet=surfaceNormal(cross(ddy(world),ddx(world)));
            n=normalize(lerp(n,facet,.41));
            c=cliff*saturate(1.45+i.track.y*.51)*(.85+.21*band);
        }
        // Recover fine relief in screen space from the same non-repeating field.
        float relief=(gravel*.002+rock*.009)*(1-smoothstep(4.,28.,distance(world,_WorldSpaceCameraPos)));
        float3 dx=ddx(world), dy=ddy(world);
        float3 u=cross(dy,n),v=cross(n,dx);
        float det=dot(dx,u);
        n=normalize(n-sign(det)*(ddx(relief)*u+ddy(relief)*v)/max(.00014,abs(det)));
        // Snow collects above the east saddle on ledges and gentle grades.
        float winter=smoothstep(154.,305.,p.x)*smoothstep(52.,105.,p.y+rock*13.);
        float snow=winter*smoothstep(.38,.78,n.y+.25*gravel);
        c=lerp(c,float3(.58,.70,.84)*(.85+.16*dust+.085*grit-.12*rut),snow);
        // Rain collects in grit and tracks. Snow stays rough on sheltered ledges.
        float3 ambient=SampleSH(n);
        float d=distance(world,_WorldSpaceCameraPos);
        float soak=_QuayCycle.w*saturate(.35+.65*n.y)*(1-snow);
        c*=1.-soak*.32;
        float3 view=GetWorldSpaceNormalizeViewDir(world);
        float wet=soak*saturate(.55+gravel+.3*rut);
        float rough=lerp(.67+.26*saturate(grit+snow),.24,wet);
        float3 direct=QuayDirect(n,view,key.direction,c,0.,rough);
        float edge=pow(1.-saturate(dot(n,view)),5.);
        float3 bounceSky=SampleSH(reflect(-view,n))*(.04+.54*edge)*wet;
        float3 surface=c*ambient+bounceSky+direct*key.color*key.shadowAttenuation;
        float3 outdoor=MixFog(lerp(surface,unity_FogColor.rgb,.24*smoothstep(65.,325.,d)),i.fog);
        if(p.z<1. && p.z>-320. && abs(p.x)<58.)
        {
            int index=clamp((int)round((-p.z-8.)/12.),0,24);
            float3 centre=_Wicks[index].xyz;
            float vicinity=(1.-smoothstep(31.,45.,abs(centre.x-p.x)))*(1.-smoothstep(21.,31.,p.y-centre.y));
            float chamber=vicinity*(1-smoothstep(-31.,1.,p.z));
            float heat=0.;
            [unroll] for(int k=-1;k<=1;k++) {
                int j=clamp(index+k,0,24);
                float3 v=_Wicks[j].xyz-p;
                float sq=dot(v,v);
                float lamp=(.21+.79*saturate(dot(n,surfaceNormal(v))))*21./(1.+sq);
                heat+=lamp*(1.-smoothstep(47.,142.,sq));
            }
            float3 bounce=float3(.131,.155,.19)*(.67+.38*n.y);
            float3 stone=c*(bounce+float3(1.,.43,.112)*heat);
            float3 air=lerp(float3(.056,.055,.062),float3(.071,.066,.055),n.y*.5+.5);
            outdoor=lerp(outdoor,lerp(stone,air,1.-exp(-d*.009)),chamber);
        }
        return half4(clamp(outdoor,0.,2.2),1);
    }
    ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}

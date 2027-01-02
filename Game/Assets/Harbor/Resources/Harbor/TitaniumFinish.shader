Shader "Iron Legacy/Armour" {
Properties {
    _Scars ("Wear", 2D) = "black" {}
    _Plate ("Panel mask", 2D) = "white" {}
    _Relief ("Tangent normal", 2D) = "bump" {}
    _Alloy ("Occlusion, roughness, metal", 2D) = "white" {}
    _Sky ("Quay panorama", 2D) = "white" {}
    _Quay ("Quay reflections", Cube) = "" {}
    _Reflections ("Local probe ready", Float) = 0
    _Portrait ("Title lighting", Float) = 0
    _Shell ("Shell", Color) = (1,1,1,1)
    _Trim ("Trim", Color) = (.6,.6,.6,1)
}
SubShader {
    Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
    Pass {
        Tags { "LightMode"="UniversalForwardOnly" }
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
        #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
    #include "SurfaceLight.hlsl"
        TEXTURE2D(_Scars); SAMPLER(sampler_Scars);
        TEXTURE2D(_Plate); SAMPLER(sampler_Plate);
        TEXTURE2D(_Relief); SAMPLER(sampler_Relief);
        TEXTURE2D(_Alloy); SAMPLER(sampler_Alloy);
        TEXTURE2D(_Sky); SAMPLER(sampler_Sky);
        TEXTURECUBE(_Quay); SAMPLER(sampler_Quay);
        CBUFFER_START(UnityPerMaterial)
            half _Reflections, _Portrait, _JetPower;
            float4 _JetLights[4];
            float4 _Soil;
            half4 _Shell, _Trim;
            float4 _EyeView, _Optics;
        CBUFFER_END

        float4 _QuayCycle;

        struct Varyings {
            float4 position : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 world : TEXCOORD1;
            half3 normal : TEXCOORD2;
            half3 tangent : TEXCOORD3;
            half3 bitangent : TEXCOORD4;
            float4 rest : TEXCOORD5;
        };

        Varyings vert(float3 p:POSITION, float3 n:NORMAL, float4 t:TANGENT, float2 uv:TEXCOORD0, float4 rest:TEXCOORD1) {
            Varyings o;
            VertexNormalInputs frame = GetVertexNormalInputs(n,t);
            o.normal = frame.normalWS;
            o.tangent = frame.tangentWS;
            o.bitangent = frame.bitangentWS;
            o.world = TransformObjectToWorld(p);
            o.position = TransformWorldToHClip(o.world);
            o.uv = uv;
            o.rest = rest;
            if (_EyeView.w>.5) {
                // The camera pass reuses submesh zero. Cull everything except
                // joint 21's inward faces and keep millimetre geometry in front
                // of the near plane without scaling the faceplate.
                if(rest.w<.5) o.position=float4(0,0,0,0);
                else {
                    #if UNITY_REVERSED_Z
                        o.position.z=.999*o.position.w;
                    #else
                        o.position.z=lerp(UNITY_NEAR_CLIP_VALUE,1.,.001)*o.position.w;
                    #endif
                }
            }
            return o;
        }

        half3 environment(float3 d, float roughness) {
            float2 uv = float2(.5-atan2(d.z,d.x)*.159155, .5+asin(clamp(d.y,-1.,1.))*.31831);
            half3 sky = SAMPLE_TEXTURE2D_LOD(_Sky,sampler_Sky,uv,roughness*6.).rgb;
            half3 ground = lerp(half3(.19,.18,.17),half3(.044,.059,.071),smoothstep(-.85,-.09,d.y));
            half3 horizon=lerp(ground,min(sky*1.24,3.),smoothstep(-.065,.065,d.y));
            if (_Reflections < .5) return horizon;
            half3 docks=SAMPLE_TEXTURECUBE_LOD(_Quay,sampler_Quay,d,roughness*5.).rgb;
            return lerp(horizon,min(docks*1.6,4.),.84);
        }

        #include "SuitLining.hlsl"

        // Back of the knee, inside of the elbow, wrist sockets and under the
        // shoulder caps. Leave the painted outward-facing plates uninterrupted.
        half jointInset(float3 mm) {
            float x = abs(mm.x);
            float elbow = max(abs(mm.y-1221)-18, max(208-x, max(x-319, -mm.z-37)));
            float knee = max(abs(mm.y-524)-36, max(mm.z+45, abs(x-145)-60));
            float wrist = max(abs(mm.y-925-.25*(mm.z-46))-8, abs(x-313)-71);
            float shoulder = max(abs(mm.y-1418)-33, max(abs(x-196)-25, abs(mm.z+35)-54));
            float neck = max(abs(mm.y-1581-.13*x)-7, max(x-60, 18-mm.z));
            return 1 - smoothstep(-1,1,min(neck,min(min(elbow,knee),min(wrist,shoulder))));
        }

        // Engraved edges use a shadow and a fine polished shoulder. Work in
        // bind-space millimetres so close inspection is independent of atlas size.
        half3 groove(half3 paint, float d, float width, float pixel, half3 sky) {
            half core = lineMask(d, width, pixel);
            half lip = lineMask(d-width-.55,.42,pixel);
            return paint*(1-.83*core) + lip*(sky*.19+.055);
        }

        half3 socket(half3 paint, float2 p, float radius, float pixel, half3 sky) {
            float r = length(p);
            float a = atan2(p.y,p.x);
            float turn = frac(a*.95493+.5)-.5;
            float2 offset = float2(r-radius,turn*radius*1.0472);
            float fastener = length(offset);
            half rim = lineMask(fastener-1.95,.55,pixel);
            half hole = lineMask(fastener,1.5,pixel);
            return paint*(1-.91*hole)+rim*(.12+.28*sky);
        }

        half3 machined(float3 p, half3 colour, half3 sky, float pixel, bool mask, bool fixedCap) {
            float x = abs(p.x-2.7);
            half night = _QuayCycle.z * (1-_Portrait);
            if (mask) {
                // The inset light and its alloy bezel share one mirrored contour.
                float y;
                float opening = lensEdge(p,y);
                half glass = 1-smoothstep(-pixel,pixel,opening);
                half3 lens = lerp(half3(.22,.91,1.58),half3(.85,1.9,2.5),saturate(.9-y*.16));
                colour = groove(colour,opening-1.65,1.55,pixel,sky);
                lens += half3(3.8,22,39)*night;
                colour = lerp(colour,lens,glass);
                colour += half3(.014,.45,1.04)*night*exp2(-.115*abs(opening))
                    * (1-smoothstep(16,37,abs(opening)));
                float cheek = x-(44+.42*(p.y-1660));
                float fade = smoothstep(1652,1660,p.y)*(1-smoothstep(1715,1724,p.y));
                colour = lerp(colour,groove(colour,cheek,.74,pixel,sky),fade);
            }
            if (x>80 && p.z < 0 && p.y>1680 && p.y<1795) {
                float2 hub = p.yz-float2(1737,-47);
                float r = length(hub);
                colour = groove(colour,r-40,1.1,pixel,sky);
                colour = groove(colour,r-30,.95,pixel,sky);
                colour = groove(colour,r-25,.43,pixel,sky);
                colour = socket(colour,hub,35,pixel,sky);
            }
            if (fixedCap && p.y<1660 && p.z>85) {
                float seam = p.y - 1647.3 + 5*smoothstep(32,45,x);
                colour = groove(colour,seam,.95,pixel,sky);
            }
            if (p.z>94 && p.y>1340 && p.y<1520 && x<85) {
                float2 hub = p.xy-float2(3,1438);
                float r = length(hub);
                float notch = abs(r-48)-5;
                half3 bezel = half3(.045,.06,.078) + .09*sky;
                colour = lerp(colour,bezel,.64*(1-smoothstep(-pixel,pixel,notch)));
                colour = groove(colour,r-54,1.4,pixel,sky);
                colour = socket(colour,hub,48,pixel,sky);
                colour = groove(colour,r-42,1.25,pixel,sky);
                half ribs = lineMask(frac(atan2(hub.y,hub.x)*5.72958)-.5,.13,pixel*.13);
                colour *= 1-.5*ribs*lineMask(r-45,1.9,pixel);
                half3 lens = lerp(half3(.86,1.7,2.44),half3(.34,1.08,1.68),saturate(r/38));
                lens *= 1-.12*lineMask(r-33,.49,pixel);
                lens += half3(2.3,13,25)*night*(1-.32*saturate(r/38));
                colour = lerp(colour,lens,1-smoothstep(38-pixel,38+pixel,r));
                colour += half3(.019,.30,.78)*night*exp2(-.051*abs(r-38))
                    * (1-smoothstep(50,78,r)) * smoothstep(94,104,p.z);
            }
            // Recessed emitters stay on the original skinned surface even when
            // the gloves open and the flight layer rotates the entire limb.
            if (night > 0 && (p.y < 66 || (x > 225 && p.y > 836 && p.y < 962))) {
                float2 palm = float2(abs(p.x)-275,p.z-65);
                float face = dot(palm,float2(.951,.309));
                float2 port = float2(dot(palm,float2(-.309,.951)),p.y-(p.x<0 ? 905 : 891));
                float2 sole = float2(abs(p.x)-188,p.z-12);
                float palmDisc = max(length(port)-21,face-33);
                float bootDisc = max(length(sole)-37,p.y-31);
                float heel = max(length(float2((abs(p.x)-181)*.54,p.y-36))-7,p.z+135);
                float edge = min(palmDisc,min(bootDisc,heel));
                half led = 1-smoothstep(-pixel,pixel,edge);
                colour += night*(half3(23,12,3.6)*led + half3(.97,.22,.012)*exp2(-.14*abs(edge)));
            }
            // A fine brushed finish disappears once the grain is subpixel.
            float grain = sin(4.6*p.y+.75*p.z+.24*x)*sin(.64*x+.35*p.y);
            return colour * (1+.035*grain*(1-smoothstep(.3,.9,pixel)));
        }

        half4 frag(Varyings i) : SV_Target {
            // The three source maps are imported as linear data. Separate painted
            // panels from the inlays before applying colour, leaving the seams dark.
            // Each cut surface has its own UV range so filtered red/gold
            // texels cannot ride across the seam as the mask opens.
            bool mask = i.uv.x > 1.5 && i.uv.x < 3.5;
            bool fixedCap = i.uv.x > 3.5;
            float2 uv = i.uv - float2(fixedCap ? 4 : mask ? 2 : 0, 0);
            half3 panel = SAMPLE_TEXTURE2D(_Plate,sampler_Plate,uv).rgb;
            half3 orm = SAMPLE_TEXTURE2D(_Alloy,sampler_Alloy,uv).rgb;
            half trim = smoothstep(.13,.48,panel.g) * smoothstep(.005,.09,panel.g-panel.b);
            half lightMask = smoothstep(.64,.90,min(panel.r,min(panel.g,panel.b)));
            half detail = saturate(panel.r / lerp(.57,.78,trim));
            if (mask) {
                trim = 1;
                lightMask = 0;
                detail = max(detail,.95);
            }
            float3 mm = 1000 * i.rest.xyz;
            float x = abs(mm.x - 2.7);
            float pixel = max(i.rest.w>.5 ? .06 : .23,.46*length(fwidth(mm)));
            // The original paint wanders to one side under the mouth. Index the
            // stationary chin trim from the same centreline as the mask cut.
            if (fixedCap) {
                float lower = 1628 - 5*smoothstep(22,43,x) + 16*smoothstep(48,66,x);
                float upper = 1648 - 5*smoothstep(32,45,x) - max(0,x-48)*.24;
                float band = min(min(mm.y-lower, upper-mm.y),min(63-x,mm.z-73));
                trim = smoothstep(-pixel,pixel,band);
                if (mm.y < 1652 && mm.z > 60) detail = .96;
            }
            half3 coat = lerp(_Shell.rgb,_Trim.rgb,trim);
            if (mm.y>1650 && mm.z<1 && x>81) detail = max(detail,.90);
            if (mm.z>94 && length(mm.xy-float2(3,1438))<60) lightMask = 0;
            half3 paint = lerp(half3(.013,.018,.023),coat,smoothstep(.13,.96,detail));
            half rough = clamp(orm.g*.57,.115,.55);
            half metal = lerp(.86,.97,orm.b);
            half3 map = SAMPLE_TEXTURE2D(_Relief,sampler_Relief,uv).xyz * 2 - 1;
            half3 n = normalize(i.normal*max(map.z,.25) + (mask || fixedCap ? .28 : .46)*(map.x*i.tangent + map.y*i.bitangent));
            if (i.uv.x < -.5) {
                n = normalize(i.normal);
                rough = .32;
            }
            float3 v = GetWorldSpaceNormalizeViewDir(i.world);
            Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
            half ndl = saturate(dot(n,sun.direction));
            half ndv = saturate(dot(n,v));
            half3 halfDir = SafeNormalize(sun.direction+v);
            // Tinted conductor reflection beneath a narrow, colourless clear coat.
            half ndh = saturate(dot(n,halfDir));
            half a2 = max(.0014,rough*rough*rough*rough);
            half denom = ndh*ndh*(a2-1)+1;
            half lobe = min(12.,a2 / max(.00001,4*PI*denom*denom));
            half3 spec = lerp(half3(.04,.04,.04),paint,metal);
            half edge = Pow4(1-ndv)*(1-ndv);
            half3 fresnel = lerp(spec,half3(.97,.98,1),edge);
            half3 sky = environment(reflect(-v,n),rough);
            half dark = _QuayCycle.x * (1-_Portrait);
            sky *= lerp(half3(1,1,1), half3(.047,.094,.196),dark);
            half3 ambient = paint*(.119+.064*n.y) + sky*(fresnel + .033 + .105*edge);
            half3 direct = sun.color*sun.shadowAttenuation*ndl*
                (paint*(.16+.11*(1-metal)) + (spec+.15)*lobe);
            half3 glow = lightMask*half3(.38,1.36,2.4);
            // Only the two new armhole panels use this tag. Shallow graphite
            // bellows run across each socket in rest space, so they bend with
            // the sleeve without a sliding texture or a bright exposed lining.
            if (i.uv.x < -1.5)
            {
                float z = mm.z + 41.;
                float rib = (mm.y + .0019*z*z) * .125;
                half fade = 1. - smoothstep(.19, .58, fwidth(rib));
                half crown = .5 + .5 * cos(6.283185 * rib);
                half band = lerp(.56, smoothstep(.08,.81,crown), fade);
                half glint = fade * pow(saturate(.5+.5*cos(6.283185*(rib-.17))), 12.);
                half3 rubber = half3(.037,.046,.058) * (.34 + .66*band);
                half3 reflection = sky * (.020 + .035*band + .10*edge);
                half3 rim = (.035*band + .07*glint) * min(lobe,1.5) + .035*glint;
                return half4(rubber*(.33+ndl) + reflection + sun.color*ndl*rim*sun.shadowAttenuation,1);
            }
            if (i.uv.x < -.5)
            {
                float2 panelUV = float2(x-.78*mm.z, mm.y+.26*mm.z);
                half3 mech = lining(panelUV, pixel, sky, ndl);
                half3 rim = half3(.33,.39,.47)*(.27+ndl*.5+sky*.73+lobe*.31);
                rim *= .46+.54*smoothstep(.44,.72,i.uv.y);
                half3 liningColour=i.uv.y > .3 ? rim*.72 : mech*.47;
                if(i.rest.w>.5 && i.uv.y<=.3)
                    liningColour=plateLining(mm,pixel,n,v,sky,ndl);
                if (_EyeView.w>.5) {
                    // Same metal, rim, light and lining as third person. Only the
                    // optical aperture and the clearing front are view-dependent.
                    float y;
                    float edge=lensEdge(mm,y);
                    clip(edge);
                    float t=_EyeView.x;
                    float2 screen=i.position.xy/_EyeView.z-.5*_Optics.zw;
                    float dist=length(float2(abs(screen.x),screen.y)-_Optics.xy);
                    float wave=saturate((t-.114)/.43)*length(_Optics.zw)*.60;
                    float clear=smoothstep(-75,48,wave-dist)*smoothstep(.116,.235,t);
                    float threshold=frac(52.982*frac(dot(floor(i.position.xy),float2(.06711,.00584))));
                    clip(_EyeView.y*(1-clear)-(.001+.998*threshold));
                    liningColour+=half3(.012,.27,.72)*exp(-edge*.39)*smoothstep(.05,.15,t);
                }
                return half4(liningColour,1);
            }
            if (_Portrait < .5) {
                half wet = _QuayCycle.w*saturate(.65+.35*n.y);
                half finish = max(.2,rough*(1.-.32*wet));
                half coatWeight = (.16+.35*wet)*metal;
                half3 alloy = QuayDirect(n,v,sun.direction,paint,metal,finish);
                half3 lacquer = QuayDirect(n,v,sun.direction,float3(0,0,0),0.,.205);
                direct = sun.color*sun.shadowAttenuation*(alloy*(1.-coatWeight*(.04+.96*edge))+coatWeight*lacquer);
                ambient *= lerp(half3(1,1,1), half3(.66,.74,.82),wet);
            }
            half3 colour = (ambient*lerp(1,.44,dark)+direct)*orm.r + glow;
            half inset = jointInset(mm);
            if (inset > 0) {
                float2 jointUV = float2(x+.68*mm.z,mm.y);
                colour = lerp(colour,lining(jointUV,pixel,sky,ndl)*.41,inset);
            }
            if (_Portrait > .5) {
                // Wide softboxes in camera space light the existing material on the title.
                half3 r = mul((half3x3)UNITY_MATRIX_V,reflect(-v,n));
                half3 vn = mul((half3x3)UNITY_MATRIX_V,n);
                half key = pow(saturate(dot(r,normalize(half3(-.72,.67,.34)))),12);
                half bounce = saturate(dot(vn,normalize(half3(-.9,.45,.2))));
                half rim = pow(saturate(1-ndv),2.3);
                half3 studio = half3(.6,.78,1.0)*(key*.64+bounce*.17) +
                    rim*lerp(half3(.28,.65,.95),half3(1.6,.74,.2),saturate(.5+vn.x*2));
                colour = (ambient*.51 + direct*.22 + studio*(.21+.72*paint))*orm.r;
                colour = max(colour-.024,0)*1.1 + 1.7*glow;
            }
            colour = machined(mm,colour,sky,min(pixel,3),mask,fixedCap);
            half4 scratches=SAMPLE_TEXTURE2D(_Scars,sampler_Scars,uv);
            colour=lerp(colour,half3(.36,.224,.12)*(.26+sky*.68),scratches.b*_Soil.x);
            colour=lerp(colour,half3(.094,.053,.028)*(.32+sky*.62),scratches.a*_Soil.y);
            colour=lerp(colour,half3(.017,.025,.033)+sky*.037,scratches.r*.96);
            colour+=scratches.g*(half3(.18,.22,.23)+sky*.42);
            // Hot spill from the moving nozzles on nearby gauntlets and greaves.
            if (_JetPower > 0 && _Portrait < .5 && _EyeView.w < .5) {
                half spill = 0;
                [unroll] for (int j=0; j<4; j++) {
                    float3 toJet = _JetLights[j].xyz - i.world;
                    float d2 = dot(toJet,toJet);
                    half facing = saturate(dot(n,toJet)*rsqrt(d2+.0001));
                    half influence = saturate(1-d2*8);
                    spill += _JetLights[j].w*influence*influence*(.14+facing)/(1+d2*70);
                }
                colour += half3(2.27,.58,.086)*spill*_JetPower;
            }
            return half4(colour,1);
        }
        ENDHLSL
    }
    UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    UsePass "Universal Render Pipeline/Lit/DepthOnly"
    UsePass "Universal Render Pipeline/Lit/DepthNormals"
}
}

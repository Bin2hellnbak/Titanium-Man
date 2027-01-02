#ifndef QUAY_SURFACE_LIGHT
#define QUAY_SURFACE_LIGHT
// GGX distribution, height-correlated Smith visibility and Schlick Fresnel.
// URP light intensity absorbs the diffuse 1/pi. Return the incident cosine
// here so even grazing reflections go dark when the sun is behind a face.
float3 QuayDirect(float3 n,float3 v,float3 l,float3 baseColour,float metal,float rough)
{
    float3 h=SafeNormalize(v+l);
    float nl=saturate(dot(n,l)), nv=max(.001,saturate(dot(n,v)));
    float nh=saturate(dot(n,h));
    float a2=max(.0008,rough*rough*rough*rough);
    float d=nh*nh*(a2-1.)+1.;
    float vis=.5/max(.0001,nl*sqrt(nv*nv*(1.-a2)+a2)+nv*sqrt(nl*nl*(1.-a2)+a2));
    float3 f0=lerp(float3(.04,.04,.04),baseColour,metal);
    float3 f=lerp(f0,1.,pow(1.-saturate(dot(v,h)),5.));
    return (1.-f)*baseColour*(1.-metal)*nl+f*min(12.,nl*a2*vis/(d*d));
}
#endif

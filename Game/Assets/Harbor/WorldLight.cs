using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Titanium.Harbor
{
    // Sample the final camera pose, including first person and flight banking.
    // Only the game camera gets the atmosphere. The helmet feed and probes
    // must not enqueue their own copies.
    internal sealed class WorldLight
    {
        const string MotionKey="graphics.motion", FogKey="graphics.air";
        readonly HarborWalk pilot;
        readonly Camera view;
        readonly AirPass air;
        readonly MotionBlur shutter;
        readonly ColorAdjustments grade;
        readonly Texture2D weather;
        Vector3 lastPosition;
        Quaternion lastRotation;
        bool continuous, first;
        internal bool Motion {get;private set;}
        internal bool Fog {get;private set;}

        internal WorldLight(HarborWalk p)
        {
            pilot=p;
            view=p.View;
            Motion=p.Testing || PlayerPrefs.GetInt(MotionKey,1)!=0;
            Fog=p.Testing || PlayerPrefs.GetInt(FogKey,1)!=0;
            weather=CloudField();
            RenderSettings.skybox.SetTexture("_CloudField",weather);
            air=new AirPass(weather);
            var volume=Object.FindAnyObjectByType<Volume>();
            if(volume)
            {
                var profile=volume.profile;
                if(!profile.TryGet(out grade)) grade=profile.Add<ColorAdjustments>();
                if(!profile.TryGet(out shutter)) shutter=profile.Add<MotionBlur>();
                // The asset needs non-zero intensity for URP's build-time shader
                // scan. The runtime copy stays still until the camera moves.
                shutter.active=true;
                shutter.mode.Override(MotionBlurMode.CameraOnly);
                shutter.quality.Override(MotionBlurQuality.Medium);
                shutter.intensity.Override(0);
            }
            RenderPipelineManager.beginCameraRendering+=Begin;
        }

        internal void Toggle(bool motion)
        {
            if(motion) Motion=!Motion; else Fog=!Fog;
            if(pilot.Testing)return;
            PlayerPrefs.SetInt(motion?MotionKey:FogKey,(motion?Motion:Fog)?1:0);
            PlayerPrefs.Save();
        }

        void Begin(ScriptableRenderContext context,Camera camera)
        {
            if(camera!=view || !pilot || !pilot.isActiveAndEnabled || pilot.Title.Visible)return;
            Vector3 eye=view.transform.position;
            if(Fog && eye.y>HarborWalk.Sea && !HighPass.Inside(eye-HighPass.Origin))
                view.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(air);
        }

        internal void Frame(float wind)
        {
            var clock=pilot.Clock;
            bool title=pilot.Title.Visible;
            if(grade)
            {
                float night=clock.Night, rain=clock.Rain;
                grade.active=!title;
                grade.contrast.Override(9-4*night-2*rain);
                grade.saturation.Override(4-9*rain);
                grade.postExposure.Override(-.08f+.24f*night+.12f*rain);
                grade.colorFilter.Override(Color.Lerp(new Color(1,.985f,.962f),new Color(.925f,.968f,1),Mathf.Max(night,rain)));
            }
            var tr=view.transform;
            bool moving=Motion && !pilot.Paused && !pilot.Fitting && !title && wind<.02f &&
                tr.position.y>HarborWalk.Sea && !pilot.Falls.Locked;
            float change=Quaternion.Angle(tr.rotation,lastRotation);
            float travel=(tr.position-lastPosition).magnitude;
            bool cut=!continuous || first!=pilot.FirstPerson || change>32 || travel>8;
            if(shutter)
            {
                float dt=Mathf.Max(.006f,Time.unscaledDeltaTime);
                float pan=Mathf.InverseLerp(24,150,change/dt);
                float pace=Mathf.InverseLerp(7,41,travel/dt);
                float amount=Mathf.Max(pan,pace);
                shutter.clamp.Override(pilot.FirstPerson?.009f:.016f);
                shutter.intensity.Override(moving && !cut ? amount*(pilot.FirstPerson?.17f:.30f):0);
            }
            first=pilot.FirstPerson;
            continuous=moving;
            lastPosition=tr.position;
            lastRotation=tr.rotation;
        }

        // Periodic multi-scale value noise. Mips filter the far cloud deck
        // and low marine mist, with no per-frame texture generation.
        static Texture2D CloudField()
        {
            const int size=256;
            var rng=new System.Random(3188);
            float[] field=new float[size*size];
            float weight=.53f;
            for(int cells=5;cells<=160;cells*=2)
            {
                float[] grid=new float[cells*cells];
                for(int i=0;i<grid.Length;i++)grid[i]=(float)rng.NextDouble();
                for(int y=0;y<size;y++)
                {
                    float v=y*cells/(float)size;
                    int y0=(int)v*cells,y1=(y0+cells)%grid.Length;
                    v=Mathf.SmoothStep(0,1,v-(int)v);
                    for(int x=0;x<size;x++)
                    {
                        float u=x*cells/(float)size;
                        int x0=(int)u,x1=(x0+1)%cells;
                        u=Mathf.SmoothStep(0,1,u-x0);
                        field[y*size+x]+=weight*Mathf.Lerp(Mathf.Lerp(grid[y0+x0],grid[y0+x1],u),
                            Mathf.Lerp(grid[y1+x0],grid[y1+x1],u),v);
                    }
                }
                weight*=.5f;
            }
            var pixels=new byte[field.Length];
            for(int i=0;i<field.Length;i++)pixels[i]=(byte)(Mathf.Clamp01(field[i])*255);
            var texture=new Texture2D(size,size,TextureFormat.R8,true,true)
                {name="Marine cloud field",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear};
            texture.SetPixelData(pixels,0);
            texture.Apply(true,true);
            return texture;
        }

        internal void Release()
        {
            RenderPipelineManager.beginCameraRendering-=Begin;
            air.Release();
            Object.Destroy(weather);
            if(shutter)shutter.intensity.value=0;
            if(grade)grade.active=false;
        }
    }
}

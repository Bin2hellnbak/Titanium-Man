using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Titanium.Harbor
{
    // One orbit drives every outdoor surface. Only active play advances it.
    public sealed class HarborClock
    {
        public const float Period = 480;
        public float Seconds { get; private set; }
        internal const int Month=8;
        int nightIndex;
        internal float SharedTime=>nightIndex*Period+Seconds;
        public float Night { get; private set; }
        // Both players already share this clock, including on late join.
        public float Rain {get;private set;}
        public float Storm {get;private set;}
        public float Lightning {get;private set;}
        static float Window(float t,float a,float b)=>Smooth(a,a+10,t)*(1-Smooth(b-12,b,t));
        internal StormStrike Strike {get;private set;}
        readonly Light key;
        readonly CoastalCity city;
        readonly Light[] lamps = new Light[7];
        readonly Light[] spill = new Light[3];
        readonly Material bulbs, glass;
        readonly Color bulbPaint, windowPaint;
        readonly Bloom bloom;
        readonly float dayBloom, dayScatter;
        float last = -1;

        internal HarborClock(Transform quay, Material lamp, Material window, CoastalCity city)
        {
            this.city=city;
            key = RenderSettings.sun;
            bulbs = lamp;
            glass = window;
            bulbPaint = bulbs.color;
            windowPaint = glass.color;
            for (int i=0;i<lamps.Length;i++)
            {
                float x = (i%2==0 ? -1 : 1) * 5.65f * .71f;
                lamps[i] = AddLight(quay, "Quay lantern", new Color(1,.73f,.44f), 13);
                lamps[i].transform.position = new Vector3(x,6.48f,-30+10*i);
                lamps[i].type = LightType.Spot;
                lamps[i].spotAngle = 108;
                lamps[i].innerSpotAngle = 62;
                lamps[i].transform.rotation = Quaternion.Euler(90,0,0);
            }
            for (int i=0;i<spill.Length;i++)
                spill[i] = AddLight(quay, "Suit light", new Color(.18f,.74f,1), i<2 ? .82f : 1.85f);

            var volume = Object.FindAnyObjectByType<Volume>();
            if (volume && volume.profile.TryGet(out Bloom effect))
            {
                bloom = effect;
                dayBloom = bloom.intensity.value;
                dayScatter = bloom.scatter.value;
            }
            Advance(0);
        }

        static Light AddLight(Transform parent, string name, Color tint, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent,false);
            light.type = LightType.Point;
            light.shadows = LightShadows.None;
            light.range = range;
            light.color = tint;
            light.enabled = false;
            return light;
        }

        public void Advance(float dt)
        {
            float next=Seconds+dt;
            int crossed=Mathf.FloorToInt(next/Period);
            nightIndex=((nightIndex+crossed)%Month+Month)%Month;
            Seconds=Mathf.Repeat(next,Period);
            // A 30 Hz lighting update is sufficient even at the horizon.
            if (crossed==0 && Mathf.Abs(Seconds-last) < 1f/30) return;
            // Advance the terminator continuously, including across midnight.
            float lunar=(.21f+SharedTime/(Month*Period))*2*Mathf.PI;
            Shader.SetGlobalVector("_MoonPhase",new Vector4(Mathf.Sin(lunar),-Mathf.Cos(lunar),0,0));
            last = Seconds;
            float angle = 29 - 360 * Seconds / Period;
            var orbit = Quaternion.Euler(angle,137,0);
            var sun = orbit * Vector3.back;
            float day = Smooth(-.18f,.35f,sun.y);
            float dusk = 1 - Smooth(0,.36f,Mathf.Abs(sun.y));
            Night = 1 - Smooth(-.25f,.10f,sun.y);
            Storm=Window(Seconds,55,98)+Window(Seconds,326,399);
            Rain=.63f*(Window(Seconds,10,136)+Window(Seconds,306,434))+.37f*Storm;
            Strike=StormStrike.At(Seconds);
            Lightning=Strike==null ? 0 : Storm*Strike.Light(Seconds);
            if (Lightning>0)Shader.SetGlobalVector("_StormCloud",Strike.Cloud);
            Shader.SetGlobalVector("_QuayCycle",new Vector4(1-day,dusk,Night,Rain));
            Shader.SetGlobalVector("_StormLight",new Vector4(Storm,Lightning,0,0));
            Shader.SetGlobalVector("_QuaySun",sun);
            // Integer tile offsets make midnight wrap without a visible jump.
            float drift=Seconds/Period;
            Shader.SetGlobalVector("_CloudDrift",new Vector4(drift,-drift,0,0));
            key.shadowStrength=Mathf.Lerp(.91f,.58f,Mathf.Max(Rain,Night*.62f));

            // Swap the shadow caster at the horizon while its intensity is zero.
            bool moon = sun.y < 0;
            key.transform.rotation = moon ? Quaternion.Euler(angle+180,137,0) : orbit;
            key.color = moon ? new Color(.5f,.69f,1) :
                Color.Lerp(new Color(1,.87f,.72f),new Color(1,.45f,.17f),dusk);
            key.intensity = (moon ? .36f : 2.45f)*Smooth(0,.42f,Mathf.Abs(sun.y));
            RenderSettings.fogColor = air = Sky(new Color(.76f,.835f,.88f),new Color(.09f,.14f,.235f),new Color(1,.43f,.22f));
            RenderSettings.ambientSkyColor = Sky(new Color(.69f,.79f,.94f),new Color(.13f,.21f,.37f),new Color(.55f,.38f,.53f));
            RenderSettings.ambientEquatorColor = Sky(new Color(.54f,.61f,.67f),new Color(.062f,.092f,.16f),new Color(.54f,.27f,.18f));
            RenderSettings.ambientGroundColor = Color.Lerp(new Color(.046f,.055f,.082f),new Color(.39f,.365f,.34f),day);

            key.intensity=key.intensity*(1-.79f*Rain)+Lightning*(.65f+Night*.48f);
            air=Color.Lerp(air,new Color(.43f,.51f,.58f)*(1-.8f*Night),Rain)+Color.white*(Lightning*.12f);
            RenderSettings.fogColor=air;
            RenderSettings.ambientSkyColor=Color.Lerp(RenderSettings.ambientSkyColor,air,Rain*.82f)+new Color(.19f,.24f,.36f,0)*Lightning;
            foreach (var light in lamps)
            {
                light.enabled = Night>.01f;
                light.intensity = 56*Night;
            }
            // Keep the map's shared Lit variant in the standalone player.
            bulbs.color = Color.Lerp(bulbPaint,new Color(10,7.2f,3.6f),Night);
            glass.color = Color.Lerp(windowPaint,new Color(2.7f,1.65f,.66f),Night);
            city.LightCity(Night);
            if (bloom)
            {
                bloom.intensity.value = Mathf.Lerp(dayBloom,.98f,Night);
                bloom.scatter.value = Mathf.Lerp(dayScatter,.78f,Night);
            }

            Color Sky(Color noon, Color midnight, Color horizon) =>
                Color.Lerp(Color.Lerp(midnight,noon,day),horizon,dusk*.75f);
        }

        Color air;
        public void WaterView(float height,bool volume=true)
        {
            float blend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(HarborWalk.Sea+.05f,HarborWalk.Sea-.48f,height));
            float density=volume ? .00156f+.00225f*Rain+.0016f*Storm : .00265f+.0035f*Rain+.002f*Storm;
            RenderSettings.fogDensity=Mathf.Lerp(density,.086f,blend);
            RenderSettings.fogColor=Color.Lerp(air,new Color(.055f,.326f,.386f)*(1-.75f*Night),blend);
        }

        public void Illuminate(WalkerRig rig)
        {
            for (int i=0;i<spill.Length;i++)
            {
                var light = spill[i];
                light.enabled = rig.Outfit.Equipped && Night>.01f;
                if (!light.enabled) continue;
                var joint = rig.Bones[i<2 ? 11+8*i : 2];
                light.transform.position = joint.TransformPoint(i<2 ?
                    new Vector3(.01f*(i*2-1),.008f,.066f) : new Vector3(.003f,.098f,.27f));
                light.intensity = Night*(i<2 ? .14f : .48f);
            }
        }

        static float Smooth(float a,float b,float value) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,value));

        public void Release()
        {
            Shader.SetGlobalVector("_CloudDrift",Vector4.zero);
            Shader.SetGlobalVector("_QuayCycle",Vector4.zero);
            Shader.SetGlobalVector("_QuaySun",Vector4.zero);
            Shader.SetGlobalVector("_MoonPhase",Vector4.zero);
            Shader.SetGlobalVector("_StormLight",Vector4.zero);
            if (bloom)
            {
                bloom.intensity.value = dayBloom;
                bloom.scatter.value = dayScatter;
            }
        }
    }
}

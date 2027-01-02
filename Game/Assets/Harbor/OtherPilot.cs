using UnityEngine;
using Object=UnityEngine.Object;

namespace Titanium.Harbor
{
    // A presentation rig only. Never give it a controller, input, camera,
    // listener, reflection probe, settings writer or its own gantry.
    sealed class OtherPilot
    {
        readonly HarborWalk local;
        readonly GameObject root=new("Second pilot");
        readonly WalkerRig rig;
        readonly PlateWear wear;
        ScrapeFX friction;
        readonly FallPose fall;
        readonly ThrusterAudio engines;
        readonly HarborAudio sound;
        readonly LimbDrives joints;
        readonly ImpactVoice voice;
        readonly BodyImpact body;
        readonly MetalImpact metal;
        readonly AirFit.Sounds air;
        byte strike, foot;
        bool visor;
        PilotSpeech speech;
        internal readonly SuitWeapons Weapons;
        internal bool Fresh=>visible && Time.unscaledTime-received<.35f;
        internal WalkerRig Avatar => rig;
        internal PilotFrame Frame => target;
        internal bool Suited => visible && target.Equipped && Time.unscaledTime-received<2;
        internal Vector3 Position => root.transform.position;
        internal bool Nearby => visible && (root.transform.position-local.transform.position).sqrMagnitude<32*32;
        internal void Listen(in SpeechFrame frame) => (speech??=new PilotSpeech(rig)).Push(frame);
        internal void Speak(bool enabled)
        {
            bool linked=local.Crew.Call.Linked;
            if(enabled && (Nearby || linked))
            {
                speech?.Link(linked);
                speech?.Tick();
            }
            else speech?.Reset();
        }

        readonly Mesh street;
        readonly Material clothes;
        PilotFrame last, target;
        Vector3 from;
        float received, interval, yaw;
        bool onPad, visible;
        BayPanels panels, delivery;

        internal OtherPilot(HarborWalk pilot)
        {
            local=pilot;
            rig=new WalkerRig(root.transform,true);
            Weapons=new SuitWeapons(pilot,rig,true);
            wear=new PlateWear(rig,new SuitHealth(),false);
            street=rig.Skin.sharedMesh;
            clothes=rig.Skin.sharedMaterial;
            fall=new FallPose(rig.Bones);
            engines=root.AddComponent<ThrusterAudio>();
            engines.Setup(rig);
            sound=root.AddComponent<HarborAudio>();
            joints=root.AddComponent<LimbDrives>();
            joints.Setup(rig);
            voice=root.AddComponent<ImpactVoice>();
            voice.Bind(rig.Visor.Head,true);
            body=root.AddComponent<BodyImpact>();
            metal=root.AddComponent<MetalImpact>();
            air=new AirFit.Sounds(root,true);
        }

        internal bool Accept(PilotFrame value)
        {
            if(visible && unchecked((int)(value.Number-target.Number))<=0) return false;
            wear.Follow(value.WearRevision,value.Stamp);
            if(value.Equipped && !value.Landing)wear.Dirt(value.Sand/255f,value.Mud/255f);
            bool snap=!visible || (value.Position-target.Position).sqrMagnitude>64;
            if(snap)
            {
                root.SetActive(true);
                root.transform.position=value.Position;
                rig.Reset();
                yaw=value.Heading;
                // The first snapshot establishes a baseline, not an event log.
                foot=value.Foot;
                strike=value.Strike;
                visor=value.Open;
                visible=true;
                PilotContacts.Join(root.transform);
            }
            last=snap?value:target;
            // Blend from the dive actually visible on the observer. Starting
            // at a fresh standing pose would give a one-frame pop on impact.
            if(value.Landing && !last.Landing) last.Fall=new LandingFrame(rig.Bones);
            target=value;
            from=root.transform.position;
            interval=Mathf.Clamp(Time.unscaledTime-received,1f/CrewSession.TickRate,.15f);
            received=Time.unscaledTime;
            return true;
        }

        internal void Render(bool reserved)
        {
            if(!visible) return;
            float dt=Mathf.Clamp(Time.unscaledDeltaTime,.0001f,.1f);
            float age=Time.unscaledTime-received;
            float t=Mathf.Clamp01(age/interval);
            root.transform.position=Vector3.Lerp(from,target.Position,t);
            float angle=Mathf.LerpAngle(last.Heading,target.Heading,t);
            var motion=Vector3.Lerp(last.Motion,target.Motion,t);
            bool held=target.Paused || age>.35f;
            if(held) motion=Vector3.zero;
            float phase=Mathf.Repeat(last.Phase+Mathf.DeltaAngle(last.Phase*360,target.Phase*360)*t/360,1);
            float vertical=Mathf.Lerp(last.Vertical,target.Vertical,t);
            bool bay=target.Bay>=0 && reserved;
            if(!bay) EndBay();
            if(delivery!=null && (target.Air<0 || target.Equipped))
            {
                air.Stop();
                delivery.Release();
                delivery=null;
            }
            if(target.Equipped && panels!=null) { panels.Release(); panels=null; }
            var suit=rig.Outfit;
            if(suit.Equipped!=target.Equipped) suit.Toggle();
            if(suit.Shell!=target.Shell || suit.Trim!=target.Trim) suit.Paint(target.Shell,target.Trim);
            if(suit.Equipped)
            {
                rig.Visor.Follow(target.Open,Mathf.Lerp(last.Visor,target.Visor,t)/255f);
                if(visor!=target.Open) sound.Servo(rig.Visor);
            }
            else if(last.Equipped) sound.StopServo();
            visor=target.Open;
            rig.Surge.Step(target.Boost,dt);
            rig.Animate(motion,target.Ground,vertical,dt,angle,Mathf.DeltaAngle(yaw,angle)/dt,
                0,Mathf.Lerp(last.Bank,target.Bank,t),target.Flying,phase);
            yaw=angle;
            if(bay)
            {
                onPad=true;
                float time=last.Bay<0 || target.Equipped ? target.Bay : Mathf.Lerp(last.Bay,target.Bay,t);
                local.Gantry.Machinery.Listen(time,held);
                rig.Brace(Mk3Gantry.Bracing(time));
                Mk3Gantry.Pose(rig,time,local.Gantry.Machinery,ref panels);
            }
            else if(target.Air>=0)
            {
                if(!target.Equipped) delivery??=new BayPanels(rig,true);
                float time=last.Air<0 || target.Equipped ? target.Air : Mathf.Lerp(last.Air,target.Air,t);
                float clock=AirFit.Pose(rig,delivery,time);
                air.Pause(held);
                air.Sample(time,clock);
            }
            else if(target.Swimming) HarborWalk.SwimPose(rig,motion.magnitude);
            else if(target.Landing)
            {
                target.Fall.Apply(rig.Bones,last.Fall,t);
                if(strike!=target.Strike)
                {
                    if(suit.Equipped) metal.Strike(target.Fall.Point,Mathf.InverseLerp(10,28,target.Fall.Speed));
                    else
                    {
                        body.Strike(target.Fall.Point,target.Fall.Speed);
                        voice.ReactToFall(target.Fall.Damage);
                    }
                }
            }
            else
            {
                if(target.Dive>0) fall.Dive(target.Dive,Time.time);
                if(target.Brace>0) fall.Brace(target.Brace,.22f);
                if(foot!=target.Foot && !held && (t>=.5f || target.Foot==last.Foot))
                {
                    int heel=target.Foot&1;
                    bool landed=(target.Foot&2)!=0;
                    var at=rig.Heel(heel);
                    if(landed) at.y=target.Position.y;
                    sound.Step(at,Mathf.Clamp01(motion.magnitude/5.65f),landed,suit.Equipped);
                    foot=target.Foot;
                }
            }
            strike=target.Strike;
            if(held || bay || target.Landing || target.Air>=0) foot=target.Foot;
            if(target.Flying && !target.Landing)
                rig.Bones[0].position+=Vector3.up*Mathf.Lerp(last.Ride,target.Ride,t);
            if(target.Surface!=0)friction??=new ScrapeFX();
            friction?.Frame(held?(byte)0:target.Surface,root.transform.position+target.Friction,motion);
            Weapons.Step(target.Fire,target.Position+target.Aim,dt,!held && !bay && target.Equipped &&
                !target.Landing && !target.Swimming && target.Air<0);
            rig.DrawThrust(local.View.transform,true);
            joints.UpdateMotors(dt,suit.Equipped && !held);
            engines.Mix(dt,target.Flying && suit.Equipped,held,motion.magnitude);
        }

        internal void EndBay()
        {
            if(!onPad) return;
            panels?.Release();
            panels=null;
            local.Gantry.Machinery.Park();
            onPad=false;
        }

        internal void Hide()
        {
            EndBay();
            Weapons.Reset();
            speech?.Reset();
            air.Stop();
            if(joints) joints.UpdateMotors(0,false);
            delivery?.Release();
            delivery=null;
            if(root)
            {
                PilotContacts.Leave(root.transform);
                root.SetActive(false);
            }
            friction?.Release();
            friction=null;
            visible=false;
        }

        internal void Dispose()
        {
            Hide();
            Weapons.Release();
            speech?.Dispose();
            wear.Release();
            rig.ReleaseThrust();
            Object.Destroy(root);
            Object.Destroy(street);
            Object.Destroy(clothes);
            Object.Destroy(rig.Outfit.Plates);
            Object.Destroy(rig.Outfit.Finish);
        }
    }
}

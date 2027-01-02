using UnityEngine;
using UnityEngine.InputSystem;

namespace Titanium.Harbor
{
    // One simulation for the local rig and the interpolated peer. Only the
    // host scores hits. Ray tests use the visible bones even during banking.
    internal sealed class SuitWeapons
    {
        const byte Left=1,Right=2,Core=4,Guns=8,Rocket=16;
        const float Reach=290;
        readonly HarborWalk owner;
        readonly WalkerRig rig;
        readonly bool remote;
        readonly float[] lift=new float[2], linger=new float[5];
        WeaponLight light;
        byte controls;
        bool enabled,blocked,tracking,hot,idle;
        float time,shot,cycle,volley,pulse,barrel;
        int barrelSide;
        Vector3 missile,velocity;
        internal byte Fire {get;private set;}
        internal Vector3 Aim {get;private set;}
        internal float Charge {get;private set;}
        internal float Heat {get;private set;}
        internal float Reload {get;private set;}
        internal float Cooldown {get;private set;}
        internal bool Locked {get;private set;}
        internal bool Aiming=>controls!=0 || Fire!=0 || pulse>0;
        internal bool Shooting=>rig.PalmMask!=0;
        internal int Shots {get;private set;}
        internal bool Launched=>time>0;
        internal bool FiringCore=>pulse>0;

        internal SuitWeapons(HarborWalk pilot,WalkerRig avatar,bool peer)
        {
            owner=pilot;rig=avatar;remote=peer;
        }

        internal void BeginInput(){enabled=false;controls=0;}
        internal void Read(Keyboard k,Mouse m,float dt)
        {
            enabled=rig.Outfit.Equipped && !owner.Fitting && !owner.Falls.Locked && !owner.Swimming && !owner.Sinking;
            if(!enabled)return;
            idle=false;
            bool held=GameKeys.Held(k,Key.M) || m?.middleButton.isPressed==true;
            if(blocked)
            {
                if(held || m?.leftButton.isPressed==true || m?.rightButton.isPressed==true ||
                    GameKeys.Held(k,Key.U) || GameKeys.Held(k,Key.O) || GameKeys.Held(k,Key.X) || GameKeys.Held(k,Key.N))return;
                blocked=false;
            }
            void Hold(int i,bool on,float duration)
            {
                if(on && (Fire&(1<<i))==0)linger[i]=duration;
                if(on)controls|=(byte)(1<<i);
                if(linger[i]>0)controls|=(byte)(1<<i);
                linger[i]=Mathf.Max(0,linger[i]-dt);
            }
            Hold(0,m?.leftButton.isPressed==true || GameKeys.Held(k,Key.U),.31f);
            Hold(1,m?.rightButton.isPressed==true || GameKeys.Held(k,Key.O),.31f);
            if(GameKeys.Held(k,Key.X))controls|=Core;
            Hold(3,GameKeys.Held(k,Key.N),.22f);
            Hold(4,GameKeys.Tap(k,Key.M) || m?.middleButton.wasPressedThisFrame==true,.16f);
        }

        internal void Local(float dt)
        {
            if(!enabled || !rig.Outfit.Equipped || owner.Falls.Locked || owner.Paused || owner.Fitting ||
                owner.Swimming || owner.Sinking || owner.Choosing || owner.Assistant.Typing)
            { Stop();return; }
            var view=owner.View.transform;
            var ray=new Ray(view.position,view.forward);
            float distance=Physics.Raycast(ray,out var hit,Reach,Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore)?hit.distance:Reach;
            Locked=owner.Crew.Target(false,out var victim) && Contact(ray,victim,.06f,ref distance);
            var point=ray.GetPoint(distance);
            // Never shoot back at the follow camera when it is against cover.
            if(Vector3.Dot(point-rig.Bones[2].position,view.forward)<.25f)point=rig.Bones[2].position+view.forward*.25f;
            Step(controls,point,dt,true);
        }

        internal static bool Contact(Ray ray,WalkerRig target,float extra,ref float limit)
        {
            bool found=false;
            for(int i=0;i<7;i++)
            {
                int joint=i switch {3=>4,4=>10,5=>18,6=>3,_=>i};
                Vector3 delta=target.Bones[joint].position-ray.origin;
                float along=Vector3.Dot(delta,ray.direction);
                float r=extra+(i<3?.30f:i==3?.205f:.18f);
                float inside=r*r-(delta-ray.direction*along).sqrMagnitude;
                if(inside<=0 || along+r<0)continue;
                float at=Mathf.Max(.001f,along-Mathf.Sqrt(inside));
                if(at>=limit)continue;
                limit=at;found=true;
            }
            return found;
        }

        internal void Step(byte mask,Vector3 point,float dt,bool live)
        {
            if(!live){Stop();return;}
            idle=false;
            dt=Mathf.Clamp(dt,.0001f,.08f);
            Reload=Mathf.Max(0,Reload-dt);
            Cooldown=Mathf.Max(0,Cooldown-dt);
            pulse=Mathf.Max(0,pulse-dt);
            if(mask!=0)Aim=point;
            Fire=mask;
            if(mask==0 && time<=0 && pulse<=0 && lift[0]<=0 && lift[1]<=0 && Heat<=0 && Charge<=0 && barrel<=0)
            {
                rig.PalmMask=0;
                light?.Fade(dt);
                return;
            }
            light??=new WeaponLight(owner.View,remote);
            light.Begin(dt);
            bool hasTarget=owner.Crew.Target(remote,out var victim);
            Vector3 chest=rig.Bones[2].TransformPoint(.003f,.098f,.154f);
            bool charging=(mask&Core)!=0 && Cooldown<=0;
            Charge=charging?Mathf.Min(1,Charge+dt/.82f):0;
            if(Charge>=1)
            {
                Charge=0;Cooldown=2.9f;pulse=.41f;cycle=0;
                light.Sound(1,chest);
            }
            if(Charge>0)light.Charge(chest,Charge);
            bool guns=(mask&Guns)!=0 && !hot;
            Heat=Mathf.Clamp01(Heat+dt*(guns?.43f:-.63f));
            if(Heat>=1)hot=true;else if(Heat<.16f)hot=false;
            barrel=Mathf.MoveTowards(barrel,guns?1:0,dt*8);
            rig.PalmMask=0;
            shot-=dt;
            bool tick=shot<=0;
            if(tick)shot=.105f+Mathf.Max(-.05f,shot);
            for(int i=0;i<2;i++)
            {
                bool beam=(mask&(1<<i))!=0;
                float prev=lift[i];
                lift[i]=Mathf.MoveTowards(prev,beam||guns?1:0,dt*(beam||guns?6.8f:4.6f));
                if(lift[i]<=0)continue;
                rig.PalmMask|=1<<i;
                Vector3 at=Raise(i,Mathf.SmoothStep(0,1,lift[i]));
                if(!beam || lift[i]<.85f)continue;
                if(prev<.85f)light.Sound(0,at);
                Beam(at,false,tick?3:0,victim);
            }
            if(rig.PalmMask!=0)
            {
                float open=Mathf.Max(lift[0],lift[1]);
                rig.Skin.SetBlendShapeWeight(0,100*Mathf.Max(open,Mathf.Clamp01(rig.FlightBlend/.57f)));
                if(!remote && owner.FirstPerson)light.Arms(rig);
            }
            if(pulse>0)
            {
                cycle-=dt;
                bool blast=cycle<=0;
                if(blast)cycle+=.1f;
                Beam(chest,true,blast?12:0,victim);
            }
            if(barrel>0)
            {
                volley-=dt;
                for(int i=0;i<2;i++)
                {
                    var socket=rig.Bones[7+8*i].TransformPoint((i*2-1)*.076f,-.16f,.044f);
                    var dir=(Aim-socket).normalized;
                    var at=light.Barrel(i,socket,dir,barrel);
                    if(guns && barrel>=.95f && volley<=0 && i==barrelSide)
                    {
                        volley=.075f+Mathf.Clamp(volley,-.03f,0);
                        barrelSide=1-i;
                        Shots++;
                        light.Sound(2,at);
                        var end=Trace(at,dir,Reach,2,victim,0,out bool hit);
                        light.Tracer(at,end,hit);
                    }
                }
            }
            if((mask&Rocket)!=0 && Reload<=0 && time<=0)
            {
                Reload=2.45f;time=2.35f;
                missile=rig.Bones[6].position+rig.Bones[2].up*.15f;
                tracking=hasTarget && (Aim-victim.Bones[2].position).sqrMagnitude<3;
                velocity=(Aim-missile).normalized*38+Vector3.up*5;
                light.Sound(3,missile);
            }
            if(time>0)
            {
                time-=dt;
                if(tracking && hasTarget)
                    velocity=Vector3.RotateTowards(velocity,victim.Bones[2].position-missile,dt*3.8f,0);
                else tracking=false;
                velocity=velocity.normalized*Mathf.Min(156,velocity.magnitude+dt*190);
                missile=Trace(missile,velocity.normalized,velocity.magnitude*dt,38,victim,.11f,out bool hit);
                if(hit || time<=0){time=0;light.Burst(missile,1.8f);light.Sound(4,missile);}
                else light.Fly(missile,velocity.normalized);
            }
            light.End();
        }

        Vector3 Raise(int i,float amount)
        {
            int side=i*2-1,k=6+8*i;
            var arm=rig.Bones[k];var fore=rig.Bones[k+1];var palm=rig.Bones[k+2];
            var fwd=(Aim-arm.position).normalized;
            if(fwd.sqrMagnitude<.5f)fwd=rig.Bones[2].forward;
            var frame=Quaternion.LookRotation(fwd,Vector3.up);
            var elbow=frame*new Vector3(.22f*side,-.29f,1);
            arm.rotation=Quaternion.Slerp(arm.rotation,Quaternion.FromToRotation(fore.position-arm.position,elbow)*arm.rotation,amount);
            var reach=frame*new Vector3(-.14f*side,.26f,1);
            fore.rotation=Quaternion.Slerp(fore.rotation,Quaternion.FromToRotation(palm.position-fore.position,reach)*fore.rotation,amount);
            var bind=Quaternion.LookRotation(FlightPose.PalmNormal(side),Vector3.down);
            var pivot=FlightPose.Wrist(side);
            var wrist=palm.TransformPoint(pivot);
            palm.rotation=Quaternion.Slerp(palm.rotation,Quaternion.LookRotation(fwd,Vector3.up)*Quaternion.Inverse(bind),amount);
            palm.position+=wrist-palm.TransformPoint(pivot);
            return palm.TransformPoint(FlightPorts.Offset(false,side))+fwd*.024f;
        }

        void Beam(Vector3 at,bool core,int damage,WalkerRig victim)
        {
            var dir=(Aim-at).normalized;
            var end=Trace(at,dir,Reach,damage,victim,0,out bool hit);
            light.Beam(at,end,core,hit);
        }

        Vector3 Trace(Vector3 at,Vector3 dir,float limit,int damage,WalkerRig victim,float extra,out bool hit)
        {
            var ray=new Ray(at,dir);
            hit=Physics.Raycast(ray,out var wall,limit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            if(hit)limit=wall.distance;
            if(victim!=null && Contact(ray,victim,extra,ref limit))
            {
                hit=true;
                if(damage>0)owner.Crew.Strike(remote,damage);
            }
            return ray.GetPoint(limit);
        }

        internal void Stop()
        {
            if(idle)return;
            idle=blocked=true;
            controls=Fire=0;
            if(light!=null)light.Hide();
            rig.PalmMask=0;
            Locked=tracking=false;
            lift[0]=lift[1]=time=Charge=pulse=barrel=0;
            System.Array.Clear(linger,0,linger.Length);
        }
        internal void Reset(){Stop();Reload=Cooldown=Heat=0;hot=false;}
        internal void Release()=>light?.Release();
    }
}

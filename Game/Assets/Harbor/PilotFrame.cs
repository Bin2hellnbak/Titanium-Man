using Unity.Netcode;
using UnityEngine;

namespace Titanium.Harbor
{
    // Absolute frames tolerate dropped packets and let a late joiner start
    // midway through a flight or fitting without replaying old inputs.
    internal struct PilotFrame : INetworkSerializable
    {
        internal uint Number;
        internal byte Fire;
        internal Vector3 Aim;
        internal int WearRevision,Stamp;
        internal Vector3 Position, Motion;
        internal float Heading, Bank, Day, Bay, Air, Dive, Brace;
        internal byte Shell, Trim, Profile, Battery;
        internal byte Sand, Mud, Surface;
        internal Vector3 Friction;
        internal float Ride;
        internal float LookYaw, LookPitch;
        internal ulong Instruments;
        internal bool Live=>(Instruments&(1UL<<36))!=0;
        internal float KmH=>((Instruments>>37)&1023);
        internal void CaptureHud(HarborWalk p)
        {
            Instruments=(ulong)Mathf.Clamp(Mathf.RoundToInt(p.MeasuredSpeed*3.6f),0,1023)<<37;
            if(p.DisplayLive) Instruments|=1UL<<36;
            for(int i=0;i<18;i++)
            {
                int health=p.Falls.Suit[(Plate)i];
                Instruments|=(health<=35?2UL:health<100?1UL:0UL)<<(i*2);
            }
        }
        internal float Vertical, Phase;
        internal byte Foot, Strike, Visor;
        internal LandingFrame Fall;
        byte flags;
        internal bool Paused => (flags&64)!=0;
        internal bool Equipped => (flags&1)!=0;
        internal bool Open => (flags&2)!=0;
        internal bool Ground => (flags&4)!=0;
        internal bool Flying => (flags&8)!=0;
        internal bool Landing => (flags&16)!=0;
        internal bool Swimming => (flags&128)!=0;
        internal bool Boost => (flags&32)!=0;

        internal PilotFrame(HarborWalk p,uint number) : this()
        {
            Number=number;
            Fire=p.Rig.Outfit.Equipped && !p.Paused && !p.Falls.Locked ? p.Weapons.Fire:(byte)0;
            Aim=p.Weapons.Aim-p.transform.position;
            WearRevision=p.Falls.Wear.Revision;
            Stamp=p.Falls.Wear.Next(number);
            Position=p.transform.position;
            Motion=p.Paused?Vector3.zero:p.Rig.Motion;
            Vertical=p.Rig.Vertical;
            Phase=p.Rig.Cycle;
            Foot=p.FootSignal;
            Strike=p.Falls.StrikeId;
            Visor=(byte)Mathf.RoundToInt(p.Rig.Visor.Travel*255);
            Fall=p.Falls.Locked?new LandingFrame(p):default;
            Heading=Mathf.Repeat(p.Heading,360);
            Bank=p.Bank;
            Day=p.Clock.SharedTime;
            Bay=p.Gantry.Elapsed;
            Air=p.Delivery.Elapsed;
            Dive=p.Falls.Dive;
            Brace=p.Falls.Brace;
            var suit=p.Rig.Outfit;
            Instruments=0;
            if(suit.Equipped && p.Crew.Call.Connected) CaptureHud(p);
            Profile=suit.DisplayProfile;
            Sand=(byte)Mathf.RoundToInt(p.Falls.Wear.Sand*255);
            Mud=(byte)Mathf.RoundToInt(p.Falls.Wear.Mud*255);
            Surface=p.Flying && !p.Paused?p.ContactType:(byte)0;
            Ride=p.Flying?p.RideOffset:0;
            Friction=Surface==0?Vector3.zero:p.RubPoint-p.transform.position;
            Battery=(byte)Mathf.RoundToInt(p.DisplayCharge*255);
            LookYaw=Mathf.DeltaAngle(p.Heading,p.Yaw);
            LookPitch=Mathf.DeltaAngle(0,p.View.transform.eulerAngles.x);
            Shell=(byte)suit.Shell;
            Trim=(byte)suit.Trim;
            flags=(byte)((suit.Equipped?1:0)|(p.Rig.Visor.Open?2:0)|(p.Body.isGrounded?4:0)|
                (p.Flying?8:0)|(p.Falls.Locked?16:0)|(p.Rig.Surge.Driving?32:0)|(p.Paused?64:0)|(p.Swimming?128:0));
        }

        internal bool Valid => Fire<=31 && (Fire==0 || Aim.sqrMagnitude<400*400 && Equipped && !Landing && !Paused) &&
            Position.sqrMagnitude<1e10f && Motion.sqrMagnitude<1e8f &&
            Mathf.Abs(Vertical)<200 && Phase>=0 && Phase<=1 && (!Landing || Fall.Valid) &&
            Surface<=4 && Mathf.Abs(Ride)<1.3f && Friction.sqrMagnitude<12 &&
            Mathf.Abs(LookYaw)<=180 && Mathf.Abs(LookPitch)<=180 && Profile==MarkIIIDisplay.Id &&
            Heading>=0 && Heading<=360 && Mathf.Abs(Bank)<90 && Day>=0 && Day<HarborClock.Month*HarborClock.Period &&
            Bay>=-1 && Bay<=Mk3Gantry.Duration && Air>=-1 && Air<120 && (Air<0 || Bay<0) &&
            Dive>=0 && Dive<=1 && Brace>=0 && Brace<=1 && Shell<Armour.Palette.Length && Trim<Armour.Palette.Length;

        public void NetworkSerialize<T>(BufferSerializer<T> s) where T:IReaderWriter
        {
            s.SerializeValue(ref Number);
            s.SerializeValue(ref WearRevision);
            s.SerializeValue(ref Stamp);
            s.SerializeValue(ref Position);
            s.SerializeValue(ref Motion);
            s.SerializeValue(ref Heading);
            s.SerializeValue(ref Bank);
            s.SerializeValue(ref Day);
            s.SerializeValue(ref Bay);
            s.SerializeValue(ref Air);
            s.SerializeValue(ref Dive);
            s.SerializeValue(ref Brace);
            s.SerializeValue(ref Shell);
            s.SerializeValue(ref Trim);
            s.SerializeValue(ref flags);
            s.SerializeValue(ref Vertical);
            s.SerializeValue(ref Phase);
            s.SerializeValue(ref Foot);
            s.SerializeValue(ref Strike);
            s.SerializeValue(ref Visor);
            s.SerializeValue(ref Profile);
            s.SerializeValue(ref Battery);
            // One-degree steps across the useful view range. Leave room in
            // the impact packet for the complete ragdoll.
            byte pan=(byte)Mathf.RoundToInt(Mathf.Clamp(LookYaw,-90,90)+90);
            byte tilt=(byte)Mathf.RoundToInt(Mathf.Clamp(LookPitch,-90,90)+90);
            s.SerializeValue(ref pan);
            s.SerializeValue(ref tilt);
            if(s.IsReader){ LookYaw=pan-90; LookPitch=tilt-90; }
            if(!Landing && Equipped)
            {
                s.SerializeValue(ref Fire);
                if(Fire!=0)s.SerializeValue(ref Aim);
                else if(s.IsReader)Aim=Vector3.zero;
                s.SerializeValue(ref Sand);
                s.SerializeValue(ref Mud);
                s.SerializeValue(ref Instruments);
            }
            else if(s.IsReader){Fire=0;Aim=Vector3.zero;}
            if(Flying && !Landing && Equipped)
            {
                s.SerializeValue(ref Ride);
                s.SerializeValue(ref Surface);
                if(Surface!=0)s.SerializeValue(ref Friction);
                else if(s.IsReader)Friction=Vector3.zero;
            }
            else if(s.IsReader){Ride=0;Surface=0;Friction=Vector3.zero;}
            if(Landing) Fall.NetworkSerialize(s);
            else if(s.IsReader) Fall=default;
        }
    }
}

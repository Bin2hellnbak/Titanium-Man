using UnityEngine;

namespace Titanium.Harbor
{
    // The host simulates both sets of weapons. Peers send controls and aim,
    // never damage amounts, player IDs or a claim that a projectile hit.
    sealed partial class CrewSession
    {
        internal bool Pvp=>Active && crew && crew.IsSpawned && crew.Combat.Value;
        internal int Shield {get;private set;}=100;
        internal int Rival {get;private set;}=100;
        internal float Hurt,Hit;
        bool wasPvp;
        float protectHost,protectGuest;

        internal void SwitchPvp()
        {
            if(!Active || !Hosting || !crew || !crew.IsSpawned)return;
            crew.Combat.Value=!crew.Combat.Value;
            CheckMode();
        }

        void CheckMode()
        {
            if(wasPvp==Pvp)return;
            wasPvp=Pvp;
            ClearCombat();
            Tell(Pvp?"PvP on   /   Weapons live":"PvP off   /   Pilots protected");
        }

        void ClearCombat()
        {
            Shield=Rival=100;
            Hurt=Hit=protectHost=protectGuest=0;
            pilot.Weapons?.Reset();
            other?.Weapons.Reset();
        }

        internal bool Target(bool firingGuest,out WalkerRig victim)
        {
            victim=null;
            if(!Pvp || !HasPeer || other==null || !other.Fresh)return false;
            if(firingGuest)
            {
                if(pilot.Paused || pilot.Fitting || pilot.Falls.Locked || pilot.Title.Visible)return false;
                victim=pilot.Rig;
            }
            else
            {
                var f=other.Frame;
                if(f.Paused || f.Landing || f.Bay>=0 || f.Air>=0)return false;
                victim=other.Avatar;
            }
            return true;
        }

        internal void Strike(bool firingGuest,int strength)
        {
            if(!Hosting || !Target(firingGuest,out _))return;
            float now=Time.unscaledTime;
            if(now<(firingGuest?protectHost:protectGuest))return;
            byte remaining=(byte)Mathf.Max(0,(firingGuest?Shield:Rival)-strength);
            if(remaining==0)
            {
                if(firingGuest)protectHost=now+3;else protectGuest=now+3;
            }
            crew.ReportRpc(firingGuest,remaining);
            Report(firingGuest,remaining);
        }

        internal void Report(bool hitHost,byte remaining)
        {
            if(!Active || !HasPeer)return;
            bool hurt=Hosting==hitHost;
            int after=remaining==0?100:remaining;
            if(hurt){Shield=after;Hurt=Time.unscaledTime+.24f;}
            else {Rival=after;Hit=Time.unscaledTime+.17f;}
            if(remaining!=0)return;
            if(hurt)pilot.Respawn();
            Tell(hurt?"Reboot complete   /   3 seconds protected":"Pilot down   /   Target rebooting");
        }
    }
}

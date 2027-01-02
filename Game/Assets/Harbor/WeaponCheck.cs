using System;
using UnityEngine;
using Unity.Netcode;
using Unity.Collections;
using UnityEngine.InputSystem;

namespace Titanium.Harbor
{
    internal static class WeaponCheck
    {
        internal static void Run(HarborWalk p,Action<bool,string> expect)
        {
            var old=GameKeys.Snapshot().Split(',');
            Array.Resize(ref old,23);
            old[0]=((int)Key.M).ToString();
            GameKeys.Restore(string.Join(",",old));
            expect(GameKeys.Get(Key.W)==Key.M && GameKeys.Get(Key.M)!=Key.M,"retain pre-combat bindings");
            GameKeys.Reset();
            var rig=p.Rig;
            rig.Outfit.Toggle();
            var weapons=p.Weapons;
            Vector3 point=p.transform.position+new Vector3(2,1.5f,55);
            void Advance(byte fire,int steps)
            {
                for(int i=0;i<steps;i++)
                {
                    rig.Animate(Vector3.zero,true,0,.02f,0,0,0);
                    weapons.Step(fire,point,.02f,true);
                }
            }
            Advance(1,11);
            expect(rig.PalmMask==1,"left palm");
            Advance(2,15);
            expect(rig.PalmMask==2,"right palm");
            Advance(3,12);
            expect(rig.PalmMask==3,"dual palm");
            for(int i=0;i<2;i++)
            {
                var hand=rig.Bones[8+i*8];
                var dir=hand.TransformDirection(FlightPose.PalmNormal(2*i-1));
                expect(Vector3.Dot(dir,(point-hand.position).normalized)>.99f,"aim palm "+i);
            }
            var pose=new PilotFrame(p,7);
            using var writer=new FastBufferWriter(256,Allocator.Temp);
            writer.WriteNetworkSerializable(pose);
            using var reader=new FastBufferReader(writer,Allocator.Temp);
            reader.ReadNetworkSerializable(out PilotFrame copy);
            expect(copy.Valid && copy.Fire==3 && copy.Aim==pose.Aim,"combat frame");
            copy.Aim.x=float.NaN;
            expect(!copy.Valid,"invalid aim rejected");
            Advance(4,15);Advance(0,1);
            expect(weapons.Charge==0 && weapons.Cooldown==0,"abort charge");
            Advance(4,44);
            expect(weapons.FiringCore && weapons.Cooldown>2,"charged burst");
            Advance(4,30);
            expect(!weapons.FiringCore && weapons.Charge==0,"cannon cooldown");
            Advance(8,119);
            int shots=weapons.Shots;
            Advance(8,10);
            expect(shots>20 && weapons.Shots==shots,"microgun heat lock");
            Advance(0,88);
            expect(weapons.Heat==0,"cooling");
            Advance(16,1);
            expect(weapons.Launched && weapons.Reload>2,"missile launched");
            Advance(0,118);
            expect(!weapons.Launched,"missile expired");
            weapons.Step(3,point,.01f,false);
            expect(!weapons.Shooting && weapons.Fire==0 && !p.Crew.Pvp,"cancel attacks");
            weapons.Reset();
            rig.Outfit.Toggle();
            p.Restart(false);
        }
    }
}

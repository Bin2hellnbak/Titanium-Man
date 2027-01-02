using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Titanium.Harbor
{
    // The default physical key doubles as a stable action identifier. All
    // assignments are stored together so a failed load cannot shadow an action.
    internal static class GameKeys
    {
        internal static readonly Key[] Defaults={
            Key.W,Key.S,Key.A,Key.D,Key.LeftShift,Key.Space,Key.LeftCtrl,
            Key.E,Key.Q,Key.B,Key.I,Key.V,Key.R,Key.F1,
            Key.F,Key.H,Key.F2,Key.C,Key.G,Key.J,Key.K,Key.Z,Key.L,
            Key.U,Key.O,Key.X,Key.N,Key.M
        };
        internal static readonly string[] Names={
            "Move forward","Move back","Move left","Move right","Run / boost","Jump / rise / skip","Descend",
            "Interact / rotate right","Recall / rotate left","Blueprints","Inventory","Change view","Reset position","Field hints",
            "Flight","Faceplate","Suit HUD","Shell colour","Trim colour","Type to Jarvis","Talk to Jarvis","Proximity chat","Helmet call / solo test",
            "Left repulsor","Right repulsor","Chest cannon","Microguns","Missile"
        };
        const string Slot="Arc.keyboard.1";
        static readonly Key[] map=new Key[512];
        static bool persist;
        static readonly System.Collections.Generic.Dictionary<string,string> prompts=new();
        internal static string Prompt(string hint)
        {
            if(prompts.TryGetValue(hint,out var ready))return ready;
            // Only substitute whole tokens in keyboard hints, never controller labels.
            string[] tokens=hint.Split(' ');
            for(int i=0;i<tokens.Length;i++)
            {
                if(tokens[i]=="WASD"){tokens[i]=Movement;continue;}
                if(tokens[i].Length==0)continue;
                foreach(var key in Defaults)
                    if(tokens[i]==Label(key)){tokens[i]=Name(key);break;}
            }
            return prompts[hint]=string.Join(" ",tokens);
        }
        internal static void Load(bool testing)
        {
            persist=!testing;
            Restore(persist?PlayerPrefs.GetString(Slot,""):"");
        }
        internal static string Snapshot()=>string.Join(",",Array.ConvertAll(Defaults,k=>(int)map[(int)k]));
        internal static void Restore(string text)
        {
            prompts.Clear();
            foreach(var k in Defaults)map[(int)k]=k;
            if(string.IsNullOrEmpty(text))return;
            var split=text.Split(',');
            if(split.Length!=Defaults.Length && split.Length!=23 && split.Length!=22)return;
            var seen=new System.Collections.Generic.HashSet<Key>();
            var read=new Key[split.Length];
            for(int i=0;i<split.Length;i++)
            {
                if(!int.TryParse(split[i],out int key) || !Allowed((Key)key) || !seen.Add((Key)key))return;
                read[i]=(Key)key;
            }
            // Keep every existing assignment, even if an old profile uses a new default.
            for(int i=read.Length;i<Defaults.Length;i++)
            {
                if(seen.Add(Defaults[i]))continue;
                for(Key k=Key.A;k<=Key.F10;k++)
                    if(Allowed(k) && Array.IndexOf(Defaults,k)<0 && seen.Add(k)){map[(int)Defaults[i]]=k;break;}
            }
            for(int i=0;i<read.Length;i++)map[(int)Defaults[i]]=read[i];
        }
        static bool Allowed(Key k)=> k>=Key.A && k<=Key.Z && k!=Key.T ||
            k>=Key.F1 && k<=Key.F10 || k is Key.LeftCtrl or Key.LeftShift or Key.Space or Key.LeftAlt ||
            k>=Key.Digit1 && k<=Key.Digit0 && k!=Key.Digit2;
        internal static string Label(Key k)=>k switch{
            Key.LeftShift=>"Shift", Key.LeftCtrl=>"Ctrl", Key.LeftAlt=>"Alt",
            _=>k.ToString().Replace("Digit","")
        };
        internal static Key Get(Key k)=>map[(int)k];
        internal static string Name(Key k)=>Label(Get(k));
        internal static string Movement=>Name(Key.W)+Name(Key.A)+Name(Key.S)+Name(Key.D);
        internal static bool Tap(Keyboard kb,Key k)=>kb!=null && kb[Get(k)].wasPressedThisFrame;
        internal static bool Held(Keyboard kb,Key k)=>kb!=null && (kb[Get(k)].isPressed ||
            Get(k)==Key.LeftShift && kb.rightShiftKey.isPressed);
        static void Save()
        {
            if(!persist)return;
            PlayerPrefs.SetString(Slot,Snapshot());PlayerPrefs.Save();
        }
        internal static void Reset(){Restore("");Save();}
        internal static string Assign(int index,Key key)
        {
            if(!Allowed(key))return "Reserved key. Try a letter, Space, Shift, Ctrl or F1–F10.";
            for(int i=0;i<Defaults.Length;i++)
                if(index!=i && Get(Defaults[i])==key)return Label(key)+" is already used for "+Names[i].ToLowerInvariant()+".";
            prompts.Clear();
            map[(int)Defaults[index]]=key;Save();return null;
        }
    }
}

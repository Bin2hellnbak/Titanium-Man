using UnityEngine;
using UnityEngine.InputSystem;

namespace Titanium.Harbor
{
    [DefaultExecutionOrder(100)] // Submit the visor after the camera has followed the head.
    public sealed class HarborMenu : MonoBehaviour
    {
        public int Selection { get; set; }
        HarborWalk player;
        internal readonly VisorDisplay Helmet = new();

        string district;
        float arrive;
        internal static string District(Vector3 position)
        {
            var at=position-HighPass.Origin;
            if(position.z>=-116) return "The City";
            if(HighPass.Inside(at))
                return "The Cave";
            return at.x>238 && at.y>58 ? "The Highlands":"The Desert";
        }
        void LateUpdate()
        {
            if(player.Title.Visible) district=null;
            else if(!player.Paused)
            {
                var location=District(player.transform.position);
                if(location!=district) { district=location; arrive=Time.unscaledTime; }
            }
            var visor=player.Rig.Visor;
            Helmet.Advance(player.Rig.Outfit.Equipped,player.FirstPerson,player.Title.Visible,
                player.Paused,visor.Open,visor.Travel,Time.deltaTime,player.Flying);
            if (!player.Testing) Helmet.Pose(player);
        }

        readonly HealthHeart heart=new();
        readonly SuitPanel panel=new();

        void OnDestroy()
        {
            Helmet.Release();
            heart.Release();
            panel.Release();
        }
        GUIStyle label;
        float helpUntil, nextNavigation, finishUntil;
        float manualUntil;
        public void ShowFinish(bool manual=false)
        {
            finishUntil=Time.unscaledTime+3;
            if (manual) manualUntil=finishUntil;
        }
        readonly Color ink = new(.032f,.062f,.078f,.89f);
        readonly Color amber = new(1,.735f,.22f,1);

        void Awake() { player = GetComponent<HarborWalk>(); Hints(); }
        public void Hints(bool manual=false)
        {
            helpUntil=Time.unscaledTime+10;
            if (manual) manualUntil=helpUntil;
        }

        int Count => player.Notice == null ? 5 : 6;

        public void Navigate(Keyboard keys, Gamepad pad)
        {
            if (pad?.buttonEast.wasPressedThisFrame==true) {player.Pause(false);return;}
            float stick=pad?.leftStick.ReadValue().y??0;
            int step=0;
            if (pad?.dpad.down.wasPressedThisFrame==true || keys?.downArrowKey.wasPressedThisFrame==true ||
                (stick<-.6f && Time.unscaledTime>nextNavigation)) step=1;
            if (pad?.dpad.up.wasPressedThisFrame==true || keys?.upArrowKey.wasPressedThisFrame==true ||
                (stick>.6f && Time.unscaledTime>nextNavigation)) step=-1;
            if (step!=0)
            {
                nextNavigation=Time.unscaledTime+.22f;
                Selection=(Selection+step+Count)%Count;
            }
            if (keys?.enterKey.wasPressedThisFrame==true || pad?.buttonSouth.wasPressedThisFrame==true)
                Activate(Selection);
        }

        void Activate(int choice)
        {
            if (choice==0) player.Pause(false);
            if (choice==1) player.Respawn();
            if (choice==2) player.Title.Show();
            if (choice==3) player.Settings.Open();
            if (choice==4 && player.Updater?.Busy!=true) Application.Quit();
            if (choice==5) player.Updater.Install();
        }

        void Fill(Rect r,Color tint)
        {
            GUI.color=tint;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }

        void Type(Rect r,string text,int size,Color tint,bool bold=false)
        {
            label.fontSize=size;
            label.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            label.normal.textColor=tint;
            GUI.Label(r,text,label);
        }

        void Methods(float w,float h,bool pad)
        {
            float x=(w-1280)*.5f+50,y=(h-368)*.5f;
            ArcMenu.Background(w,h);
            ArcMenu.Armour(new Vector2(w*.5f+278,h*.5f),525);
            Type(new(x+30,y+17,360,26),"IRON LEGACY     /     MK3",15,ArcMenu.Cyan,true);
            Type(new(x+30,y+43,400,46),"Choose a fitting",32,Color.white,true);
            if(ArcMenu.Button(new Rect(x+404,y+23,154,39),"Back",ArcMenu.Icon.Back,false,14))
            {
                player.Choose(-1);
                return;
            }
            Type(new(x+30,y+119,480,60),"Your MK3 will fly to your location.",19,Color.white);
            if(ArcMenu.Button(new Rect(x+30,y+197,490,55),"Call owned MK3",ArcMenu.Icon.Call,true))
                player.Choose(1);
            Type(new(x+32,y+292,530,34),pad?"A   Confirm          B   Back":
                GameKeys.Prompt("Enter   Confirm          Q   Back"),15,ArcMenu.Cyan,true);
        }

        void Combat(float w,float h)
        {
            var gun=player.Weapons;
            float x=w*.5f,y=h*.5f;
            var crew=player.Crew;
            bool hit=crew.Hit>Time.unscaledTime;
            var cyan=ArcMenu.Cyan;
            var danger=new Color(1,.32f,.12f);
            if(crew.Pvp)
            {
                Fill(new(x-108,84,216,27),ink);
                Fill(new(x-108,84,3,27),crew.Hurt>Time.unscaledTime?Color.white:danger);
                Type(new(x-94,84,208,27),"PVP    "+crew.Shield+"   /   "+(crew.HasPeer?"RIVAL   "+crew.Rival:"WAITING"),15,amber,true);
                Fill(new(x-108,111,216*crew.Shield/100f,3),cyan);
            }
            if(!player.Rig.Outfit.Equipped)return;
            var tint=hit?Color.white:gun.Locked?danger:cyan;
            float gap=gun.Locked?12:8;
            for(int i=-1;i<=1;i+=2)
            {
                Fill(new(x+gap*i-3,y-1,6,2),tint);
                Fill(new(x-1,y+gap*i-3,2,6),tint);
            }
            Fill(new(x-1,y-1,2,2),Color.white);
            if(gun.Locked)Type(new(x+21,y-12,104,24),"LOCK",13,danger,true);
            if(gun.Charge>0 || gun.Cooldown>0 || gun.Heat>0 || gun.Reload>0)
            {
                Meter(-1,gun.Charge>0?gun.Charge:1-gun.Cooldown/2.9f,cyan);
                Meter(0,1-gun.Heat,amber);
                Meter(1,1-gun.Reload/2.45f,danger);
                void Meter(int column,float amount,Color c)
                {
                    float at=x-17+column*39;
                    Fill(new(at,y+29,34,4),ink);
                    Fill(new(at,y+29,34*amount,3),c);
                }
            }
            if(Time.unscaledTime<manualUntil)
            {
                Fill(new(x-345,h-198,690,36),ink);
                Type(new(x-329,h-198,668,36),GameKeys.Prompt("Mouse   Palms      Hold X   Cannon      N   Microguns      M   Missile      Esc   PvP settings"),15,cyan,true);
            }
        }

        void OnGUI()
        {
            if (player.Testing || player.Assistant.Typing) return;
            label ??= new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleLeft };
            if(!player.Paused && !player.Title.Visible && player.Crew.Voice.Label is string mic)
            {
                var prior=GUI.matrix;
                float ratio=Mathf.Min(Screen.width/1280f,Screen.height/720f);
                GUI.matrix=Matrix4x4.Scale(new Vector3(ratio,ratio,1));
                Fill(new(34,94,207,34),ink);
                Type(new(47,94,191,34),mic,15,amber,true);
                GUI.matrix=prior;
            }
            bool visorOnly=false;
            if (!player.Fitting && Helmet.Visible && !player.Paused && !player.Title.Visible)
            {
                Helmet.Draw(player,panel);
                player.Crew.Call.Draw();
                visorOnly=player.Crew.Notice==null && ((Helmet.Powered && Helmet.Clock < VisorDisplay.Duration) || Time.unscaledTime >= manualUntil);
            }
            else if(!player.Paused && !player.Title.Visible) player.Crew.Call.Draw();
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float h=Screen.height/scale,w=Screen.width/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            bool pad=player.UsingPad;
            if (player.Settings.Visible)
            {
                player.Settings.Draw(w,h);
                GUI.matrix=Matrix4x4.identity;
                return;
            }
            if (player.Title.Visible)
            {
                player.Title.Draw(w,h);
                GUI.matrix=Matrix4x4.identity;
                return;
            }
            if (player.Choosing)
            {
                Methods(w,h,pad);
                GUI.matrix=Matrix4x4.identity;
                return;
            }
            if(!player.Paused && player.Crew.Notice is string message)
            {
                Fill(new(w*.5f-232,32,464,44),ink);
                Type(new(w*.5f-214,32,436,44),message,17,amber,true);
            }
            if(player.Workshop.Browsing)
            {
                player.Workshop.Draw(w,h);
                GUI.matrix=Matrix4x4.identity;
                return;
            }
            if(!player.Paused && !player.Fitting)
                player.Workshop.Draw(w,h);
            if(!player.Paused && !player.Fitting && !player.Workshop.Placing)Combat(w,h);
            if(visorOnly || player.Workshop.Placing) { GUI.matrix=Matrix4x4.identity; return; }
            if (player.Paused)
            {
                ArcMenu.Background(w,h);
                float origin=(w-1280)/2, top=(h-720)/2;
                var prior=GUI.matrix;
                GUI.matrix=prior*Matrix4x4.Translate(new Vector3(origin,top,0));
                Type(new(66,42,780,30),player.Crew.Active ? player.Crew.Status : "I R O N    L E G A C Y      /      W O R L D",15,ArcMenu.Cyan,true);
                Type(new(65,98,390,66),District(player.transform.position),50,Color.white,true);
                Type(new(67,156,670,32),"PAUSED     /     "+player.BuildId,15,Color.white);
                for(int i=0;i<Count;i++)
                {
                    var r=new Rect(66,211+i*56,487,48);
                    if (r.Contains(Event.current.mousePosition) && Event.current.type==EventType.MouseMove) Selection=i;
                    bool on=i==Selection;
                    string text=i switch{0=>"Resume",1=>"Restart at checkpoint",2=>player.Crew.Active?(player.Crew.Hosting?"End game & return to menu":"Leave game & return to menu"):"Main menu",3=>"Settings",4=>"Quit game",_=>player.Updater.Busy?"Updating…":"Update & restart"};
                    var icon=i switch{0=>ArcMenu.Icon.Play,1=>ArcMenu.Icon.Location,
                        2=>ArcMenu.Icon.Back,3=>ArcMenu.Icon.Settings,4=>ArcMenu.Icon.Power,_=>ArcMenu.Icon.Update};
                    if(ArcMenu.Button(r,text,icon,on,17)) Activate(i);
                }
                player.Workshop.Summary(691,201);
                if (!pad) Type(new(68,609,390,27),"F11    Toggle fullscreen",15,ArcMenu.Cyan);
                Type(new(68,643,620,30),pad?"D-pad   Select       A   Confirm       B   Back":"↑ ↓   Select      Enter   Confirm      Esc   Back",15,Color.white);
                GUI.matrix=prior;
            }
            else if (player.Fitting || player.Gantry.Blocked)
            {
                var bay=player.Gantry;
                var air=player.Delivery;
                float x=(w-516)*.5f;
                Fill(new(x,h-82,516,48),ink);
                Fill(new(x,h-36,516*(air.Active?air.Progress:bay.Progress),3),amber);
                if (bay.Blocked) Type(new(x+20,h-82,490,48),"Approach your gantry or press "+(pad?"LB":GameKeys.Prompt("Q"))+" to call the armour.",17,amber,true);
                else
                {
                    Type(new(x+18,h-82,276,48),"IRON LEGACY   /   "+(air.Active?air.Label:bay.Label),16,amber,true);
                    string hint=air.Active || bay.OnPad?(pad?"A   Skip       ":"Space   Skip       "):"";
                    Type(new(x+294,h-82,222,48),hint+(player.Rig.Outfit.Equipped?"":pad?"X   Cancel":"E   Cancel"),16,Color.white);
                }
                GUI.matrix=Matrix4x4.identity;
                return;
            }
            else if(district!=null && Time.unscaledTime-arrive<3.6f)
            {
                float t=Time.unscaledTime-arrive;
                float fade=Mathf.SmoothStep(0,1,Mathf.Min(t/.28f,(3.6f-t)/.63f));
                var anchor=label.alignment;
                label.alignment=TextAnchor.MiddleCenter;
                Type(new(0,33,w,42),district,24,new Color(.01f,.06f,.12f,.84f*fade),true);
                Type(new(0,31,w,42),district,24,ArcMenu.Cyan*new Color(1,1,1,fade),true);
                label.alignment=anchor;
            }
            if (!player.Paused && Time.unscaledTime<helpUntil)
            {
                float x=player.Rig.Outfit.Equipped ? 34 : 96;
                string text=pad?"LS  Move     RS  Look     RT / L3  Run     A  Jump     Y  View     Menu  Pause":
                    GameKeys.Prompt("WASD  Move    Mouse  Look    Shift  Run    Space  Jump    V  View    Esc  Pause");
                Fill(new(x,h-103,704,42),ink);
                Type(new(x+15,h-103,685,42),text,15,Color.white,true);
            }
            if (!player.Paused && Time.unscaledTime < Mathf.Max(helpUntil,finishUntil))
            {
                var suit = player.Rig.Outfit;
                string action = suit.Equipped ? (pad?"X":GameKeys.Prompt("E"))+"   Remove armour" : pad?"D-pad down   Blueprints":GameKeys.Prompt("B   Blueprints    I   Inventory    K   Jarvis");
                if (suit.Equipped) action += (pad?"      D-pad →   Shell   ":GameKeys.Prompt("      C   Shell   "))+Armour.Palette[suit.Shell].Name+
                    (pad?"      D-pad ←   Trim   ":GameKeys.Prompt("      G   Trim   "))+Armour.Palette[suit.Trim].Name;
                float y = Time.unscaledTime<helpUntil ? h-147 : h-103;
                if (suit.Equipped) action += pad?"      RB   Visor      B   Flight":GameKeys.Prompt("      H   Visor      F   Flight");
                if (suit.Equipped && player.FirstPerson) action += pad?"      D-pad ↓   HUD":GameKeys.Prompt("      F2   HUD");
                if(suit.Equipped) action+=pad?"     LB + ↑   Call":GameKeys.Prompt("     L   Call");
                float x=suit.Equipped ? 34 : 96;
                Fill(new(x,y,suit.Equipped?945:312,42),ink);
                Type(new(x+15,y,915,42),action,15,amber,true);
            }
            if (!player.Paused)
            {
                if(player.CanRepair)
                {
                    float mid=w*.5f-190,top=h-202;
                    Fill(new(mid,top,380,46),ink);
                    Type(new(mid+18,top,350,46),pad?"LB + X    Repair armour":GameKeys.Prompt("Shift + E    Repair armour"),18,amber,true);
                }
                if(player.Gantry.WithinReach)
                {
                    float mid=w*.5f-151;
                    float top=h-(Time.unscaledTime<Mathf.Max(helpUntil,finishUntil)?182:108);
                    Fill(new(mid,top,302,46),ink);
                    Fill(new(mid,top,4,46),amber);
                    string prompt=player.Crew.Busy ? "MK3    /    Gantry occupied" :
                        (pad?"X":GameKeys.Prompt("E"))+"     Use MK3 gantry";
                    Type(new(mid+20,top,280,46),prompt,18,amber,true);
                }
                if(!player.Rig.Outfit.Equipped) heart.Draw(new Rect(30,h-81,52,52),player.Health.Value);
            }
            if (player.Notice!=null)
            {
                Rect r=new(w-485,30,452,51);
                if (player.Paused)
                {
                    if (ArcMenu.Button(r,player.Notice,ArcMenu.Icon.Update,false,14)) player.Updater.Install();
                }
                else
                {
                    Fill(r,amber);
                    Type(new(r.x+14,r.y,428,51),player.Notice+"   (pause)",15,Color.black,true);
                }
            }
            GUI.matrix=Matrix4x4.identity;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace Titanium.Harbor
{
    internal sealed class SettingsMenu
    {
        readonly HarborWalk player;
        readonly DisplayOptions display;
        internal bool Visible {get;private set;}
        internal bool Capturing=>capture>=0;
        internal int Tab {get;private set;}
        internal int Selection {get;private set;}
        int capture=-1,group,drag=-1;
        float nextStick;
        Vector2 pointer;
        string warning;
        GUIStyle label;
        static readonly Color Cyan=ArcMenu.Cyan;
        static readonly Color Soft=new Color32(177,206,219,255);
        static readonly Color Gold=new Color32(255,191,96,255);
        static readonly string[] Titles={"Display","Audio","Key bindings","Jarvis","Combat"};
        static readonly string[] Groups={"Movement","Interaction","Suit & voice"};
        static readonly string[][] Rows={
            new[]{"Window mode","Resolution","VSync","Game updates","Motion blur","Volumetric fog"},
            new[]{"Music","Sound effects","Your mic","Hear friend","Hear myself"},
            null,
            new[]{"Listen for commands","Fish Audio","Test voice","Local AI"},
            new[]{"Player vs player","Left repulsor","Right repulsor","Chest cannon","Microguns","Missile"}
        };
        static readonly ArcMenu.Icon[] Icons={ArcMenu.Icon.Camera,ArcMenu.Icon.Crew,ArcMenu.Icon.Controls,ArcMenu.Icon.Call,ArcMenu.Icon.Power};
        int Count=>Tab==2?(group==2?8:7):Rows[Tab].Length;
        int Last=>Count+(Tab==2?2:0);

        internal SettingsMenu(HarborWalk player,DisplayOptions display)
        {
            this.player=player;
            this.display=display;
        }
        internal void Open()
        {
            Visible=true;
            pointer=Mouse.current?.position.ReadValue()??Vector2.zero;
            nextStick=Time.unscaledTime+.22f;
            Page(0);
        }
        void Page(int page)
        {
            if(Tab==3)player.Assistant.EndPreview();
            Tab=(page+Titles.Length)%Titles.Length;
            group=Selection=0;
            capture=drag=-1;
            warning=null;
        }
        void Back()
        {
            if(Capturing){capture=-1;warning=null;return;}
            if(Tab==3)player.Assistant.EndPreview();
            GameMix.Save();
            drag=-1;
            Visible=false;
        }
        void Change(int row,int direction,bool confirm=false)
        {
            if(row==Last){if(confirm)Back();return;}
            var voice=player.Crew.Voice;
            if(Tab==0)
            {
                if(row==0)display.ToggleWindow();
                if(row==1)display.Cycle(direction);
                if(row==2)display.ToggleSync();
                if(row==4 || row==5)player.Lighting.Toggle(row==4);
                if(row==3 && confirm && player.Updater!=null && !player.Updater.Busy && !player.Updater.Checking)
                {
                    if(player.Notice!=null)player.Updater.Install();else player.Updater.Retry();
                }
            }
            else if(Tab==1)
            {
                if(row<=1) GameMix.Adjust(row==0,(row==0?GameMix.Music:GameMix.Effects)+direction*.05f);
                if(row==2)voice.Change(direction);
                if(row==3)voice.ToggleHear();
                if(row==4)voice.ToggleSelf();
            }
            else if(Tab==2)
            {
                warning=null;
                if(row==Count) { group=(group+direction+3)%3; Selection=Count; }
                else if(row==Count+1 && confirm) { GameKeys.Reset();warning="Default keys restored."; }
                else if(confirm && row<Count) capture=group*7+row;
            }
            else if(Tab==4)
            {
                warning=null;
                if(row==0 && confirm)player.Crew.SwitchPvp();
                if(row>0 && confirm)capture=GameKeys.Defaults.Length-6+row;
            }
            else if(row<2 || confirm)player.Assistant.SetOption(row,direction);
        }

        internal void Navigate(Keyboard keys,Gamepad pad)
        {
            if(keys?.escapeKey.wasPressedThisFrame==true || pad?.buttonEast.wasPressedThisFrame==true ||
                pad?.startButton.wasPressedThisFrame==true){Back();return;}
            if(Capturing)
            {
                if(keys!=null)foreach(var control in keys.allKeys)
                    if(control.wasPressedThisFrame)
                    {
                        warning=GameKeys.Assign(capture,control.keyCode);
                        if(warning==null)capture=-1;
                        break;
                    }
                return;
            }
            if(pad?.leftShoulder.wasPressedThisFrame==true){Page(Tab-1);return;}
            if(keys?.tabKey.wasPressedThisFrame==true || pad?.rightShoulder.wasPressedThisFrame==true)
            { Page(Tab+(keys?.shiftKey.isPressed==true?-1:1));return; }
            var stick=pad?.leftStick.ReadValue()??Vector2.zero;
            bool repeat=Time.unscaledTime>=nextStick;
            int step=0,adjust=0;
            if(keys?.downArrowKey.wasPressedThisFrame==true || keys?.sKey.wasPressedThisFrame==true ||
                pad?.dpad.down.wasPressedThisFrame==true || repeat && stick.y<-.65f)step=1;
            if(keys?.upArrowKey.wasPressedThisFrame==true || keys?.wKey.wasPressedThisFrame==true ||
                pad?.dpad.up.wasPressedThisFrame==true || repeat && stick.y>.65f)step=-1;
            if(keys?.rightArrowKey.wasPressedThisFrame==true || keys?.dKey.wasPressedThisFrame==true ||
                pad?.dpad.right.wasPressedThisFrame==true || repeat && stick.x>.65f)adjust=1;
            if(keys?.leftArrowKey.wasPressedThisFrame==true || keys?.aKey.wasPressedThisFrame==true ||
                pad?.dpad.left.wasPressedThisFrame==true || repeat && stick.x<-.65f)adjust=-1;
            if(step!=0 || adjust!=0)nextStick=Time.unscaledTime+.21f;
            if(step!=0)Selection=(Selection+step+Last+1)%(Last+1);
            else if(keys?.enterKey.wasPressedThisFrame==true || pad?.buttonSouth.wasPressedThisFrame==true)Change(Selection,1,true);
            else if(adjust!=0)
            {
                if(Tab==2 && Selection<Count){int item=Selection;Change(Count,adjust);Selection=Mathf.Min(item,Count-1);}
                else Change(Selection,adjust);
            }
        }

        static void Fill(Rect r,Color c)
        {
            var original=GUI.color;GUI.color=c;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=original;
        }
        void Text(Rect r,string value,int size,Color color,bool bold=false,bool center=false)
        {
            label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            label.fontSize=size;
            label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.normal.textColor=color;
            GUI.Label(r,value??"",label);
        }
        string Value(int i)
        {
            if(Tab==0)return i switch {
                0=>display.Fullscreen?"Fullscreen":"Windowed",1=>display.Resolution,2=>display.Sync?"On":"Off",
                4=>player.Lighting.Motion?"On":"Off",5=>player.Lighting.Fog?"On":"Off",
                _=>player.Updater?.Busy==true?"Updating…":player.Updater?.Checking==true?"Checking…":
                    player.Notice==null?"Check for updates":"Update & restart"};
            var voice=player.Crew.Voice;
            if(Tab==1)return i==2?voice.Choice:(i==3?voice.Hear:voice.HearSelf)?"On":"Off";
            if(Tab==2)return Capturing && Selection==i?"Press a key…":GameKeys.Name(GameKeys.Defaults[group*7+i]);
            if(Tab==4)
            {
                if(i==0)return player.Crew.Pvp?"On":"Off";
                if(Capturing && Selection==i)return "Press a key…";
                return (i==1?"Left mouse   /   ":i==2?"Right mouse   /   ":"")+GameKeys.Name(GameKeys.Defaults[GameKeys.Defaults.Length-6+i]);
            }
            return player.Assistant.Setting(i);
        }
        string Hint()
        {
            if(Tab==0)return Selection switch {
                0=>"F11 switches between fullscreen and windowed play.",
                1=>"Auto follows your monitor. Windowed mode leaves space for the taskbar.",
                2=>"Match the refresh rate of your display to reduce screen tearing.",
                4=>"Add a short camera blur to fast movement and turns.",
                5=>"Light shafts and low coastal mist. Switch off for a lighter GPU load.",
                _=>player.Notice??player.Updater?.Status??"Check for a newer Windows version."};
            if(Tab==1)return player.Crew.Voice.SaveFailed?"Microphone choices could not be saved.":Selection switch{
                0=>"Adjust the main menu soundtrack and gantry music.",
                1=>"Adjust the world, suit motors and jets without changing speech.",
                4=>"Use headphones to prevent feedback when listening to your own voice.",
                _=>"Voice is local in solo play and shared with nearby players in multiplayer."};
            if(Tab==2)return warning??(Capturing?"Press your new key or Esc to cancel.":"Choose an action to change its key. Left and right switch groups.");
            if(Tab==4)return warning??(Capturing?"Press your new key or Esc to cancel.":Selection switch {
                0=>player.Crew.Active && player.Crew.Hosting?"Host control. Turn on to allow damage between players in this session.":"Only the host can change PvP during a shared game.",
                1 or 2=>"Hold either palm or both together. Select to change the keyboard shortcut.",
                3=>"Hold to charge and fire. Release early to cancel.",
                4=>"Hold for alternating bursts. Let go to cool the barrels.",
                _=>"Aim at a pilot for a lock. Tap to launch. Select to change the key."});
            return player.Assistant.SettingHint(Mathf.Min(3,Selection));
        }
        void Slider(Rect row,int i,Color c)
        {
            Rect hit=new(row.x+319,row.y,318,row.height);
            var e=Event.current;
            if(e.type==EventType.MouseDown && e.button==0 && hit.Contains(e.mousePosition))drag=Selection=i;
            if(drag==i && (e.type==EventType.MouseDown || e.type==EventType.MouseDrag || e.type==EventType.MouseUp))
            {
                GameMix.Adjust(i==0,Mathf.Round(100*Mathf.InverseLerp(hit.x,hit.xMax,e.mousePosition.x))*.01f);
                if(e.type==EventType.MouseUp){drag=-1;GameMix.Save();}
                e.Use();
            }
            float v=i==0?GameMix.Music:GameMix.Effects;
            float y=row.center.y;
            Fill(new(hit.x,y-2,hit.width,4),new Color(.25f,.44f,.58f,.51f));
            Fill(new(hit.x,y-2,hit.width*v,4),Cyan);
            Fill(new(hit.x+hit.width*v-3,y-9,6,18),Color.white);
            Text(new(hit.xMax+15,row.y,84,row.height),Mathf.RoundToInt(v*100)+"%",18,c,true,true);
        }

        internal void Draw(float w,float h)
        {
            label??=new GUIStyle(GUI.skin.label){padding=new RectOffset(),wordWrap=false,richText=false};
            float x=(w-1280)*.5f+66,y=(h-720)*.5f;
            float a=x+339;
            var mouse=Mouse.current?.position.ReadValue()??Vector2.zero;
            bool moved=(mouse-pointer).sqrMagnitude>1;
            pointer=mouse;
            if(Mouse.current?.leftButton.isPressed!=true && Event.current.type!=EventType.MouseUp)drag=-1;
            ArcMenu.Background(w,h);
            Text(new(x,y+43,600,26),"I R O N    L E G A C Y     /     S Y S T E M",14,Cyan,true);
            Text(new(x-2,y+85,310,58),"Settings",44,Color.white,true);
            int open=-1,click=-1,direction=1;
            for(int i=0;i<Titles.Length;i++)
            {
                Rect tab=new(x,y+188+i*70,287,56);
                if(ArcMenu.Button(tab,Titles[i],Icons[i],i==Tab,18))open=i;
                if(i==Tab)Fill(new(tab.xMax+9,tab.y+10,3,36),Gold);
            }
            if(ArcMenu.Button(new(x,y+555,211,48),Capturing?"Cancel":"Back",ArcMenu.Icon.Back,Selection==Last,17))click=Last;
            Fill(new(a-25,y+75,839,532),new Color(.012f,.052f,.079f,.90f));
            Fill(new(a-25,y+75,839,2),new Color(.26f,.77f,.93f,.57f));
            Fill(new(a-25,y+75,81,3),Cyan);
            Text(new(a+9,y+94,500,44),Titles[Tab],30,Color.white,true);
            Text(new(a+495,y+105,283,25),Tab==2?"KEYBOARD     /     "+Groups[group].ToUpperInvariant():"0"+(Tab+1)+"    /    05",14,Cyan,true,true);
            float rowH=Tab==2?39:55,step=Tab==2?44:67;
            for(int i=0;i<Count;i++)
            {
                float rowY=y+157+step*i;
                if(Tab==1 && i>=2)rowY+=34;
                if(Tab==1 && i==2)Text(new(a+8,rowY-34,736,25),"V O I C E    C H A T",13,Cyan,true);
                Rect row=new(a+7,rowY,770,rowH);
                if(moved && !Capturing && drag<0 && row.Contains(Event.current.mousePosition))Selection=i;
                bool selected=Selection==i;
                var ink=ArcMenu.Surface(row,selected,Tab==2?ArcMenu.Icon.Controls:Icons[Tab],true,-1,true);
                string name=Tab==2?GameKeys.Names[group*7+i]:Rows[Tab][i];
                Text(new(row.x+62,rowY,302,rowH),name,18,ink,true);
                if(Tab==1 && i<2){Slider(row,i,ink);continue;}
                bool arrows=Tab==0?i!=3:Tab==1 || Tab==3 && i==0;
                if(arrows)
                {
                    Text(new(row.x+370,rowY,58,rowH),"‹",28,ink,true,true);
                    Text(new(row.x+688,rowY,58,rowH),"›",28,ink,true,true);
                }
                Text(new(row.x+407,rowY,300,rowH),Value(i),17,selected && Capturing?Gold:ink,true,true);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none) && !Capturing)
                {
                    click=Selection=i;
                    if(arrows && Event.current.mousePosition.x-row.x is >350 and <440)direction=-1;
                }
            }
            if(Tab==2)
            {
                for(int i=0;i<3;i++)
                    if(ArcMenu.Button(new(a+7+182*i,y+519,177,36),Groups[i],ArcMenu.Icon.Controls,i==group || Selection==Count && i==group,14))
                    { open=4+i; }
                if(ArcMenu.Button(new(a+567,y+519,210,36),"Restore keys",ArcMenu.Icon.Back,Selection==Count+1,14))click=Count+1;
            }
            Text(new(a+15,y+562,766,34),Hint(),15,warning==null?Soft:Gold);
            Fill(new(x,y+634,1150,1),new Color(.36f,.79f,.92f,.37f));
            Text(new(x,y+647,1150,36),player.UsingPad?
                "LB / RB    Category          D-pad    Select / adjust          A    Confirm          B    Back":
                "Tab    Category          ↑ ↓    Select          ← →    Adjust          Enter    Confirm          Esc    Back",15,Soft);
            if(open>=0)
            {
                if(open<4)Page(open);
                else {group=open-4;capture=-1;Selection=0;warning=null;}
            }
            else if(click==Last)Back();
            else if(click>=0 && !Capturing)Change(click,direction,true);
        }
    }
}

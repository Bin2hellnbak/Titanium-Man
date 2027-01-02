using System;
using System.IO;
using Titanium.Trial;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Titanium.Harbor
{
    public sealed partial class HarborWalk : MonoBehaviour
    {
        public static readonly Vector3 Spawn = new(0, .06f, -19);
        public bool FirstPerson { get; private set; }
        public bool Paused { get; private set; }
        public float Yaw { get; private set; }
        public string BuildId { get; private set; }
        public CharacterController Body { get; private set; }
        public Camera View { get; private set; }
        public WalkerRig Rig { get; private set; }
        internal Workshop Workshop { get; private set; }
        internal SuitWeapons Weapons {get;private set;}
        internal CrewSession Crew { get; private set; }
        internal float Bank => flightBank;
        internal byte FootSignal { get; private set; }

        void Contact(int foot,float speed,bool landing)
        {
            // Repeat the last contact across packets. Low bits identify the
            // heel and touchdown, upper bits change even for the same foot.
            FootSignal=(byte)(((FootSignal+4)&252) | foot | (landing?2:0));
            sound?.Step(Rig.Heel(foot),Mathf.Clamp01(speed/5.65f),landing,Rig.Outfit.Equipped);
        }
        internal Mk3Gantry Gantry { get; private set; }
        internal Copilot Assistant { get; private set; }
        internal AirFit Delivery { get; private set; }
        internal bool Choosing { get; private set; }
        internal bool Fitting => Gantry.Active || Delivery.Active;
        internal HarborClock Clock { get; private set; }
        internal Transform Quay { get; private set; }
        internal FallSequence Falls { get; private set; }
        internal LandingHealth Health => Falls.Health;
        public bool UsingPad { get; private set; }
        public UpdateNotice Updater { get; private set; }
        public string Notice { get; private set; }
        public MainMenu Title { get; private set; }
        public bool Testing { get; private set; }

        TidalGarden seabed;
        AirRush rush;
        Vector3 velocity;
        internal DisplayOptions Display { get; private set; }
        internal WorldLight Lighting { get; private set; }
        internal SettingsMenu Settings { get; private set; }
        float pitch, vertical, grace, buffered, distance, bob;
        bool aimedPitch, guidedVertical;
        float arrestTime;
        bool arresting;
        float heading, turnRate;
        bool pivoting;
        bool flying;
        float flightBank;
        Vector3 flightVelocity;
        public bool Flying => flying;
        internal float MeasuredSpeed { get; private set; }
        public float Heading => heading;
        bool sprinting, focused = true, holdBoost;
        readonly LookCursor cursor=new();
        HarborMenu menu;
        internal bool DisplayLive=>menu.Helmet.Powered;
        internal float DisplayCharge=>menu.Helmet.Charge;
        HarborAudio sound;
        ThrusterAudio thrusters;
        const float Gravity = 18;
        // Drag and the hover brake ease this impulse out over ~0.55 s (one metre).
        const float LaunchSpeed = 4.1f;

        void Awake()
        {
            Testing = Array.Exists(Environment.GetCommandLineArgs(), s => s == "-tmSmoke");
            string file = Path.Combine(Application.dataPath, "..", "VERSION.txt");
            var version = File.Exists(file) ? File.ReadAllLines(file) : Array.Empty<string>();
            BuildId = version.Length > 0 ? version[0] : "development";
            if (Testing) Application.targetFrameRate = 120;
            GameKeys.Load(Testing);
            GameMix.Load(Testing);
            Display = new DisplayOptions(Testing);
            Settings = new SettingsMenu(this,Display);
            View = Camera.main;
            View.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.None;
            View.allowMSAA = true;
            if (!Testing && UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline)
                pipeline.msaaSampleCount = 4;
            View.nearClipPlane = .035f;
            View.farClipPlane = 1450;
            Quay=HarborMap.Create(out var clock);
            Clock=clock;
            Lighting=new WorldLight(this);
            seabed=new TidalGarden(Quay);
            _=new HighPass(Quay);
            gameObject.layer = 2;
            Body = gameObject.AddComponent<CharacterController>();
            Body.height = 1.91f;
            Body.radius = .32f;
            Body.center = Vector3.up * .965f;
            Body.skinWidth = .025f;
            Body.stepOffset = .28f;
            Body.slopeLimit = 48;
            Body.minMoveDistance = 0;
            Rig = new WalkerRig(transform, Testing);
            Falls = new FallSequence(this);
            menu = gameObject.AddComponent<HarborMenu>();
            Crew=new CrewSession(this);
            Weapons=new SuitWeapons(this,Rig,false);
            Title=new MainMenu(this,menu);
            Gantry=new Mk3Gantry(this);
            Workshop=new Workshop(this);
            Delivery=new AirFit(this);
            Assistant=gameObject.AddComponent<Copilot>();
            Assistant.Init(this);
            Restart(true);
            Title.Show();
            thrusters = gameObject.AddComponent<ThrusterAudio>();
            if (Testing) gameObject.AddComponent<HarborCheck>();
            else
            {
                rush=new AirRush(transform);
                sound = gameObject.AddComponent<HarborAudio>();
                gameObject.AddComponent<LimbDrives>();
                Updater = new UpdateNotice(message => Notice = message);
                Updater.Check(version);
            }
        }

        internal bool InPass => transform.position.z < -116;
        public void Respawn() => Restart(InPass);

        internal void Restart(bool pass)
        {
            Workshop?.Cancel();
            Weapons.Reset();
            Assistant.Guide.Clear();
            Choosing=false;
            Delivery?.Cancel();
            Gantry?.Cancel();
            thrusters?.Silence();
            Falls.Reset();
            Sinking=Swimming=Grazing=false;
            RideOffset=0;
            ContactType=0;
            scrapeTime=0;
            stroke=0;
            Body.enabled = false;
            MeasuredSpeed = 0;
            transform.position = Crew.Start + (pass ? HighPass.Start-Spawn : Vector3.zero);
            Body.enabled = true;
            velocity = Vector3.zero;
            flying = arresting = false;
            flightVelocity = Vector3.zero;
            flightBank = 0;
            vertical = grace = buffered = bob = heading = turnRate = 0;
            pivoting = false;
            sprinting = false;
            Yaw = 0;
            pitch = InPass ? 0 : 9;
            aimedPitch = false;
            distance = 3.65f;
            aimShoulder=0;
            Rig.Reset();
            Pause(false);
            PlaceView(.016f);
        }

        void OnApplicationFocus(bool value)
        {
            focused = value;
            if (!value && Body && !Testing && Title?.Visible!=true) Pause(true);
        }

        void OnApplicationQuit() => Crew?.Leave();

        void OnDestroy()
        {
            friction?.Release();
            Falls?.Wear.Release();
            rush?.Release();
            seabed?.Release();
            if(waterFilm) Destroy(waterFilm);
            weather.Release();
            windLens?.Release();
            Lighting?.Release();
            if(waterMesh) Destroy(waterMesh);
            Workshop?.Release();
            Crew?.Dispose();
            Weapons?.Release();
            Delivery?.Release();
            Gantry?.Release();
            HelmetAudio.Listen(false,false,1);
            Clock?.Release();
            Rig?.ReleaseThrust();
        }

        void OnDisable()
        {
            if (Testing) return;
            Assistant?.Suspend();
            Crew?.Voice.Stop();
            cursor.Sync(false);
        }

        public void Pause(bool value)
        {
            if (value) { Assistant?.Suspend(); Crew?.Voice.Stop(); }
            Paused = value;
            Gantry?.Pause(value);
            Delivery?.Pause(value);
            if (value) { Rig?.HideThrust(); buffered = 0; sprinting = false; menu.Selection = 0; }
            if (Testing) return;
            SyncCursor();
        }

        void SyncCursor()
        {
            cursor.Sync(LookCursor.Capture(focused && Application.isFocused,Paused,
                Workshop?.Browsing==true || Choosing || Title?.Visible==true || Settings?.Visible==true));
        }

        public void ToggleView()
        {
            FirstPerson = !FirstPerson;
            Rig.Show(!FirstPerson);
            distance = 3.65f;
            PlaceView(.016f);
        }

        public void ChangeOutfit()
        {
            if (Falls.Locked) return;
            Assistant.Guide.Cancel();
            sound?.StopServo();
            if (Delivery.Active) { Delivery.Cancel(); return; }
            if (Gantry.Active) { Gantry.Cancel(); return; }
            if (!Rig.Outfit.Equipped) { if(Gantry.WithinReach) Crew.Request(); return; }
            if(flying) {vertical=flightVelocity.y; Falls.CutThrust();}
            Rig.Outfit.Toggle();
            Rig.Surge.Reset();
            Rig.HideThrust();
            flying = false;
            flightVelocity = Vector3.zero;
            flightBank = 0;
            menu.ShowFinish();
        }

        internal void Choose(int method)
        {
            if(!Choosing) return;
            Choosing=false;
            Pause(false);
            if(method==1 && Workshop.OwnsSuit) Delivery.Begin();
        }

        bool FittingMenu(Keyboard keys,Gamepad pad)
        {
            bool call=GameKeys.Tap(keys,Key.Q)==true || pad?.leftShoulder.wasPressedThisFrame==true;
            if(!Choosing)
            {
                if(!Workshop.OwnsSuit || !call || Paused || Fitting || Falls.Locked ||
                    Rig.Outfit.Equipped || !Body.isGrounded) return false;
                Choosing=true;
                Pause(true);
                return true;
            }
            if(call || keys?.escapeKey.wasPressedThisFrame==true || pad?.buttonEast.wasPressedThisFrame==true ||
                pad?.startButton.wasPressedThisFrame==true) Choose(-1);
            else if(keys?.digit2Key.wasPressedThisFrame==true ||
                keys?.enterKey.wasPressedThisFrame==true || pad?.buttonSouth.wasPressedThisFrame==true) Choose(1);
            return true;
        }

        internal void BeginApproach()
        {
            velocity=Vector3.zero;
            vertical=turnRate=buffered=grace=bob=MeasuredSpeed=0;
            sprinting=pivoting=false;
        }

        internal void Approach(Vector3 requested,float dt)
        {
            float target=Mathf.Atan2(requested.x,requested.z)*Mathf.Rad2Deg;
            float old=heading;
            heading=Mathf.MoveTowardsAngle(heading,target,510*dt);
            Yaw=Mathf.MoveTowardsAngle(Yaw,target,145*dt);
            pitch=Mathf.MoveTowards(pitch,12,65*dt);
            float aim=Mathf.Clamp01(Vector3.Dot(Quaternion.Euler(0,heading,0)*Vector3.forward,requested.normalized));
            Vector3 before=transform.position;
            Body.Move((requested*Mathf.Max(.1f,aim)-Vector3.up*3)*dt);
            var motion=(transform.position-before)/dt;
            motion.y=0;
            MeasuredSpeed=motion.magnitude;
            Rig.Animate(motion,Body.isGrounded,0,dt,heading,Mathf.DeltaAngle(old,heading)/dt,0);
            if(Rig.Contact>=0) Contact(Rig.Contact,MeasuredSpeed,false);
        }

        internal void Align(float dt,float amount,bool skip)
        {
            MeasuredSpeed=0;
            var old=heading;
            float face=ServiceBay.Turn.eulerAngles.y+180;
            heading=skip?face:Mathf.MoveTowardsAngle(heading,face,355*dt);
            Rig.Animate(Vector3.zero,true,0,dt,heading,Mathf.DeltaAngle(old,heading)/dt,0);
            Rig.Brace(amount);
        }

        internal void EndApproach()
        {
            BeginApproach();
            Rig.Reset();
            Yaw=heading;
            aimedPitch=false;
            Rig.Animate(Vector3.zero,Body.isGrounded,0,0,heading,0,0);
            Rig.Show(!FirstPerson);
            RestoreView();
        }

        public void ToggleFlight()
        {
            if (Fitting || !Rig.Outfit.Equipped || Falls.Locked) return;
            flying = !flying;
            sprinting=false;
            holdBoost=flying && (GameKeys.Held(Keyboard.current,Key.LeftShift) ||
                Gamepad.current?.rightTrigger.isPressed==true);
            guidedVertical = false;
            Rig.Surge.Reset();
            if (flying)
            {
                flightVelocity = velocity;
                // Only a grounded start needs clearance. Re-engaging in the
                // air must never stack another boost on an existing hover.
                flightVelocity.y = Swimming || Sinking ? 8.5f : Body.isGrounded ? LaunchSpeed : Mathf.Min(0,vertical);
                Sinking=Swimming=false;
                arresting=flightVelocity.y<-.1f;
                arrestTime=0;
                vertical=0;
                grace = buffered = 0;
            }
            else
            {
                vertical = flightVelocity.y;
                Falls.CutThrust();
                arresting=false;
                flightVelocity = Vector3.zero;
                flightBank = 0;
            }
        }

        bool sealedForWater;
        float aimShoulder;
        bool CheckSeal()
        {
            var face=Rig.Visor;
            float line=face.Head.TransformPoint(0,.03f,.078f).y;
            sealedForWater=Rig.Outfit.Equipped && line<Sea+(sealedForWater?.075f:0);
            if(sealedForWater && face.Seal()) sound?.Servo(face);
            return sealedForWater;
        }

        public void ChangeVisor()
        {
            if (!CheckSeal() && Rig.Outfit.Equipped && Rig.Visor.Toggle()) sound?.Servo(Rig.Visor);
        }

        void Update()
        {
            Weapons.BeginInput();
            Crew.Tick();
            Falls.Wear.Save();
            Rig.Outfit.FinishCapture();
            Rig.Visor.Advance(Time.deltaTime);
            if (!Testing && !focused) return;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            var pad = Gamepad.current;
            float dt = Mathf.Clamp(Time.deltaTime, .0001f, .05f);
            Display.Refresh();
            if (!Settings.Capturing && kb?.f11Key.wasPressedThisFrame==true) Display.ToggleWindow();
            Vector2 left = pad?.leftStick.ReadValue() ?? Vector2.zero;
            Vector2 right = pad?.rightStick.ReadValue() ?? Vector2.zero;
            Vector2 delta = mouse?.delta.ReadValue() ?? Vector2.zero;
            if (pad != null && (pad.startButton.wasPressedThisFrame || pad.leftShoulder.wasPressedThisFrame || pad.buttonNorth.wasPressedThisFrame || pad.buttonSouth.wasPressedThisFrame ||
                pad.buttonWest.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame || pad.dpad.ReadValue().sqrMagnitude > .01f ||
                left.sqrMagnitude > .01f || right.sqrMagnitude > .01f)) UsingPad = true;
            if (kb?.anyKey.isPressed == true || delta.sqrMagnitude > 1) UsingPad = false;
            if (pad == null) { sprinting = false; UsingPad = false; }
            if (Settings.Visible) { Settings.Navigate(kb,pad); return; }
            if (Title.Visible) { Title.Navigate(kb,pad); return; }
            if (Assistant.InputBox(kb)) return;
            if (Workshop.Input(kb,pad,mouse,dt)) return;
            if (FittingMenu(kb,pad)) return;
            if (kb?.escapeKey.wasPressedThisFrame == true || pad?.startButton.wasPressedThisFrame == true)
            {
                Pause(!Paused);
                return;
            }
            var suit = Rig.Outfit;
            if(CanRepair && ((GameKeys.Tap(kb,Key.E)==true && GameKeys.Held(kb,Key.LeftShift)) ||
                (pad?.buttonWest.wasPressedThisFrame==true && pad.leftShoulder.isPressed)))
            {
                RepairSuit();
                return;
            }
            if ((GameKeys.Tap(kb,Key.E)==true && (Gantry.WithinReach || suit.Equipped || Fitting)) ||
                pad?.buttonWest.wasPressedThisFrame == true)
                ChangeOutfit();
            if (Fitting && !Paused)
            {
                if (GameKeys.Tap(kb,Key.R)==true || pad?.selectButton.wasPressedThisFrame==true)
                { Respawn(); return; }
                if(!Crew.Active || Crew.Hosting) Clock.Advance(dt);
                bool skip=GameKeys.Tap(kb,Key.Space)==true || pad?.buttonSouth.wasPressedThisFrame==true;
                if(Delivery.Active) Delivery.Step(dt,skip);
                else Gantry.Step(dt,skip);
                return;
            }
            if (suit.Equipped)
            {
                if (GameKeys.Tap(kb,Key.H) == true || pad?.rightShoulder.wasPressedThisFrame == true)
                    ChangeVisor();
                bool shell = GameKeys.Tap(kb,Key.C) == true || pad?.dpad.right.wasPressedThisFrame == true;
                bool trim = GameKeys.Tap(kb,Key.G) == true || pad?.dpad.left.wasPressedThisFrame == true;
                if (shell || trim)
                {
                    suit.Paint(suit.Shell + (shell ? 1 : 0), suit.Trim + (trim ? 1 : 0));
                    menu.ShowFinish(true);
                }
            }
            if (Paused) { menu.Navigate(kb, pad); return; }
            if(!Crew.Active || Crew.Hosting) Clock.Advance(dt);
            if (FirstPerson && suit.Equipped && !Rig.Visor.Open &&
                (GameKeys.Tap(kb,Key.F2) == true || pad?.dpad.down.wasPressedThisFrame == true && !pad.leftShoulder.isPressed))
                menu.Helmet.Toggle();
            bool linkKey=suit.Equipped && pad?.leftShoulder.isPressed==true;
            if (GameKeys.Tap(kb,Key.L) || linkKey && pad.dpad.up.wasPressedThisFrame) Crew.Call.Press();
            if (kb?.backspaceKey.wasPressedThisFrame==true || linkKey && pad.dpad.down.wasPressedThisFrame) Crew.Call.Decline();
            if (GameKeys.Tap(kb,Key.V) == true || pad?.buttonNorth.wasPressedThisFrame == true) ToggleView();
            if (GameKeys.Tap(kb,Key.F) == true || pad?.buttonEast.wasPressedThisFrame == true) { Assistant.Guide.Cancel(); ToggleFlight(); }
            if (GameKeys.Tap(kb,Key.R) == true || pad?.selectButton.wasPressedThisFrame == true)
            { Respawn(); return; }
            if (GameKeys.Tap(kb,Key.F1) == true || !linkKey && pad?.dpad.up.wasPressedThisFrame == true) menu.Hints(true);
            Vector2 keys = Vector2.zero;
            if (kb != null)
            {
                if (GameKeys.Held(kb,Key.W) || kb.upArrowKey.isPressed) keys.y++;
                if (GameKeys.Held(kb,Key.S) || kb.downArrowKey.isPressed) keys.y--;
                if (GameKeys.Held(kb,Key.A) || kb.leftArrowKey.isPressed) keys.x--;
                if (GameKeys.Held(kb,Key.D) || kb.rightArrowKey.isPressed) keys.x++;
            }
            // Input System stick controls have a radial dead zone. Mouse deltas are per frame.
            if (left.magnitude < .08f) { left = Vector2.zero; sprinting = false; }
            if (pad?.leftStickButton.wasPressedThisFrame == true && left != Vector2.zero) sprinting = !sprinting;
            Vector2 look = delta * .096f + right * right.magnitude * (165 * dt);
            Look(look);
            bool held=GameKeys.Held(kb,Key.LeftShift) || pad?.rightTrigger.isPressed==true;
            if(!held || !flying)holdBoost=false;
            bool fast=sprinting || (held && !holdBoost);
            bool jump = GameKeys.Tap(kb,Key.Space) == true || pad?.buttonSouth.wasPressedThisFrame == true;
            bool thrust = GameKeys.Held(kb,Key.Space) == true || pad?.buttonSouth.isPressed == true;
            bool descend = GameKeys.Held(kb,Key.LeftCtrl) == true || pad?.leftTrigger.isPressed == true;
            if(keys!=Vector2.zero || left!=Vector2.zero || thrust || descend || fast) Assistant.Guide.Cancel();
            Assistant.Guide.Plan(dt);
            if(Assistant.Guide.Active && Assistant.Guide.Desired.sqrMagnitude>4 && look.sqrMagnitude<.01f)
            {
                var course=Assistant.Guide.Desired;
                if(course.x*course.x+course.z*course.z>1)
                    Yaw=Mathf.MoveTowardsAngle(Yaw,Mathf.Atan2(course.x,course.z)*Mathf.Rad2Deg,100*dt);
            }
            Weapons.Read(kb,mouse,dt);
            Simulate(Vector2.ClampMagnitude(keys + left, 1), fast, jump, dt, thrust, descend);
        }

        // Rotate the shoulders through the turn, but let a planted foot cancel
        // sideways momentum independently of the push along the new heading.
        float Steer(Vector3 wish, bool grounded, float dt)
        {
            bool moving = wish.sqrMagnitude > .001f;
            float goal = moving ? Mathf.Atan2(wish.x, wish.z) * Mathf.Rad2Deg : heading;
            if(Weapons.Aiming)goal=Yaw;
            float error = Mathf.DeltaAngle(heading, goal);
            if (Mathf.Abs(error) > 175 && Mathf.Abs(turnRate) > 30)
                error = Mathf.Sign(turnRate) * (360 - Mathf.Abs(error));
            if (!moving || !grounded || Mathf.Abs(error) < 94) pivoting = false;
            else if (Mathf.Abs(error) > 116 && velocity.sqrMagnitude > .8f) pivoting = true;

            bool powered = Rig.Outfit.Equipped;
            float limit = !grounded ? 235 : powered ? 560 : 620;
            float aim = Mathf.Clamp(error * 18, -limit, limit);
            // A change of mind must not wind the body further into the old turn.
            if (turnRate * error < 0 || !moving) turnRate = 0;
            turnRate = Mathf.MoveTowards(turnRate, aim, dt * (powered ? 6900 : 8100));
            float step = turnRate * dt;
            if (Mathf.Abs(step) >= Mathf.Abs(error))
            {
                step = error;
                turnRate = 0;
            }
            heading = Mathf.Repeat(heading + step, 360);
            if (!grounded)
            {
                velocity = Vector3.MoveTowards(velocity, wish, dt * 7);
                return 0;
            }

            float grip = powered ? 48 : 54;
            if (!moving)
            {
                float brake = Mathf.Clamp01(velocity.magnitude / 3);
                velocity = Vector3.MoveTowards(velocity, Vector3.zero, dt * grip);
                return brake;
            }

            Vector3 direction = wish.normalized;
            float along = Vector3.Dot(velocity, direction);
            Vector3 side = velocity - direction * along;
            float load = Mathf.Clamp01((side.magnitude * .55f - Mathf.Min(0, along)) / 5);
            side = Vector3.MoveTowards(side, Vector3.zero, grip * dt);
            float facing = Mathf.Cos((error - step) * Mathf.Deg2Rad);
            float drive = Mathf.SmoothStep(.35f, 1, Mathf.InverseLerp(-.4f, .82f, facing));
            float target = pivoting ? 0 : wish.magnitude * drive;
            float rate = along < 0 ? grip * 1.16f : along > target ? grip : powered ? 17 : 20;
            along = Mathf.MoveTowards(along, target, dt * rate);
            velocity = direction * along + side;
            return load;
        }

        internal void Look(Vector2 degrees)
        {
            Yaw = Mathf.Repeat(Yaw + degrees.x, 360);
            pitch = Mathf.Clamp(pitch - degrees.y, -74, 78);
            // The downward angle supplied by spawn and the gantry is
            // framing, not a command to dive on the first boost.
            if (Mathf.Abs(degrees.y) > .001f) aimedPitch = true;
        }

        public void Simulate(Vector2 input, bool fast, bool jump, float dt, bool thrust = false, bool descend = false)
        {
            CheckSeal();
            seabed.Follow(transform.position);
            Grazing=false;
            ContactType=0;
            if(!flying)RideOffset=0;
            if(Rig.Outfit.Equipped)Falls.Wear.Weather(dt,transform.position.y<Immersion,flying?MeasuredSpeed:0);
            if(Swimming || Sinking) { WaterMove(input,fast,jump,dt); return; }
            if (Falls.Locked)
            {
                velocity=Vector3.zero;
                vertical=buffered=grace=MeasuredSpeed=bob=0;
                Falls.Recover(dt);
                return;
            }
            if (flying && Rig.Outfit.Equipped)
            {
                Vector3 start=transform.position;
                float descent=flightVelocity.y;
                SimulateFlight(input, fast, thrust || (start.y<=Sea && !descend), descend, dt);
                if(!Grazing && !Swimming && !Sinking) Falls.Track(start,descent,dt);
                return;
            }
            bool landed = Body.isGrounded;
            grace = landed ? .105f : grace - dt;
            buffered = jump ? .13f : buffered - dt;
            Vector3 target = Quaternion.Euler(0, Yaw, 0) * new Vector3(input.x, 0, input.y) * (fast ? 5.65f : 1.83f);
            float braking = Steer(target, landed, dt);
            if (landed && vertical < 0) vertical = -3;
            if (Rig.Jump.PushOff(buffered > 0 && grace > 0,landed,Rig.Outfit.Equipped,dt))
            {
                vertical = 6.3f;
                buffered = grace = 0;
            }
            vertical = Mathf.Max(-34, vertical - Gravity * dt);
            Vector3 before = transform.position;
            var hit = Body.Move((velocity + Vector3.up * vertical) * dt);
            if ((hit & CollisionFlags.Above) != 0) vertical = Mathf.Min(0, vertical);
            if(EnterWater()) return;
            Vector3 motion = transform.position - before;
            motion.y = 0;
            MeasuredSpeed = motion.magnitude / dt;
            float speed = motion.magnitude / dt;
            // Do not bank unused speed while pressing into a wall.
            if (Body.isGrounded && (hit & CollisionFlags.Sides) != 0 && speed < velocity.magnitude)
                velocity = motion / dt;
            Rig.Animate(motion / dt, Body.isGrounded, vertical, dt, heading, turnRate, braking);
            Falls.Track(before,vertical,dt);
            if (Body.isGrounded && !landed && vertical < -5 && !Falls.Locked)
            {
                var leftHeel = Rig.Heel(0);
                var rightHeel = Rig.Heel(1);
                Contact(leftHeel.y < rightHeel.y ? 0 : 1,5.65f,true);
            }
            else if (!Falls.Locked && Rig.Contact>=0)
                Contact(Rig.Contact,speed,false);
            bob = Mathf.Lerp(bob, Mathf.Sin(Rig.Stride * 2 * Mathf.PI) * .012f * Mathf.Clamp01(speed / 2), dt * 14);
        }

        void SimulateFlight(Vector2 input, bool fast, bool thrust, bool descend, float dt)
        {
            // Flight is deliberately momentum-led: thrust changes velocity, while
            // aerodynamic drag and counter-steering gently settle the suit.
            Quaternion level = Quaternion.Euler(0, Yaw, 0);
            Vector3 wish = level * new Vector3(input.x, 0, input.y);
            var surge = Rig.Surge;
            if(descend) arresting=false;
            bool driving = fast && input.sqrMagnitude>.08f && !descend && !arresting;
            bool burst=surge.Step(driving,dt);
            // Keep freefall momentum out of the horizontal cruise limiter.
            Vector3 previous=flightVelocity;
            float incoming=flightVelocity.y;
            bool brakingFall=arresting;
            if(arresting) flightVelocity.y=0;
            float priorSpeed = flightVelocity.magnitude;
            // Pitch redirects the forward thrust without adding free lift.
            // Use airspeed so a steep climb doesn't switch its own guidance off.
            // Strafing stays level. Explicit climb and descent take priority.
            float guide = 0;
            if (driving && aimedPitch && !thrust)
            {
                guide = Mathf.SmoothStep(0,1,Mathf.InverseLerp(9,18,burst?55:priorSpeed)) *
                    Mathf.SmoothStep(0,1,Mathf.InverseLerp(.42f,.82f,input.y));
                float angle = Mathf.Abs(pitch) < 1.5f ? 0 : pitch * guide;
                wish = Quaternion.Euler(angle,Yaw,0) * new Vector3(input.x,0,input.y);
            }
            if(burst)
            {
                // Start in the selected direction. Preserve vertical momentum
                // during an explicit ascent and let the controller sweep the path.
                flightVelocity=wish.normalized*55;
                if(thrust)flightVelocity.y=incoming;
            }
            wish = Vector3.ClampMagnitude(wish, 1) * (fast ? 13.5f + surge.Limit : 8.2f);
            // Neutral jets balance gravity. Apply the old load only under
            // manual control, so the hover brake can actually reach zero.
            float lift = (thrust ? 19f : 0f) - (descend ? 15f : 0f);
            if (thrust || descend) lift -= 2.8f;
            flightVelocity += (wish * 3.8f + Vector3.up * lift) * dt;
            float drag = Mathf.Exp(-(thrust ? 0.42f : 1.05f) * dt);
            flightVelocity *= drag;
            // Bleed off overspeed instead of snapping back to cruise on release.
            float limit = fast ? 19f + surge.Limit : 13f;
            flightVelocity = Vector3.ClampMagnitude(flightVelocity, Mathf.Max(limit,priorSpeed - (32+54*surge.Power)*dt));
            // Returning to hover after a dive needs more braking than a
            // normal descent. Leave the manual jets and launch arc alone.
            if (thrust || descend) guidedVertical = false;
            else
            {
                if (wish.y != 0) guidedVertical = true;
                // Shed dive momentum when the pilot levels the camera.
                if(driving && guide>.95f && Mathf.Abs(wish.y)<.01f && guidedVertical)
                    flightVelocity.y=Mathf.MoveTowards(flightVelocity.y,0,dt*65);
                float brake = guidedVertical && !driving ? 42f+4.8f*Mathf.Abs(flightVelocity.y) : (flightVelocity.y > 0 ? 5.2f : 2.4f);
                flightVelocity.y = Mathf.MoveTowards(flightVelocity.y, 0, dt * (1-guide) * brake);
                if (flightVelocity.y == 0) guidedVertical = false;
            }
            if(arresting)
            {
                // Ramp up as the hands unfold. Short braking distance still
                // requires a real landing if the ground interrupts the burn.
                float spool=Mathf.SmoothStep(0,1,Mathf.Clamp01((arrestTime+dt*.5f)/.28f));
                float brake=Mathf.Lerp(2,thrust?40:30,spool);
                flightVelocity.y=Mathf.MoveTowards(incoming,0,brake*dt);
                arrestTime+=dt;
                if(flightVelocity.y>=0) arresting=false;
            }
            if(Assistant.Guide.Active && !brakingFall)
                flightVelocity=Vector3.MoveTowards(previous,Assistant.Guide.Desired,dt*30);
            float targetBank = Mathf.Clamp(-input.x * (8f + flightVelocity.magnitude * 1.05f), -30f, 30f);
            flightBank = Mathf.Lerp(flightBank, targetBank, 1 - Mathf.Exp(-3.8f * dt));
            Vector3 before = transform.position;
            Vector3 travel=flightVelocity;
            if(brakingFall) travel.y=.5f*(incoming+flightVelocity.y);
            // Sweep in bounded increments even at the new speed ceiling.
            int slices=Mathf.Clamp(Mathf.CeilToInt(travel.magnitude*dt/.85f),1,12);
            CollisionFlags hit=CollisionFlags.None;
            contactAxis=Vector3.zero;
            approach=travel;
            strongest=-.08f;
            sampling=true;
            for(int n=0;n<slices;n++) hit|=Body.Move(travel*(dt/slices));
            sampling=false;
            bool scrape=Slide(travel,hit,dt);
            if ((hit & CollisionFlags.Sides) != 0)
            {
                var actual = (transform.position - before)/dt;
                flightVelocity.x = actual.x;
                flightVelocity.z = actual.z;
            }
            if ((hit & CollisionFlags.Above) != 0) flightVelocity.y = Mathf.Min(0, flightVelocity.y);
            if (!scrape && (hit & CollisionFlags.Below) != 0)
            {
                arresting=false;
                flightVelocity.y = Mathf.Max(0, flightVelocity.y);
                if (flightVelocity.y < .7f && (!thrust || incoming < -9f)) { flying = false; flightVelocity = Vector3.zero; surge.Reset(); }
            }
            if(EnterWater()) return;
            velocity = new Vector3(flightVelocity.x, 0, flightVelocity.z);
            Vector3 motion = (transform.position - before) / dt;
            MeasuredSpeed = motion.magnitude;
            float targetHeading = velocity.sqrMagnitude > .4f ? Mathf.Atan2(motion.x, motion.z) * Mathf.Rad2Deg : heading;
            if(Weapons.Aiming)targetHeading=Yaw;
            float yawError = Mathf.DeltaAngle(heading, targetHeading);
            heading = Mathf.Repeat(heading + Mathf.Clamp(yawError, -150 * dt, 150 * dt), 360);
            turnRate = Mathf.Lerp(turnRate, Mathf.Clamp(yawError / Mathf.Max(dt, .001f), -300, 300), dt * 2);
            Rig.Animate(motion, false, flightVelocity.y, dt, heading, turnRate, 0, flightBank, flying);
            FollowGround(dt,motion);
            bob = Mathf.Lerp(bob, 0, dt * 8);
        }

        void LateUpdate()
        {
            CheckSeal();
            float airspeed=flying?flightVelocity.magnitude:Body.isGrounded?0:
                Mathf.Sqrt(velocity.sqrMagnitude+vertical*vertical);
            rush?.Step(airspeed,Time.deltaTime,Paused || Title.Visible || Fitting || Swimming || Sinking || Falls.Locked);
            HelmetAudio.Listen(FirstPerson && !Title.Visible && !Paused,Rig.Outfit.Equipped,Rig.Visor.Travel);
            if(ContactType!=0)friction??=new ScrapeFX();
            friction?.Frame(Paused || !flying ? (byte)0:ContactType,RubPoint,flightVelocity);
            if(Title.Visible || Fitting || Paused)Weapons.Stop();
            Crew.Present();
            if(!Testing) SyncCursor();
            if(Title.Visible || Fitting) { weather.Stop(); WindLens(0); Lighting.Frame(0); }
            if (Title.Visible) { Title.Frame(); return; }
            if (Delivery.Active) { Delivery.Frame(); return; }
            if (Gantry.OnPad) { Gantry.Frame(); return; }
            if (!Paused) { PlaceView(Time.deltaTime,true); }
            else PlaceView(0);
            weather.Frame(this,airspeed);
            float wind=flying && Rig.Outfit.Equipped && !Paused && !Fitting ? Exposure(airspeed,Rig.Visor.Travel) : 0;
            WindLens(wind);
            Lighting.Frame(wind);
        }

        public void RestoreView() => PlaceView(0);

        void PlaceView(float dt,bool combat=false)
        {
            var surge = Rig.Surge;
            Quaternion rot = Quaternion.Euler(pitch, Yaw, flying ? Rig.Roll * (FirstPerson ? .045f : .15f) : 0);
            float widen = flying ? 7*surge.Flow + 4*surge.Pulse : 0;
            View.fieldOfView = FirstPerson ? 73 + .38f*widen : 59 + 7 * Rig.Cruise + widen;
            Vector3 focus = transform.position + Vector3.up * (FirstPerson ? 1.74f + bob : 1.36f - .47f * Rig.FlightBlend);
            if(flying)focus.y+=RideOffset*(FirstPerson?.85f:.52f);
            if (Falls.Locked || Falls.Dive>0 || Falls.Brace>0)
            {
                float head=Rig.Visor.Head.position.y-transform.position.y;
                focus.y=transform.position.y+(FirstPerson ? Mathf.Max(.33f,head+.08f) : Mathf.Clamp(head+.24f,.72f,1.36f));
            }
            if (!FirstPerson)
            {
                aimShoulder=Mathf.MoveTowards(aimShoulder,Weapons.Aiming?1:0,dt*5);
                float aim=Mathf.SmoothStep(0,1,aimShoulder);
                Vector3 boom = rot * new Vector3(.42f+.48f*aim, .28f*aim, -3.65f - .32f * Rig.FlightBlend+.36f*aim);
                float desired = boom.magnitude;
                if (Physics.SphereCast(focus, .19f, boom.normalized, out var contact, desired, 1, QueryTriggerInteraction.Ignore))
                    desired = Mathf.Max(.025f, contact.distance - .055f);
                distance = Mathf.Min(desired, distance + 6 * dt);
                focus += boom.normalized * distance;
                Rig.Show(distance > .52f);
            }
            if(Swimming) focus.y=Mathf.Max(Sea+.18f,focus.y);
            if (flying && !Paused) rot *= Quaternion.Euler(surge.Rumble*(FirstPerson ? .28f : 1));
            if(rush!=null && !Paused) rot*=Quaternion.Euler(rush.Shake*(FirstPerson?.49f:1));
            if(flying && ContactType!=0 && !Paused)
                rot*=Quaternion.Euler(.22f*Mathf.Sin(Time.time*92),.11f*Mathf.Cos(Time.time*61),.33f*Mathf.Sin(Time.time*74));
            var kick=Falls.Rumble;
            if (kick.sqrMagnitude>0) rot*=Quaternion.Euler(kick*(FirstPerson ? .68f : 1));
            View.transform.SetPositionAndRotation(focus, rot);
            seabed.Follow(transform.position);
            Clock.WaterView(focus.y,Lighting.Fog);
            WaterLens(focus.y);
            if(combat)Weapons.Local(dt);
            Clock.Illuminate(Rig);
            if (!Paused) Rig.DrawThrust(View.transform,false,FirstPerson);
        }
    }
}

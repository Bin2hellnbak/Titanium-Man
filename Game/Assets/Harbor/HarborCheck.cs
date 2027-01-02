using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Titanium.Harbor
{
    // Runs only for the package verifier. Uses virtual devices and never touches player saves.
    public sealed class HarborCheck : MonoBehaviour
    {
        // Mute only this test process, before either scene creates an
        // AudioSource. Keep the DSP clock running for timing assertions.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void SilentAutomation()
        {
            if(Application.isBatchMode || Array.Exists(Environment.GetCommandLineArgs(),s=>s=="-tmSmoke"))
                AudioListener.volume=0;
        }

        bool failed;
        void OnEnable() => Application.logMessageReceived += Watch;
        void OnDisable() => Application.logMessageReceived -= Watch;
        void Watch(string message,string stack,LogType type)
        {
            if(type is LogType.Exception or LogType.Assert or LogType.Error) failed=true;
        }

        void Expect(bool ok,string action)
        {
            if(!ok) {failed=true; Debug.LogError("Harbor check failed at "+action);}
        }

        // Exercise both shoulders with the real skinning matrices. An arm can
        // have short edges yet still pull a wide curtain across the ribcage.
        void CheckArmholes(WalkerRig rig)
        {
            var skin=rig.Skin;
            var bones=rig.Bones;
            var saved=Array.ConvertAll(bones,b=>b.localRotation);
            var baked=new Mesh();
            try
            {
                for(int outfit=0;outfit<2;outfit++)
                {
                    if(outfit==1) rig.Outfit.Toggle();
                    var mesh=skin.sharedMesh;
                    var rest=mesh.vertices;
                    var triangles=mesh.GetTriangles(0);
                    foreach(float lift in new[]{35f,74f,100f})
                    {
                        for(int k=5;k<=13;k+=8)
                        {
                            int s=k==5?-1:1;
                            bones[k].localRotation=Quaternion.Euler(0,0,s*8);
                            bones[k+1].localRotation=Quaternion.Euler(0,0,s*lift);
                            bones[k+2].localRotation=Quaternion.identity;
                        }
                        skin.BakeMesh(baked);
                        var points=baked.vertices;
                        var toChest=bones[2].worldToLocalMatrix*skin.transform.localToWorldMatrix;
                        float longest=0;
                        int left=0, right=0;
                        bool clear=true;
                        for(int j=0;j<triangles.Length;j++)
                        {
                            int a=triangles[j], b=triangles[j%3==2?j-2:j+1];
                            if(rest[a].y<1.24f || rest[a].y>1.51f || Mathf.Abs(rest[a].x)<.095f) continue;
                            float extra=Vector3.Distance(points[a],points[b])-Vector3.Distance(rest[a],rest[b]);
                            longest=Mathf.Max(longest,extra);
                            if(lift!=74) continue;
                            Vector3 p=toChest.MultiplyPoint3x4(points[a]);
                            float x=Mathf.Abs(p.x);
                            if(x<.235f || x>.30f) continue;
                            if(p.x<0) left++; else right++;
                            if(p.y<.055f) clear=false;
                        }
                        Expect(longest<.040f,mesh.name+" shoulder stretch at "+lift);
                        if(lift==74) Expect(left>0 && right>0 && clear,mesh.name+" underarm clearance");
                    }
                }
            }
            finally
            {
                if(rig.Outfit.Equipped) rig.Outfit.Toggle();
                for(int i=0;i<bones.Length;i++) bones[i].localRotation=saved[i];
                Destroy(baked);
            }
        }

        // Bind-space index count alone cannot catch missing surfaces or a
        // paper-thin cut. Compare actual outer area in the final fitting pose.
        static double Area(Mesh mesh)
        {
            var vertices=mesh.vertices;
            var tris=mesh.GetTriangles(0);
            double area=0;
            for(int i=0;i<tris.Length;i+=3)
            {
                var a=vertices[tris[i]];
                area+=Vector3.Cross(vertices[tris[i+1]]-a,vertices[tris[i+2]]-a).magnitude*.5;
            }
            return area;
        }

        // Test the actual skinned sleeve while the breastplate closes and
        // the elbows rise. Metal contact alone cannot detect a crushed arm.
        void CheckSleeves(SkinnedMeshRenderer lining,int frame)
        {
            var pose=new Mesh();
            int rim=lining.sharedMesh.GetBlendShapeIndex("Rim 4");
            float weight=lining.GetBlendShapeWeight(rim);
            try
            {
                lining.BakeMesh(pose);
                var fitted=pose.vertices;
                var triangles=pose.triangles;
                lining.SetBlendShapeWeight(rim,0);
                lining.BakeMesh(pose);
                var original=pose.vertices;
                var bones=lining.bones;
                for(int bone=6;bone<=14;bone+=8)
                {
                    var shoulder=lining.transform.InverseTransformPoint(bones[bone].position);
                    var elbow=lining.transform.InverseTransformPoint(bones[bone+1].position);
                    var axis=(elbow-shoulder).normalized;
                    var up=Vector3.Cross(Vector3.forward,axis).normalized;
                    var depth=Vector3.Cross(axis,up);
                    var spans=new Bounds[4];
                    var found=new bool[4];
                    float worst=0;
                    foreach(int i in triangles)
                    {
                        Vector3 rest=original[i]-shoulder;
                        float distance=Vector3.Dot(rest,axis);
                        if(distance<.108f || distance>=.228f ||
                            (rest-axis*distance).sqrMagnitude>.125f*.125f)continue;
                        int band=Mathf.Clamp((int)((distance-.108f)/.03f),0,3);
                        var current=fitted[i]-shoulder;
                        var cross=new Vector3(Vector3.Dot(current,up),Vector3.Dot(current,depth),0);
                        if(!found[band])spans[band].center=cross;
                        else spans[band].Encapsulate(cross);
                        found[band]=true;
                        worst=Mathf.Max(worst,Vector3.Distance(original[i],fitted[i]));
                    }
                    bool full=true;
                    for(int j=0;j<spans.Length;j++)
                        full&=found[j] && spans[j].size.x>.090f && spans[j].size.y>.10f;
                    Expect(full && worst<.002f,
                        $"upper sleeve volume, bone {bone}, pad frame {frame}, movement {worst*1000:F2} mm");
                }
            }
            finally
            {
                lining.SetBlendShapeWeight(rim,weight);
                Destroy(pose);
            }
        }

        Vector2 CheckHands(Transform rack,SkinnedMeshRenderer lining)
        {
            var pose=new Mesh();
            lining.BakeMesh(pose);
            var opening=rack.Find("Receiver opening");
            var surface=opening.GetComponent<MeshRenderer>().enabled?
                opening.GetComponent<MeshFilter>().sharedMesh:pose;
            var points=surface.vertices;
            var reach=Vector2.zero;
            foreach(int index in surface.GetTriangles(0))
            {
                var v=points[index];
                if(v.x<0)reach.x=Mathf.Max(reach.x,-v.x);
                else reach.y=Mathf.Max(reach.y,v.x);
                if(Mathf.Abs(v.x)>.9f)Expect(v.y>1.34f && v.y<1.51f,"fingers at glove height");
            }
            Destroy(pose);
            Expect(reach.x>.91f && reach.y>.91f && reach.x<1 && reach.y<1,"both hands extended");
            foreach(int id in new[]{86,94})
            {
                var hand=rack.Find("Carrier "+id);
                Expect(hand.gameObject.activeSelf && !hand.GetChild(0).GetComponent<MeshRenderer>().enabled,
                    "no closed glove across the open fixture");
                foreach(string part in new[]{"Palm bed","Thumb gate","Knuckle cover"})
                {
                    var leaf=hand.Find(part);
                    var mesh=leaf.GetComponent<MeshFilter>().sharedMesh;
                    Expect(leaf.gameObject.activeSelf && mesh.GetIndexCount(0)>0 &&
                        mesh.GetIndexCount(1)>0 && mesh.GetIndexCount(2)>0,"lined receiver "+part);
                }
            }
            return reach;
        }

        // The last separated pose and the first sealed pose must agree
        // at every original surface vertex, including split UV boundaries.
        void CheckGloveJoin(Transform rack,bool capture,System.Collections.Generic.List<Vector3> points)
        {
            foreach(int id in new[]{86,94})
            {
                var hand=rack.Find("Carrier "+id);
                if(capture)
                {
                    foreach(string name in new[]{"Palm bed","Knuckle cover","Thumb gate"})
                    {
                        var leaf=hand.Find(name);
                        Expect(leaf.gameObject.activeInHierarchy,"glove pieces before lock");
                        var mesh=leaf.GetComponent<MeshFilter>().sharedMesh;
                        var vertices=mesh.vertices;
                        foreach(int i in mesh.GetTriangles(0))points.Add(hand.localPosition+leaf.localPosition+vertices[i]);
                    }
                }
                else
                {
                    var whole=hand.GetChild(0);
                    Expect(whole.GetComponent<MeshRenderer>().enabled,"glove after lock");
                    var mesh=whole.GetComponent<MeshFilter>().sharedMesh;
                    var vertices=mesh.vertices;
                    float worst=0;
                    foreach(int i in new System.Collections.Generic.HashSet<int>(mesh.GetTriangles(0)))
                    {
                        var v=hand.localPosition+vertices[i];
                        float gap=float.MaxValue;
                        foreach(var p in points)gap=Mathf.Min(gap,(p-v).sqrMagnitude);
                        worst=Mathf.Max(worst,gap);
                    }
                    Expect(worst<.001f*.001f,"continuous glove exterior "+id);
                }
            }
        }

        void CheckFitting(SkinnedMeshRenderer skin,Mesh suit,Transform rack)
        {
            double area=0;
            int lined=0;
            foreach(Transform carrier in rack)
            {
                if(!carrier.name.StartsWith("Carrier ")) continue;
                var shell=carrier.GetChild(0);
                var plate=shell.GetComponent<MeshFilter>().sharedMesh;
                Expect(shell.gameObject.activeInHierarchy && shell.localPosition.sqrMagnitude<1e-9f &&
                    carrier.localRotation==Quaternion.identity,"plate fully seated");
                if(plate.name=="MK3 86" || plate.name=="MK3 94")
                    Expect(shell.GetComponent<MeshRenderer>().enabled &&
                        !carrier.Find("Wrist fixture").gameObject.activeSelf &&
                        !carrier.Find("Palm bed").gameObject.activeSelf &&
                        !carrier.Find("Thumb gate").gameObject.activeSelf &&
                        !carrier.Find("Knuckle cover").gameObject.activeSelf,"glove sealed and unloaded");
                area+=Area(plate);
                if(plate.name=="MK3 112") continue;
                Expect(plate.subMeshCount==3 && plate.GetIndexCount(1)>0 &&
                    plate.GetIndexCount(2)>0,"lined plate and machined edge "+plate.name);
                lined++;
            }
            var pose=new Mesh();
            // Sample the reference independently. Never swap the live pilot's
            // mesh during the very handoff this test is checking.
            var probe=new GameObject("Fitted area reference").AddComponent<SkinnedMeshRenderer>();
            probe.transform.SetParent(skin.transform,false);
            probe.enabled=false;
            probe.bones=skin.bones;
            probe.rootBone=skin.rootBone;
            probe.sharedMesh=suit;
            probe.BakeMesh(pose);
            Destroy(probe.gameObject);
            double reference=Area(pose);
            Destroy(pose);
            Debug.Log($"MK3 lined {lined} area {area:F7} reference {reference:F7}");
            Expect(lined==71 && Math.Abs(area-reference)<reference*.0001,"complete fitted armour area");
        }

        IEnumerator Start()
        {
            var p=GetComponent<HarborWalk>();
            var keys=InputSystem.AddDevice<Keyboard>();
            var pad=InputSystem.AddDevice<Gamepad>();
            yield return null;
            Expect(p.BuildId!="development" && p.View && p.Body,"startup");
            var title=p.Title;
            Expect(title.Visible && p.Paused && title.Selection==0,"start on Play");
            Expect(AudioListener.volume==0 && ArcMenu.Ready,"silent Arc menu resources");
            Expect(title.Music.Ready && title.Music.Requested,"title music configured");
            Vector3 atTitle=p.transform.position;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.DownArrow,Key.T,Key.Space));
            yield return null;
            yield return null;
            Expect(title.Selection==1 && !p.Rig.Outfit.Equipped && atTitle==p.transform.position,"menu consumes input");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Enter));
            yield return null;
            yield return null;
            Expect(title.Controls && p.Paused,"keyboard controls page");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.East));
            yield return null;
            yield return null;
            Expect(!title.Controls && title.Selection==1,"controller back");
            var settings=p.Settings;
            var screen=p.Display;
            Expect(screen.Sync && screen.Fullscreen && screen.Size==new Vector2Int(1920,1080),"automatic monitor and sync defaults");
            screen.Populate(new Vector2Int(1920,1080),System.Array.Empty<Resolution>(),new Vector2Int(3840,2160));
            Expect(screen.Size==new Vector2Int(1920,1080),"missing resolution falls back to monitor");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.DownArrow));
            InputSystem.QueueStateEvent(pad,new GamepadState());
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Enter));
            yield return null; yield return null;
            Expect(title.Music.Requested && settings.Visible && title.Visible && p.Paused,"title settings");
            IEnumerator PressOption(Key key)
            {
                InputSystem.QueueStateEvent(keys,new KeyboardState(key));
                yield return null; yield return null;
                InputSystem.QueueStateEvent(keys,new KeyboardState());
                yield return null;
            }
            yield return PressOption(Key.Tab);
            yield return PressOption(Key.LeftArrow);
            Expect(settings.Tab==1 && Mathf.Abs(GameMix.Music-.95f)<.001f && GameMix.Effects==1,"isolated music level");
            GameMix.Adjust(true,1);
            yield return PressOption(Key.Tab);
            yield return PressOption(Key.Enter);
            yield return PressOption(Key.S);
            Expect(settings.Capturing && GameKeys.Get(Key.W)==Key.W,"binding conflict");
            yield return PressOption(Key.P);
            var savedKeys=GameKeys.Snapshot();
            GameKeys.Reset(); GameKeys.Restore(savedKeys);
            Expect(!settings.Capturing && GameKeys.Get(Key.W)==Key.P,"saved keymap round trip");
            GameKeys.Reset();
            yield return PressOption(Key.Tab);
            Expect(settings.Tab==3,"Jarvis settings");
            yield return PressOption(Key.Tab);
            Expect(settings.Tab==4,"combat settings");
            yield return PressOption(Key.Enter);
            Expect(!p.Crew.Pvp,"solo cannot enable PvP");
            yield return PressOption(Key.Tab);
            Expect(settings.Tab==0 && settings.Selection==0,"back to display");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.F11));
            yield return null; yield return null;
            Expect(!screen.Fullscreen,"F11 and menu share the same mode");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.DownArrow));
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.RightArrow));
            yield return null; yield return null;
            Expect(screen.Size==new Vector2Int(1600,900),"cycle display sizes");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.DownArrow));
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.South));
            yield return null; yield return null;
            Expect(!screen.Sync,"controller toggles sync");
            InputSystem.QueueStateEvent(pad,new GamepadState());
            yield return PressOption(Key.DownArrow);
            yield return PressOption(Key.DownArrow);
            yield return PressOption(Key.LeftArrow);
            Expect(!p.Lighting.Motion && p.Lighting.Fog,"motion blur independent");
            yield return PressOption(Key.RightArrow);
            yield return PressOption(Key.DownArrow);
            yield return PressOption(Key.Enter);
            Expect(p.Lighting.Motion && !p.Lighting.Fog,"mist independent");
            yield return PressOption(Key.Enter);
            var mist=Resources.Load<Shader>("Harbor/MarineAir");
            Expect(p.Lighting.Fog && mist,"restore atmosphere");
            if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                var blur=Shader.Find("Hidden/Universal Render Pipeline/CameraMotionBlur");
                Expect(mist.isSupported && blur && blur.isSupported,"lighting shaders retained");
            }
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.East));
            yield return null; yield return null;
            Expect(!settings.Visible && title.Selection==2 && title.Visible,"settings back to title");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.UpArrow));
            InputSystem.QueueStateEvent(pad,new GamepadState());
            yield return null; yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.DpadUp));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.South));
            yield return null;
            yield return null;
            Expect(!title.Music.Requested && !title.Visible && !p.Paused && !p.Rig.Outfit.Equipped && (p.View.cullingMask&1)!=0,"controller play");
            Expect(p.InPass && Vector3.Distance(p.transform.position,HighPass.Start)<.15f,"High Pass opening");
            for(int step=0;step<90;step++) p.Simulate(Vector2.up,true,false,.02f);
            Expect(p.Body.isGrounded && p.transform.position.z>HighPass.Start.z+7,"run along the pass");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.T));
            yield return null; yield return null;
            Expect(!p.Fitting && p.InPass,"T does not request the gantry");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            HighPassCheck.Run(p,Expect);
            p.Respawn();
            Expect(!p.InPass && Vector3.Distance(p.transform.position,HarborWalk.Spawn)<.12f,"travel to The City");
            InputSystem.QueueStateEvent(pad,new GamepadState());
            yield return null;
            var skin=p.GetComponentInChildren<SkinnedMeshRenderer>();
            Expect(skin && skin.bones.Length==22 && skin.sharedMesh.vertexCount>10000,"skin");
            Expect(EyeCheck.Visible(skin,true),"street eyes");
            CheckArmholes(p.Rig);
            WeaponCheck.Run(p,Expect);
            foreach (int hz in new[]{30,60,120}) Expect(EyeCheck.Timing(hz),"blink timing and glances "+hz);
            // A single long cap between cuff and finger once stretched across each palm.
            var mesh = skin.sharedMesh;
            var vertices = mesh.vertices;
            var weights = mesh.boneWeights;
            var triangles = mesh.triangles;
            int handEdges = 0;
            float longest = 0;
            for(int j=0;j<triangles.Length;j++)
            {
                int a = triangles[j], b = triangles[j%3==2 ? j-2 : j+1];
                if (vertices[a].y > 1.055f || weights[a].boneIndex0 is not (7 or 8 or 15 or 16)) continue;
                handEdges++;
                longest = Mathf.Max(longest,Vector3.Distance(vertices[a],vertices[b]));
            }
            Expect(handEdges > 2000 && longest < .035f,"palm and cuff continuity");
            Expect(Footing.Below(HarborWalk.Spawn)==Surface.Concrete,"concrete footsteps");
            Expect(Footing.Below(new Vector3(10,1.6f,-2))==Surface.Steel,"steel footsteps");
            Expect(Footing.Below(new Vector3(15,3.2f,12))==Surface.Wood,"wood footsteps");
            for(int surface=0;surface<3;surface++)
            for(int variant=0;variant<6;variant++)
                Expect(HarborAudio.Take((Surface)surface,variant)!=null,"footstep sample");
            var suit=p.Rig.Outfit;
            Expect(!suit.Equipped && suit.Shell==0 && suit.Trim==1,"street outfit and default paints");
            var site=p.Workshop;
            Expect(!site.Powered && !site.OwnsSuit,"unbuilt equipment");
            Expect(Workshop.Clear(HighPass.Start+Vector3.forward*10-Vector3.up*.07f),"level cave blueprint site");
            Expect(Workshop.Clear(HighPass.Origin+new Vector3(-175,9,324)) &&
                Workshop.Clear(HighPass.Origin+new Vector3(207,48,323)),"both industrial sites");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.B));
            yield return null; yield return null;
            Expect(site.Browsing && p.Paused,"B opens blueprints");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.B));
            yield return null; yield return null;
            Expect(!site.Browsing && !p.Paused,"B closes blueprints");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            var point=new Vector3(-22,0,-20);
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.I));
            yield return null;yield return null;
            Expect(site.Browsing && p.Paused,"I opens inventory");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.I));
            yield return null;yield return null;
            Expect(!site.Browsing && !p.Paused,"I closes inventory");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            Expect(site.Count(1)==12 && site.Count(2)==4,"initial cargo");
            Expect(site.Accept(-1,point,point) && site.Count(1)==0 && !site.Accept(-1,point,point),"one steel drop");
            Expect(!site.Accept(-3,point,Vector3.zero) && site.Accept(-3,point,point) && site.Count(1)==12,"local recovery");
            Expect(!site.Accept(0,HarborWalk.Spawn,point),"reject blocked checkpoint");
            Expect(site.Accept(0,point,point-Vector3.forward*9),"site accepted");
            Expect(!site.Accept(2,point,point) && !site.Accept(1,point,Vector3.zero),"validate stage and range");
            Expect(site.Accept(1,point,point) && site.Accept(2,point,point) && site.Powered,"fund station");
            site.EarnSuit();
            yield return CallCheck.Run(p,keys,pad,Expect);
            void NearPad(float dx=0)
            {
                p.Body.enabled=false;
                p.transform.position=ServiceBay.Pad+new Vector3(dx,.06f,-2.42f);
                p.Body.enabled=true;
                for(int i=0;i<15;i++) p.Simulate(Vector2.zero,false,false,1f/60);
            }
            NearPad();
            var savedSite=site.Snapshot;
            site.Apply(savedSite.State,false,savedSite.Angle);
            NearPad();
            if(!p.Rig.Outfit.Equipped)p.Rig.Outfit.Toggle();
            var wear=p.Falls.Wear;
            Expect(wear.Impact(p.Rig.Outfit.Plates,0,new Vector3(.3f,.3f,.4f),Plate.Chest,6),"surface hit");
            int stamp=wear.Next(0);
            p.Rig.Outfit.Toggle();
            p.Rig.Outfit.Toggle();
            Expect(wear.Next(0)==stamp && p.Falls.Suit[Plate.Chest]==94 && p.RepairSuit() &&
                wear.Count==0 && !p.Falls.Suit.Damaged && site.Snapshot.Equals(savedSite),"service at restored pad");
            p.Rig.Outfit.Toggle();
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.E));
            yield return null;
            yield return null;
            var bay=p.Gantry;
            Expect(bay.Active && !suit.Equipped,"keyboard requests MK3 fitting");
            int pieces=0;
            Transform rack=null;
            SkinnedMeshRenderer lining=null;
            Mesh fittingSkin=null;
            Vector2 reach=Vector2.zero;
            int armFrames=0, lowerMask=0, sleeveChecks=0;
            MeshRenderer exposed=null;
            var travel=new System.Collections.Generic.Dictionary<Transform,Vector3>();
            var racks=new System.Collections.Generic.List<Transform>();
            var extended=new System.Collections.Generic.HashSet<Transform>();
            var returned=new System.Collections.Generic.HashSet<Transform>();
            var joining=new System.Collections.Generic.List<Vector3>();
            bool locked=false, chest=false, lifted=false, catches=false;
            bool chestGuide=false, visorPins=false, faceChecked=false, fringeChecked=false;
            var mark=TitleArt.Wordmark();
            Expect(mark.width==1494 && mark.height==426,"Iron Legacy title");
            Destroy(mark);
            var score=Resources.Load<AudioClip>("Harbor/ColdSteel");
            Expect(score && Mathf.Abs(score.length-Mk3Gantry.Duration)<.1f,"full fitting score");
            int padFrames=0;
            for(int frame=0;frame<60*(15+Mk3Gantry.Duration) && bay.Active;frame++)
            {
                Vector3 from=p.transform.position;
                if(bay.OnPad) padFrames++;
                bay.Step(1/60f);
                Expect(Vector3.Distance(from,p.transform.position)<.3f,"continuous gantry walk");
                if(bay.Count>0)
                {
                    if(pieces==0)
                    {
                        rack=p.Rig.Skin.transform.Find("MK3 plates");
                        lining=rack.GetComponent<SkinnedMeshRenderer>();
                        fittingSkin=lining.sharedMesh;
                        exposed=rack.Find("Lower opening").GetComponent<MeshRenderer>();
                        var delta=new Vector3[fittingSkin.vertexCount];
                        for(int leg=0;leg<3;leg++)
                        {
                            int rim=fittingSkin.GetBlendShapeIndex("Rim "+leg);
                            fittingSkin.GetBlendShapeFrameVertices(rim,0,delta,null,null);
                            bool intact=true;
                            foreach(var d in delta)
                                if(d.x!=0 || d.z!=0 || Mathf.Abs(d.y)>.042f) intact=false;
                            Expect(intact,"no radial leg scaling during fitting");
                        }
                        foreach(Transform part in rack)
                            if(part.name.StartsWith("Magazine ") && part.Find("Shuttle"))racks.Add(part);
                    }
                    if(padFrames is 1368 or 1439 or 1470 or 1500 or 1540 or 1580)
                    {
                        CheckSleeves(lining,padFrames);
                        sleeveChecks++;
                    }
                    // At contact the plates are still separated. Require
                    // actual fabric in each gap, not just a nonempty head.
                    int station=padFrames/240-1;
                    if(station>=0 && station<4 && padFrames%240==165)
                    {
                        var strip=exposed.GetComponent<MeshFilter>().sharedMesh;
                        Expect(exposed.enabled && strip.GetIndexCount(0)>0 && strip.bounds.size.x>.15f,
                            "fabric between closing carriers "+station);
                        lowerMask|=1<<station;
                    }
                    Expect(skin.forceRenderingOff && skin.sharedMesh==suit.Plates,
                        "preloaded wearable renderer");
                    Expect(lining.sharedMesh==fittingSkin && fittingSkin.GetIndexCount(0)>0,
                        "continuous pilot renderer through helmet lock");
                    if(bay.Seated==bay.Count-1)
                    {
                        Expect(fittingSkin.GetIndexCount(0)>suit.Plates.GetIndexCount(1),
                            "retain hair and ears while the visor is open");
                        fringeChecked=true;
                    }
                    if(bay.Seated==bay.Count)
                    {
                        Expect(fittingSkin.GetIndexCount(0)==suit.Plates.GetIndexCount(1),"original face behind visor");
                        if(!faceChecked)
                        {
                            int fold=fittingSkin.GetBlendShapeIndex("Rim 4");
                            var delta=new Vector3[fittingSkin.vertexCount];
                            fittingSkin.GetBlendShapeFrameVertices(fold,0,delta,null,null);
                            foreach(int vertex in fittingSkin.GetTriangles(0))
                                Expect(delta[vertex].sqrMagnitude<1e-12f,"collar fold leaves face fixed");
                            faceChecked=true;
                        }
                    }
                    foreach(Transform carrier in rack)
                        if(carrier.name.StartsWith("Carrier "))
                        {
                            Expect(carrier.gameObject.activeSelf && carrier.localScale==Vector3.one,
                                "full-size carrier from magazine to final catch");
                            if(travel.TryGetValue(carrier,out var lastPosition))
                                Expect(Vector3.Distance(lastPosition,carrier.localPosition)<.09f,
                                    "continuous delivery "+carrier.name);
                            travel[carrier]=carrier.localPosition;
                        }
                    foreach(var holder in racks)
                    {
                        float stroke=Vector3.Distance(holder.Find("Socket").localPosition,
                            holder.Find("Shuttle").localPosition);
                        if(stroke>.32f)extended.Add(holder);
                        if(stroke<.10f && extended.Contains(holder))returned.Add(holder);
                    }
                    pieces=bay.Count;
                    float height=p.Rig.Bones[8].position.y-p.transform.position.y;
                    float other=p.Rig.Bones[16].position.y-p.transform.position.y;
                    if(bay.Label=="CHEST" && bay.Seated>=40) chest |= Mathf.Max(height,other)<1.19f;
                    if(bay.Label=="ARM LIFT" && chest && Mathf.Min(height,other)>1.32f) lifted=true;
                    if(bay.Label=="ARMS")
                    {
                        Expect(lifted,"lift both arms after the chest");
                        armFrames++;
                        if(armFrames==108 || armFrames==109)CheckGloveJoin(rack,armFrames==108,joining);
                        if(armFrames==88)
                        {
                            foreach(int id in new[]{86,94})
                            {
                                var carrier=rack.Find("Carrier "+id);
                                var gate=carrier.Find("Thumb gate");
                                var gateMesh=gate.GetComponent<MeshFilter>().sharedMesh;
                                var pts=gateMesh.vertices;
                                foreach(int i in gateMesh.GetTriangles(0))
                                    Expect(Mathf.Abs(carrier.localPosition.x+gate.localPosition.x+pts[i].x)<.90f,
                                        "thumb cradle excludes distal finger armour");
                            }
                        }
                        if(armFrames==101 || armFrames==110)
                        {
                            var gap=rack.Find("Receiver opening");
                            Expect(gap.GetComponent<MeshRenderer>().enabled==(armFrames==101),
                                "expose the clipped hand only during closure");
                            if(armFrames==101)Expect(gap.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0)>0,
                                "visible palm inside the gap");
                        }
                        if(armFrames==8)reach=CheckHands(rack,lining);
                        if(armFrames==88)
                            Expect(Vector2.Distance(reach,CheckHands(rack,lining))<.002f,
                                "hands hold their length during insertion");
                    }
                    foreach(Transform support in rack)
                    {
                        if(support.name!="Travelling saddle" || !support.gameObject.activeSelf)continue;
                        if(bay.Seated==bay.Count)
                            foreach(Transform part in support)
                                if(part.name=="Temple pin")
                                    Expect(!part.gameObject.activeSelf,"park visor pins before withdrawal");
                        var crosshead=support.Find("Crosshead");
                        if(crosshead.localScale.y<.15f)continue;
                        if(bay.Seated==36 && crosshead.localPosition.y<1.27f)chestGuide=true;
                        if(bay.Seated==71)
                        {
                            int engaged=0;
                            foreach(Transform part in support)
                                if(part.name=="Temple pin" && part.gameObject.activeSelf && part.localScale.y>.04f)
                                    engaged++;
                            visorPins|=engaged==2;
                        }
                    }
                    catches |= bay.Latched>bay.Seated;
                    if(!locked && bay.Seated==pieces && bay.Latched==pieces)
                    {
                        CheckFitting(p.Rig.Skin,suit.Plates,rack);
                        locked=true;
                    }
                    Expect(bay.Indices==(int)suit.Plates.GetIndexCount(0),"complete MK3 shell");
                }
            }
            Expect(sleeveChecks==6,"sample both sleeves through chest lock and arm lift");
            Expect(lowerMask==15,"all four lower stations sampled");
            Expect(travel.Count==72 && racks.Count==25 && returned.Count==racks.Count,
                "all magazine slides deliver and retract");
            Expect(fringeChecked && faceChecked,"full head to retained face behind the seated visor");
            Expect(chestGuide && visorPins,"chest crosshead and paired visor guides");
            Expect(!skin.forceRenderingOff && skin.sharedMesh==suit.Plates,"wearable visible after fitting");
            Expect(Mathf.Abs(padFrames-60*Mk3Gantry.Duration)<=2,"full length fitting on pad");
            Debug.Log("MK3 panels "+pieces+" at "+p.transform.position+" equipped "+suit.Equipped);
            Expect(!bay.Active && locked && lifted && armFrames>88 && catches && pieces==72 && bay.Remaining<.1f,"walk inside and lock each plate");
            float padY=p.transform.position.y, padHeading=p.Heading;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.F));
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            yield return null;
            for(int i=0;i<60;i++) p.Simulate(Vector2.zero,false,false,1/60f);
            Expect(p.Flying && p.transform.position.y>padY+.85f &&
                Mathf.Abs(Mathf.DeltaAngle(padHeading,p.Heading))<1,"F lifts straight off the pad after seal");
            p.ToggleFlight();
            for(int i=0;i<60;i++) p.Simulate(Vector2.zero,false,false,1/60f);
            Expect(p.Body.isGrounded,"return to the pad");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.East));
            yield return null;
            InputSystem.QueueStateEvent(pad,new GamepadState());
            yield return null;
            for(int i=0;i<60;i++) p.Simulate(Vector2.zero,false,false,1/60f);
            Expect(p.Flying && p.transform.position.y>padY+.85f,"controller launches without holding climb");
            p.ToggleFlight();
            suit.Toggle();
            foreach(float dx in new[]{-1f,-.5f,0,.5f,1})
            {
                p.Respawn();
                p.ChangeOutfit();
                Expect(!bay.Active,"distant gantry request rejected");
                NearPad(dx);
                var start=p.transform.position;
                p.ChangeOutfit();
                for(int i=0;i<850 && bay.Active && bay.Count==0;i++) bay.Step(1/30f);
                Expect(bay.OnPad && bay.Count==pieces,"bay route from "+start+" ended at "+p.transform.position);
                p.Pause(true);
                float progress=bay.Progress;
                bay.Step(.5f);
                Expect(bay.Progress==progress,"paused assembly stays put");
                p.Pause(false);
                p.ChangeOutfit();
                Expect(!bay.Active && !suit.Equipped && !skin.forceRenderingOff && skin.sharedMesh==mesh,"cancel restores street rig");
            }
            p.ChangeOutfit();
            for(int i=0;i<850 && bay.Active && !bay.OnPad;i++) bay.Step(1/30f);
            for(int i=0;i<45;i++) bay.Step(1/30f);
            Expect(bay.OnPad && bay.Count==0 && skin.sharedMesh==mesh,"prepare offscreen with pilot intact");
            p.ChangeOutfit();
            Expect(!bay.Active && !suit.Equipped && skin.sharedMesh==mesh,"cancel partially built rack");
            suit.Toggle();
            p.Respawn();
            Expect(suit.Equipped && skin.sharedMesh!=mesh && skin.sharedMesh.bindposes.Length==22 &&
                skin.sharedMesh.subMeshCount==2 && skin.sharedMesh.GetIndexCount(1)>6000,"armour and bind poses");
            // Compare against the original skin in bind space. Each visible face
            // vertex must be identical, including the tip of the nose and chin.
            var original=new System.Collections.Generic.HashSet<Vector3>(vertices);
            var fitted=skin.sharedMesh.vertices;
            var uv=skin.sharedMesh.uv;
            var skinning=skin.sharedMesh.boneWeights;
            int faceCount=0,maskCount=0;
            bool originalFace=true, separated=true;
            foreach(int index in skin.sharedMesh.GetTriangles(1))
            {
                originalFace &= original.Contains(fitted[index]);
                faceCount++;
            }
            for(int i=0;i<uv.Length;i++)
            {
                if(uv[i].x<0) continue;
                bool moving=skinning[i].boneIndex0==21;
                separated &= moving==(uv[i].x>1.5f && uv[i].x<3.5f);
                if(moving) maskCount++;
            }
            Expect(originalFace && faceCount>6000,"original face size and position");
            Expect(separated && maskCount>1000,"only the trim plate moves");
            // The jaw should straddle the original facial midline. Detect a
            // disconnected trim fragment or a fit that leaked onto other limbs.
            float left=float.PositiveInfinity, right=float.NegativeInfinity;
            var rest=new System.Collections.Generic.List<Vector3>();
            skin.sharedMesh.GetUVs(1,rest);
            bool fit=rest.Count==fitted.Length;
            for (int i=0;i<fitted.Length;i++)
            {
                Vector3 v=fitted[i];
                fit &= i<rest.Count && rest[i]==v && Mathf.Abs(v.z)<.24f &&
                    Mathf.Abs(v.x)<.4f && v.y>=0 && v.y<1.94f;
                if (skinning[i].boneIndex0!=21 || v.y>1.650f || uv[i].x<0) continue;
                left=Mathf.Min(left,v.x);
                right=Mathf.Max(right,v.x);
            }
            Expect(fit && right-left>.08f && Mathf.Abs((left+right)*.5f-.0027f)<.002f,"centred jaw and suit bounds");
            // The headless player can load assets but has no shader property bindings.
            bool graphics = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
            void CheckMap(string property, string resource)
            {
                var map = Resources.Load<Texture2D>("Harbor/"+resource);
                Expect(map && map.width>0 && map.height>0,"armour texture "+resource);
                if (graphics) Expect(skin.sharedMaterial.GetTexture(property)==map,"armour binding "+property);
            }
            CheckMap("_Relief","Relief");
            CheckMap("_Alloy","Alloy");
            CheckMap("_Plate","Plate");
            CheckMap("_Sky","kloofendal_48d_partly_cloudy_puresky_1k");
            if (graphics) Expect(skin.sharedMaterial.GetTexture("_Plate").width==4096 &&
                skin.sharedMaterial.GetTexture("_Relief").width==4096,"4K armour textures");
            var visor = p.Rig.Visor;
            foreach (int hz in new[]{30,60,120}) Expect(VisorCheck.Cycle(hz),"visor timeline "+hz);
            Expect(VisorCheck.Battery(),"battery discharge, reserve, pause and recharge");
            Expect(VisorCheck.Lining(suit.Plates),"original moving faceplate, tags and bind coordinates");
            Expect(skin.sharedMaterial==suit.Finish && skin.sharedMesh==suit.Plates,"same visor mesh and material");
            var wind=Resources.Load<Shader>("Harbor/WindBlur");
            Expect(wind && (!graphics || wind.isSupported),"wind exposure shader");
            var ranges=p.Quay.Find("High Pass");
            Expect(ranges && ranges.Find("Folded ranges") && p.Quay.Find("Underground supply line") &&
                p.Quay.Find("Highlands treeline"),"scan covers the connected world");
            var sweep=Resources.Load<Shader>("Harbor/TerrainPulse");
            Expect(sweep && (!graphics || sweep.isSupported) && VisorCheck.Terrain(),"terrain scan and 18-plate projection");
            var glass=Resources.Load<Shader>("Harbor/VisorGlass");
            Expect(glass && (!graphics || glass.isSupported),"visor projection shader");
            var display=p.GetComponent<HarborMenu>().Helmet;
            Expect(!display.Visible,"no projection in external camera");
            Transform panel = skin.bones[21];
            Vector3 shutPosition = panel.localPosition;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.W,Key.H));
            yield return null;
            yield return null;
            Expect(visor.Open && visor.Moving && !visor.Toggle(),"keyboard latch and interlock");
            visor.Advance(.21f);
            Expect(panel.localPosition.z > shutPosition.z+.015f,"clear nose before lifting");
            visor.Advance(1);
            float lift = Quaternion.Angle(panel.localRotation, Quaternion.identity);
            Expect(EyeCheck.Visible(skin,true),"open helmet eyes");
            Expect(!visor.Moving && lift > 44 && lift < 51, "visor half lift");
            float lowest = float.PositiveInfinity;
            Matrix4x4 toHead = skin.bones[4].worldToLocalMatrix * panel.localToWorldMatrix * skin.sharedMesh.bindposes[21];
            for (int i=0; i<fitted.Length; i++)
                if (skinning[i].boneIndex0==21)
                    lowest = Mathf.Min(lowest, toHead.MultiplyPoint3x4(fitted[i]).y);
            Expect(lowest > .088f, "raised edge above both eyes");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.RightShoulder));
            yield return null;
            yield return null;
            Expect(!visor.Open && visor.Moving,"controller retracts visor");
            visor.Advance(1);
            Expect(Vector3.Distance(panel.localPosition,shutPosition)<.0001f,"latch returns to seal");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.W,Key.C));
            yield return null;
            yield return null;
            Expect(suit.Shell==1 && suit.Trim==1,"keyboard shell paint");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.W,Key.G));
            yield return null;
            yield return null;
            Expect(suit.Trim==2 && suit.Shell==1,"keyboard trim paint");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.W));
            for(int i=0;i<12;i++) yield return null;
            Expect(p.transform.position.z>HarborWalk.Spawn.z,"keyboard movement");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));
            yield return null;
            yield return null;
            Expect(p.FirstPerson,"camera switch");
            Expect(display.Visible,"sealed first person projection");
            Expect(EyeCheck.Visible(skin,false),"no eyes in first person");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.DpadDown));
            yield return null;
            yield return null;
            Expect(!display.Powered && display.Visible && !visor.Open,"controller display off, seal intact");
            InputSystem.QueueStateEvent(pad,new GamepadState());
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.F2));
            yield return null;
            yield return null;
            Expect(display.Powered && !visor.Open,"keyboard restarts display");
            p.ChangeVisor();
            visor.Advance(.4f);
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));
            yield return null;
            yield return null;
            Expect(!display.Visible,"drop projection on removal");
            Expect(!suit.Equipped && !visor.Open && !visor.Moving && skin.sharedMesh==mesh &&
                skin.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly,"unequip in first person");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.Start));
            yield return null;
            yield return null;
            Expect(p.Paused,"pause");
            Vector3 saved=p.transform.position;
            var menu=p.GetComponent<HarborMenu>();
            menu.Selection=3;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.South));
            yield return null; yield return null;
            Expect(settings.Visible && p.Paused && !title.Visible && !screen.Sync,"shared pause settings");
            InputSystem.QueueStateEvent(pad,new GamepadState());
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Escape));
            yield return null; yield return null;
            Expect(!settings.Visible && p.Paused && !title.Visible && p.transform.position==saved,"settings back to pause");
            menu.Selection=2;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Enter));
            InputSystem.QueueStateEvent(pad,new GamepadState());
            yield return null;
            yield return null;
            Expect(title.Music.Requested && title.Visible && p.Paused && p.FirstPerson,"return to title");
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Enter));
            yield return null;
            yield return null;
            Expect(!title.Visible && p.FirstPerson && !suit.Equipped &&
                Vector3.Distance(saved,p.transform.position)<.1f && skin.sharedMesh==mesh,"continue from title");
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Escape));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keys,new KeyboardState());
            Vector3 frozen=p.transform.position;
            float pausedTime = p.Clock.Seconds;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));
            yield return null;
            yield return null;
            Expect(!bay.Active && !suit.Equipped && p.Paused,"no remote fitting while paused");
            bay.Step(1);
            Expect(p.transform.position==frozen,"paused approach stays put");
            p.Pause(false);
            NearPad();
            p.ChangeOutfit();
            for(int frame=0;frame<800 && bay.Active;frame++) bay.Step(1/60f,true);
            p.Respawn();
            p.Pause(true);
            frozen=p.transform.position;
            Expect(suit.Equipped && suit.Shell==1 && suit.Trim==2 &&
                skin.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly,"controller fit restores first person and colours");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.DpadRight));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.DpadLeft));
            yield return null;
            yield return null;
            Expect(suit.Shell==2 && suit.Trim==3 && p.Paused,"gamepad paint channels");
            suit.Paint(Armour.Palette.Length,Armour.Palette.Length);
            Expect(suit.Shell==0 && suit.Trim==0,"palette wraps");
            InputSystem.QueueStateEvent(pad,new GamepadState { leftStick=Vector2.right });
            yield return null;
            yield return null;
            Expect(p.transform.position==frozen,"paused movement");
            Expect(p.Clock.Seconds==pausedTime,"pause holds the sky");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.Start));
            yield return null;
            yield return null;
            Expect(!p.Paused,"resume");
            InputSystem.QueueStateEvent(pad,new GamepadState { leftStick=Vector2.right, rightStick=Vector2.right, rightTrigger=1 });
            for(int i=0;i<15;i++) yield return null;
            Expect(p.transform.position.x>frozen.x && p.Yaw>0,"gamepad movement and orbit");
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.South));
            yield return null;
            yield return null;
            for (int j=0;j<80 && p.transform.position.y<frozen.y+.02f;j++) yield return null;
            Expect(p.transform.position.y>frozen.y+.01f,"jump");
            InputSystem.QueueStateEvent(pad,new GamepadState());
            InputSystem.QueueStateEvent(keys,new KeyboardState(Key.V));
            yield return null;
            yield return null;
            Expect(!p.FirstPerson && suit.Equipped &&
                skin.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.On,"armour visible in third person");
            Expect(EyeCheck.Visible(skin,true),"restore eyes in third person");
            InputSystem.RemoveDevice(keys);
            InputSystem.RemoveDevice(pad);
            p.Respawn();
            for(int i=0;i<60;i++) p.Simulate(Vector2.zero,false,false,1/60f);
            Expect(p.Body.isGrounded && Mathf.Abs(p.transform.position.y)<.09f,"solid ground");
            var shoeAudio = p.gameObject.AddComponent<HarborAudio>();
            var heel = p.Rig.Heel(0);
            shoeAudio.Step(heel, .35f, false);
            var sound = GameObject.Find("Shoe contact 0").GetComponent<AudioSource>();
            Vector3 impact = sound.transform.position;
            Expect(sound.spatialBlend == 1 && sound.volume < .23f && sound.clip &&
                Mathf.Abs(impact.y)<.025f && Vector3.Distance(impact,heel)<.055f,"spatial heel strike");
            for (int i=0;i<6;i++) Expect(Resources.Load<AudioClip>("Harbor/Boot"+i),"boot contact");
            Expect(Resources.Load<AudioClip>("Harbor/VisorOpen") && Resources.Load<AudioClip>("Harbor/VisorClose"),
                "servo sounds");
            shoeAudio.Step(heel,1,true,true);
            var boot=GameObject.Find("Shoe contact 1").GetComponent<AudioSource>();
            Expect(boot.spatialBlend==1 && boot.volume>sound.volume &&
                Vector3.Distance(boot.transform.position,impact)<.015f,"boot landing at heel");
            int contacts=0;
            for(int i=0;i<120;i++)
            {
                p.Simulate(Vector2.up,true,false,1/60f);
                if (p.Rig.Contact>=0) contacts++;
            }
            Expect(sound.transform.position == impact,"audio stays at impact");
            Expect(contacts>=5 && contacts<=8,"running contacts");
            Expect(p.transform.position.z>-10,"sprint");
            Vector3 reversal = p.transform.position;
            for(int i=0;i<6;i++) p.Simulate(Vector2.down,true,false,1/60f);
            Expect(p.transform.position.z > reversal.z && Mathf.Abs(Mathf.DeltaAngle(0,p.Heading)) < 55,
                "brake before reversal");
            for(int i=0;i<48;i++) p.Simulate(Vector2.down,true,false,1/60f);
            Expect(p.transform.position.z < reversal.z && Mathf.Abs(Mathf.DeltaAngle(180,p.Heading)) < 5,
                "complete reversal and push off");
            p.Respawn();
            p.Body.enabled=false;
            p.transform.position=new Vector3(10,.1f,-9);
            p.Body.enabled=true;
            for(int i=0;i<180;i++) p.Simulate(Vector2.up,false,false,1/60f);
            for(int i=0;i<50;i++) p.Simulate(Vector2.zero,false,false,1/60f);
            var joints = skin.bones;
            foreach(int ankle in new[]{11,19})
            {
                Transform shoe = joints[ankle];
                bool hit = Physics.Raycast(shoe.position + Vector3.up*.2f,Vector3.down,out var g,.65f,1);
                Expect(hit && g.normal.z < -.15f && Vector3.Dot(shoe.up,g.normal)>.99f,
                    "shoe alignment on ramp");
                Expect(Mathf.Abs(Vector3.Dot(shoe.position - g.point,g.normal)-.098f)<.026f,
                    "planted sole height");
            }
            for(int i=0;i<132;i++) p.Simulate(Vector2.up,true,false,1/60f);
            Expect(Mathf.Abs(p.transform.position.y-3.2f)<.09f,"ramp");
            for(int i=0;i<180;i++) p.Simulate(Vector2.right,true,false,1/60f);
            Expect(p.transform.position.x<20 && p.transform.position.x>18,"deck rail collision");
            for(int i=0;i<30;i++)
            {
                p.Simulate(Vector2.right,true,false,1/60f);
                Expect(p.Rig.Contact<0,"no steps into a wall");
            }
            p.Respawn();
            yield return null;
            // Check anticipation, independent knee lift, extension and recovery.
            for (int outfit=0;outfit<2;outfit++)
            {
                if (suit.Equipped!=(outfit==1)) suit.Toggle();
                p.Respawn();
                for(int i=0;i<18;i++) p.Simulate(Vector2.zero,false,false,1/60f);
                float load=0, tuck=0, impactMax=0, peak=0;
                for(int i=0;i<90;i++)
                {
                    p.Simulate(Vector2.zero,false,i==0,1/60f);
                    var jump=p.Rig.Jump;
                    load=Mathf.Max(load,jump.Load);
                    tuck=Mathf.Max(tuck,jump.Tuck);
                    peak=Mathf.Max(peak,p.transform.position.y);
                    impactMax=Mathf.Max(impactMax,jump.Impact);
                    if (!p.Body.isGrounded) Expect(p.Rig.Contact<0,"silent flight");
                }
                Expect(peak>.92f && load>.65f && tuck>.9f && impactMax>.8f &&
                    p.Body.isGrounded && p.Rig.Jump.Impact<.01f,"jump and settle "+outfit);
            }
            foreach (bool powered in new[]{false, true})
            {
                if (powered!=suit.Equipped) suit.Toggle();
                foreach (int hz in new[]{30,60,120})
                foreach (Vector2 next in new[]{Vector2.zero, Vector2.right, Vector2.down})
                {
                    p.Respawn();
                    float dt=1f/hz;
                    for (int i=0;i<hz;i++) p.Simulate(Vector2.up,true,false,dt);
                    Vector3 start=p.transform.position;
                    float drift=0;
                    for (int i=0;i<hz/2;i++)
                    {
                        p.Simulate(next,true,false,dt);
                        drift=Mathf.Max(drift,p.transform.position.z-start.z);
                    }
                    Vector3 delta=p.transform.position-start;
                    string sample=$"{powered} {hz} Hz {next}";
                    Expect(drift < .34f, "sprint traction "+sample);
                    if (next==Vector2.down) Expect(delta.z<-.2f,"push off after pivot "+sample);
                    if (next==Vector2.right) Expect(delta.x>1.2f,"sharp turn "+sample);
                }
            }
            CityCheck.Run(p,Expect);
            Expect(LandingCheck.Voice(),"fall voice selection and motor pitch");
            Expect(LandingCheck.Gauge(),"hud-05 outline and vertical fill");
            Expect(LandingCheck.Downhill(p),"downhill recovery at rest");
            Expect(LandingCheck.Parts(),"independent armour zones");
            Expect(LandingCheck.Stride(p,false) && LandingCheck.Stride(p,true),"walking and sprint clearance");
            foreach (int hz in new[]{30,60,120})
            {
                Expect(LandingCheck.Drop(p,3,hz,false),"short drop "+hz);
                Expect(LandingCheck.Drop(p,9,hz,false),"surviving fall "+hz);
                Expect(LandingCheck.Drop(p,19,hz,false),"fatal fall and return "+hz);
                Expect(LandingCheck.Drop(p,12,hz,true),"armoured landing "+hz);
            }
            var baked=new Mesh();
            var shell=skin.sharedMesh.GetTriangles(0);
            float stretch=0;
            p.Respawn();
            for (int frame=1; frame<=72; frame++)
            {
                p.Simulate(Vector2.up,true,frame==36,1/60f);
                if (frame%6!=0) continue;
                skin.BakeMesh(baked);
                var posed=baked.vertices;
                for (int i=0;i<shell.Length;i++)
                {
                    int a=shell[i], b=shell[i%3==2 ? i-2 : i+1];
                    stretch=Mathf.Max(stretch,Vector3.Distance(posed[a],posed[b])-Vector3.Distance(fitted[a],fitted[b]));
                }
            }
            Destroy(baked);
            Expect(stretch < .06f, "armour stretch in sprint and jump");
            var sky = p.Clock;
            sky.Advance(HarborClock.Period-sky.Seconds);
            var storm=StormStrike.At(71);
            Expect(storm!=null && StormStrike.At(70.99f)==null && storm.Light(71)>.99f &&
                storm.Light(71.7f)<.02f && storm!=StormStrike.At(88) &&
                StormStrike.Arrival(343)==1 && StormStrike.Arrival(1029)==3 &&
                StormStrike.Gain(65)>StormStrike.Gain(790)*2 &&
                StormStrike.Cutoff(80)>StormStrike.Cutoff(840)*4,"shared flash and directional thunder range");
            float afternoon = RenderSettings.sun.intensity;
            var firstPhase=Shader.GetGlobalVector("_MoonPhase");
            sky.Advance(HarborClock.Period*4);
            Expect(Vector4.Dot(firstPhase,Shader.GetGlobalVector("_MoonPhase"))<-.99f,"lunar phase advances");
            sky.Advance(HarborClock.Period*4);
            Expect(Vector4.Dot(firstPhase,Shader.GetGlobalVector("_MoonPhase"))>.99f,"lunar cycle wraps");
            Expect(sky.Night==0 && afternoon>2, "late afternoon start");
            sky.Advance(39);
            Expect(sky.Night>0 && sky.Night<1, "gradual sunset");
            sky.Advance(120);
            sky.Illuminate(p.Rig);
            Expect(sky.Night==1 && RenderSettings.sun.intensity<afternoon &&
                Shader.GetGlobalVector("_QuayCycle").z==1, "moonlight and suit emitters");
            sky.Advance(120);
            Expect(sky.Night>0 && sky.Night<1, "gradual sunrise");
            sky.Advance(HarborClock.Period-279);
            sky.Illuminate(p.Rig);
            Expect(sky.Night==0 && Mathf.Abs(RenderSettings.sun.intensity-afternoon)<.001f, "daylight returns");
            // Exercise vertical thrust and both turn directions independently
            // of the frame rate and verify the visible mesh, not just the inputs.
            foreach (int hz in new[]{30,60,120})
            {
                p.Respawn();
                if (!suit.Equipped) suit.Toggle();
                if (p.FirstPerson) p.ToggleView();
                var restWrist = joints[8].localPosition;
                p.ToggleFlight();
                for (int frame=0;frame<hz;frame++) p.Simulate(Vector2.zero,false,false,1f/hz,true,false);
                p.RestoreView();
                var fire = skin.transform.Find("Suit exhaust").GetComponent<MeshFilter>();
                var jet = fire.GetComponent<MeshRenderer>().sharedMaterial;
                Expect(jet.shader.name == "Iron Legacy/Exhaust" && (!graphics || jet.shader.isSupported),
                    "flight volume shader");
                Expect(skin.GetBlendShapeWeight(0)>99 && suit.Finish.GetFloat("_JetPower") is >.39f and <.69f, "open hands and restrained climb power");
                CheckDirection(true);
                for (int frame=0;frame<hz;frame++)
                    p.Simulate(hz==60 ? Vector2.left : Vector2.right,false,false,1f/hz);
                p.RestoreView();
                CheckDirection(false);
                p.ToggleFlight();
                for (int frame=0;frame<hz/3;frame++) p.Simulate(Vector2.zero,false,false,1f/hz);
                p.RestoreView();
                Expect(skin.GetBlendShapeWeight(0)==0 && joints[8].localPosition==restWrist &&
                    suit.Finish.GetFloat("_JetPower")==0, "power cut resets fingers, wrists and light");

                void CheckDirection(bool vertical)
                {
                    var box = fire.sharedMesh.vertices;
                    for (int side=0;side<2;side++)
                    {
                        var hand = joints[8+8*side];
                        var sole = -joints[11+8*side].up;
                        var palm = hand.TransformDirection(FlightPose.PalmNormal(side*2-1));
                        Expect(Vector3.Dot(palm,sole)>.99f && palm.y < (vertical ? -.99f : -.5f),
                            "downward palms and matching soles "+hz);
                        int boot = side*8, pad = boot + 16;
                        var bootJet = fire.transform.TransformDirection(box[boot+4]-box[boot]).normalized;
                        var palmJet = fire.transform.TransformDirection(box[pad+4]-box[pad]).normalized;
                        Expect(Vector3.Dot(bootJet,sole)>.999f && Vector3.Dot(palmJet,palm)>.999f,
                            "exhaust follows each emitter "+hz);
                    }
                }
            }
            FlightCheck.Run(p,skin,Expect);
            ThrusterCheck.Run(p,Expect);
            // Flight is suit-gated, momentum-led and returns to the ground controller cleanly.
            p.Respawn();
            if (!suit.Equipped) suit.Toggle();
            p.ToggleFlight();
            Expect(p.Flying, "suit flight engages");
            if (p.FirstPerson) p.ToggleView();
            Vector3 flightStart = p.transform.position;
            for (int i=0;i<90;i++) p.Simulate(Vector2.up,false,false,1/60f,true,false);
            Expect(p.Flying && p.transform.position.y > flightStart.y + 1.2f &&
                p.transform.position.z > flightStart.z + .5f, "powered climb and forward flight");
            Expect(p.Rig.FlightBlend > .99f && joints[0].up.z > .3f, "lean into cruise");
            Expect(joints[4].forward.z > .75f && joints[11].position.z < joints[0].position.z,
                "head faces the course and boots trail behind");
            p.RestoreView();
            var plume = skin.transform.Find("Suit exhaust").GetComponent<MeshRenderer>();
            Expect(plume.enabled && p.View.fieldOfView > 59, "cruise exhaust and camera");
            p.ToggleView();
            p.RestoreView();
            Expect(!plume.enabled && suit.Finish.GetFloat("_JetPower")==0, "no exhaust or spill in first person");
            p.ToggleView();
            p.RestoreView();
            Vector3 bankStart = p.transform.position;
            // Bank at cruise speed so touchdown stays on the quay. FlightCheck exercises full-speed turns in open air.
            for (int i=0;i<45;i++) p.Simulate(Vector2.right,false,false,1/60f,false,false);
            Expect(p.Flying && p.transform.position.x > bankStart.x + .25f, "lateral flight steering");
            Expect(Mathf.DeltaAngle(0, joints[0].localRotation.eulerAngles.z) < -5, "right turn banks suit");
            for (int i=0;i<120;i++) p.Simulate(Vector2.zero,false,false,1/60f,false,false);
            Expect(Mathf.Abs(p.transform.position.y - (bankStart.y + 1.2f)) < 8f, "stabilised flight drift");
            p.ToggleFlight();
            Expect(!p.Flying, "flight disengages");
            for(int i=0;i<150;i++) p.Simulate(Vector2.zero,false,false,1/60f);
            p.RestoreView();
            Expect(p.Rig.FlightBlend == 0 && !plume.enabled && p.Body.isGrounded, "touchdown clears pose and thrust");
            suit.Toggle();
            p.ToggleFlight();
            Expect(!p.Flying, "flight blocked without suit");
            // Cancel with the temporary trouser mesh active. Restart and
            // skip from the same station without leaving a hidden pilot.
            for(int pass=0;pass<2;pass++)
            {
                p.Respawn();
                if(suit.Equipped)p.ChangeOutfit();
                NearPad();
                p.ChangeOutfit();
                for(int i=0;i<1050 && bay.Active && !bay.OnPad;i++)bay.Step(1/60f);
                Expect(bay.OnPad,"repeat gantry walk");
                for(int i=0;i<640;i++)bay.Step(1/60f);
                float progress=bay.Progress;
                p.Pause(true);
                bay.Step(.5f);
                Expect(bay.Active && bay.Progress==progress,"hold gantry during leg contact");
                p.Pause(false);
                if(pass==0)bay.Cancel();
                else bay.Step(1/60f,true);
                Expect(!bay.Active && !skin.forceRenderingOff && suit.Equipped==(pass==1),
                    "restore pilot on cancel and wearable on skip");
            }
            Expect(AudioListener.volume==0,"silent automated player");
            ChatCheck.Run(p,Expect);
            VoiceCheck.Run(p,Expect);
            if(!failed) Debug.Log("TM_SMOKE_PASS "+p.BuildId);
            Application.Quit(failed ? 1 : 0);
        }
    }
}

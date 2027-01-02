using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace Titanium.Harbor
{
    // Bind pose is in metres, +Z forward. Weighted vertices and seams are prepared offline.
    public sealed class WalkerRig
    {
        readonly Transform root;
        readonly FlightPose flight = new();
        internal FlightSurge Surge { get; } = new();
        internal float Roll => flight.Roll;
        SuitJets jets;
        internal int PalmMask;
        public float FlightBlend => flight.Weight;
        public float Cruise => flight.Speed * flight.Weight;
        readonly Vector3[] wristRest = new Vector3[2];
        readonly Transform[] bone = new Transform[22];
        readonly SkinnedMeshRenderer renderer;
        readonly FootPlant[] feet = { new(), new() };
        float pelvisDrop, cycle, elapsed, speed, weight, turn, brake, power;
        public JumpMotion Jump { get; } = new();
        const float Tau = 2 * Mathf.PI;
        public int Contact { get; private set; }
        public float Stride => Mathf.Repeat(cycle * 2, 1);
        public Vector3 Heel(int foot) => bone[11 + 8 * foot].TransformPoint(0, -.098f, -.057f);

        internal Transform[] Bones => bone;
        internal SkinnedMeshRenderer Skin => renderer;

        internal void Brace(float amount)
        {
            bone[0].localPosition=Vector3.Lerp(bone[0].localPosition,new Vector3(0,.94f,-.015f),amount);
            for(int i=0;i<21;i++)
            {
                Quaternion goal=i switch
                {
                    6=>Quaternion.Euler(0,0,-41),14=>Quaternion.Euler(0,0,41),
                    7 or 15=>Quaternion.Euler(-12,0,0),
                    _=>Quaternion.identity
                };
                bone[i].localRotation=Quaternion.Slerp(bone[i].localRotation,goal,amount);
            }
        }
        internal TalkingFace Mouth { get; }
        public Faceplate Visor { get; }
        public Armour Outfit { get; }

        public WalkerRig(Transform player, bool testing)
        {
            root = new GameObject("Walker").transform;
            root.SetParent(player, false);
            Joint(0, -1, "Pelvis", 0, .94f, -.015f);
            Joint(1, 0, "Spine", 0, 1.12f, -.02f);
            Joint(2, 1, "Chest", 0, 1.34f, -.028f);
            Joint(3, 2, "Neck", 0, 1.59f, -.022f);
            Joint(4, 3, "Head", 0, 1.664f, -.003f);
            for (int i = 0; i < 2; i++)
            {
                int k = 5 + 8 * i, s = i * 2 - 1;
                string side = s < 0 ? "Left " : "Right ";
                Joint(k, 2, side+"clavicle", .085f*s, 1.525f, -.027f);
                Joint(k+1, k, side+"arm", .204f*s, 1.49f, -.032f);
                Joint(k+2, k+1, side+"forearm", .239f*s, 1.223f, -.045f);
                Joint(k+3, k+2, side+"hand", .241f*s, .924f, .06f);
                wristRest[i] = bone[k+3].localPosition;
                Joint(k+4, 0, side+"thigh", .098f*s, .936f, -.014f);
                Joint(k+5, k+4, side+"shin", .143f*s, .521f, -.012f);
                Joint(k+6, k+5, side+"ankle", .178f*s, .098f, -.054f);
                Joint(k+7, k+6, side+"toe", .19f*s, .052f, .081f);
            }
            Joint(21,4,"Faceplate",.003f,1.767f,-.007f);
            renderer = root.gameObject.AddComponent<SkinnedMeshRenderer>();
            renderer.sharedMesh = ReadMesh("Walker");
            renderer.bones = bone;
            renderer.rootBone = bone[0];
            renderer.localBounds = new Bounds(Vector3.zero, new Vector3(2.5f, 2.8f, 2.5f));
            var suit = new Material(Resources.Load<Material>("Harbor/Base"));
            suit.mainTexture = Resources.Load<Texture2D>("Harbor/Tailoring");
            suit.SetFloat("_Smoothness", .21f);
            renderer.sharedMaterial = suit;
            // Capture both bind poses before the first animation tick.
            var armour = ReadMesh("Armour");
            Visor = new Faceplate(bone);
            Outfit = new Armour(renderer, armour, testing, Visor);
            CharacterEyes.Attach(renderer, bone[4], suit.mainTexture);
            Mouth=TalkingFace.Create(renderer,bone[4],Outfit,Visor);
        }

        void Joint(int index, int parent, string name, float x, float y, float z)
        {
            Transform t = bone[index] = new GameObject(name).transform;
            t.SetParent(root, false);
            t.localPosition = new Vector3(x,y,z);
            if (parent >= 0) t.SetParent(bone[parent], true);
        }

        Mesh ReadMesh(string resource)
        {
            using var reader = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Harbor/"+resource).bytes));
            int n = reader.ReadInt32(), count = reader.ReadInt32();
            var positions = new Vector3[n];
            var normals = new Vector3[n];
            var uv = new Vector2[n];
            var weights = new BoneWeight[n];
            var triangles = new int[count];
            var bind = new Matrix4x4[bone.Length];
            for (int i = 0; i < n; i++)
            {
                positions[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                normals[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()).normalized;
                uv[i] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            }
            for (int i = 0; i < n; i++)
                weights[i] = new BoneWeight {
                    boneIndex0 = reader.ReadByte(), boneIndex1 = reader.ReadByte(),
                    boneIndex2 = reader.ReadByte(), boneIndex3 = reader.ReadByte(),
                    weight0 = reader.ReadByte()/255f, weight1 = reader.ReadByte()/255f,
                    weight2 = reader.ReadByte()/255f, weight3 = reader.ReadByte()/255f
                };
            for (int i = 0; i < count; i++) triangles[i] = reader.ReadInt32();
            for (int i = 0; i < bone.Length; i++) bind[i] = bone[i].worldToLocalMatrix * root.localToWorldMatrix;
            bool armour = resource=="Armour";
            int first = armour ? reader.ReadInt32() : 0;
            Armholes.Open(armour,ref positions,ref normals,ref uv,ref weights,ref triangles,ref first);
            if (armour)
            {
                MachineLining.Cut(ref positions,ref normals,ref uv,ref weights,ref triangles,ref first);
            }
            var seam=new LipSeam();
            seam.Cut(ref positions,ref normals,ref uv,ref weights,ref triangles,first);
            n=positions.Length;
            count=triangles.Length;
            var mesh = new Mesh { name = resource, indexFormat = IndexFormat.UInt32,
                vertices = positions, normals = normals, uv = uv, triangles = triangles, bindposes = bind, boneWeights = weights };
            // Armour appends the first head index after the triangle stream.
            // Its second submesh uses the original face texture and lighting.
            if (resource == "Armour")
            {
                // The lining follows the undeformed surface through skinning and visor travel.
                // The fourth channel tags the existing inside faces of the
                // moving plate. Positions, normals, indices and weights stay shared.
                var rest=new Vector4[n];
                for(int i=0;i<n;i++)
                {
                    rest[i]=positions[i];
                    if(uv[i].x<-.5f && weights[i].boneIndex0==HelmetInterior.Joint)
                        rest[i].w=1;
                }
                mesh.SetUVs(1, rest);
                mesh.subMeshCount = 2;
                mesh.SetTriangles(triangles, 0, first, 0);
                mesh.SetTriangles(triangles, first, count-first, 1);
            }
            mesh.RecalculateTangents();
            if(armour) FlightPose.FitGloves(mesh);
            seam.Shapes(mesh);
            return mesh;
        }

        public void Show(bool visible) => renderer.shadowCastingMode = visible ?
            ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly;

        public void HideThrust() => jets?.Hide();
        HelmetBubbles bubbles;
        SurfaceWake wake;
        public void ReleaseThrust() { jets?.Release(); bubbles?.Release(); wake?.Release(); }

        public void DrawThrust(Transform camera,bool peer=false,bool inside=false)
        {
            wake??=new SurfaceWake(peer);
            wake.Step(root.parent.position,Outfit.Equipped,FlightBlend>.36f,Mathf.Min(.05f,Time.deltaTime));
            bool vent=Outfit.Equipped && bone[4].position.y<HarborWalk.Sea-.11f;
            if(vent && bubbles==null && SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null) bubbles=new HelmetBubbles();
            bubbles?.Draw(camera,bone[4],vent,Mathf.Min(.05f,Time.deltaTime),inside && !peer);
            // Leave the jets dark until the outlets have unfolded clear of the legs.
            float plume = Mathf.InverseLerp(.57f,1,FlightBlend);
            if (plume < .01f || !Outfit.Equipped || renderer.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
            {
                jets?.Hide();
                return;
            }
            jets ??= new SuitJets(root,bone,Outfit.Finish,peer);
            jets.Draw(camera, plume, Cruise, flight.Throttle, elapsed, flight.Correction, Surge,PalmMask);
        }

        public void Reset()
        {
            pelvisDrop = cycle = elapsed = speed = weight = turn = brake = 0;
            power = Outfit.Equipped ? 1 : 0;
            Jump.Reset();
            flight.Reset();
            Surge.Reset();
            jets?.Hide();
            foreach (var foot in feet) foot.Release();
            Animate(Vector3.zero, true, 0, 0, 0, 0, 0);
        }

        internal Vector3 Motion { get; private set; }
        internal float Vertical { get; private set; }
        internal float Cycle => cycle;
        internal float PaddlePhase=>elapsed*4.45f;
        public void Animate(Vector3 move, bool grounded, float vertical, float dt,
            float heading, float yawRate, float braking, float flightBank = 0, bool flying = false, float? phaseOverride = null)
        {
            // Ground adhesion is a separate jump input, never part of stride speed.
            Motion=move;
            Vertical=vertical;
            elapsed += dt;
            root.rotation = Quaternion.Euler(0, heading, 0);
            power = Mathf.MoveTowards(power,Outfit.Equipped ? 1 : 0,dt*5);
            float response = 1 - Mathf.Exp((-16 + 4*power) * dt);
            float forwardSpeed = Vector3.Dot(move, root.forward);
            float pivot = Mathf.Clamp01(Mathf.Abs(yawRate) / 400);
            float pace = Mathf.Max(move.magnitude, pivot * 1.23f);
            // Settle the stance promptly once the controller has stopped.
            if (grounded && pace < speed) response = 1 - Mathf.Exp(-26 * dt);
            speed = Mathf.Lerp(speed, pace, response);
            weight = Mathf.Lerp(weight, Mathf.SmoothStep(0, 1, speed / 1.24f), response);
            Jump.Step(root,grounded,vertical,cycle,speed,power,dt);
            float air = Jump.Flight;
            float landing = Jump.Impact;
            float bend = Jump.Load;
            turn = Mathf.Lerp(turn, Mathf.Clamp(yawRate / 400, -1, 1), response);
            brake = Mathf.Lerp(brake, braking, response);

            float run = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.1f, 5.55f, speed));
            float stride = Mathf.Lerp(Mathf.Lerp(.87f, 1.5f, Mathf.Clamp01(pace / 1.83f)), 3.18f, run) * (1+.032f*power);
            // Slower cadence at the same road speed. Fade back to the sprint
            // cycle before running, and keep turning in place on short steps.
            float walk=(1-run)*(1-air)*(1-pivot);
            stride+=walk*(.12f+.065f*power)*Mathf.Clamp01(forwardSpeed/1.83f);
            float previous = cycle;
            cycle = phaseOverride ?? Mathf.Repeat(cycle + dt * Mathf.Min(2.05f, pace / stride) * (grounded ? 1 : 0), 1);
            Contact = -1;
            if (grounded && move.sqrMagnitude > .06f && air < .16f)
            {
                if (previous < .5f && cycle >= .5f) Contact = 1;
                else if (cycle < previous) Contact = 0;
            }

            float drive = weight * Mathf.Lerp(.26f, 1, Mathf.InverseLerp(0, 1.45f, forwardSpeed));
            float breath = Mathf.Sin(2.13f * elapsed)*(1-.72f*power);
            float swing = Mathf.Cos(Tau * cycle) * drive * (1-.44f*power)*(1-.77f*air);
            // Carry the weight over the planted leg without rolling the pelvis
            // across the centreline as the cadence picks up.
            float sway = Mathf.Sin(Tau * (cycle + .07f*run)) * weight * (1-.28f*power)*(1-air)*(1-.57f*run);
            float rise = Mathf.Cos(2 * Tau * (cycle - .035f - .092f * run));
            float sink = Mathf.Lerp(.031f, .051f, run) + rise * Mathf.Lerp(.015f, .029f, run);
            float height = .927f + .0035f * breath - weight * sink - .043f * brake - (.103f+.018f*power)*landing
                - .073f*bend - power*(.008f+.008f*weight*rise) + air*.018f;
            float lean = turn * (4 + 7 * run)*(1-.27f*power);
            float idle = Mathf.Sin(elapsed * 1.23f) * (1 - weight)*(1-.85f*power);
            bone[0].localPosition = new Vector3(-.023f * sway + .009f * idle, height, -.015f - .033f * brake - .037f*(landing+bend));
            bone[0].localRotation = Quaternion.Euler(0, 6 * swing + 3 * turn, -2.4f * sway - .18f * lean);
            bone[1].localRotation = Quaternion.Euler(drive * (3 + run * 10) - 6 * brake + 14*landing+12*bend + (9-4*run)*Jump.Tuck + 2*power,
                -8 * swing + 6 * turn, 3 * sway - .5f * lean);
            bone[2].localRotation = Quaternion.Euler(-.8f * breath + 3 * air, -7 * swing + 6 * turn + idle,
                -1.3f * sway - .32f * lean);
            bone[3].localRotation = Quaternion.Euler(-8 * run, 4 * swing + 6 * turn, .3f * lean);
            bone[4].localRotation = Quaternion.Euler(.76f * breath - 3 * run, 4 * swing + 7 * turn + 3 * idle, .24f * lean);

            // Extra ground drive comes from a stable pelvis and a forward
            // incline through the lower spine. Leave flight poses independent.
            if (grounded)
            {
                bone[0].localRotation *= Quaternion.Euler(0,-(1+1.5f*run)*swing,0);
                bone[1].localRotation *= Quaternion.Euler(2*drive*run,0,0);
            }

            // Transfer weight towards the support foot. The hips lead the
            // shoulder girdle, then the neck cancels most of the rotation.
            float gait=walk*drive*(1-landing);
            float phaseAngle=Tau*cycle;
            float load=Mathf.Cos(2*phaseAngle-.91f);
            float hips=Mathf.Cos(phaseAngle-.18f)*gait;
            float chest=Mathf.Cos(phaseAngle-.49f)*gait;
            float shift=Mathf.Sin(phaseAngle-.31f)*gait;
            bone[0].localPosition+=new Vector3(-shift*(.01f+.01f*power),
                gait*(.003f-.005f*power-(.003f+.006f*power)*load),-.008f*gait*load);
            bone[0].localRotation*=Quaternion.Euler(0,2.1f*hips,-1.05f*shift);
            bone[1].localRotation*=Quaternion.Euler((.61f+power)*gait*load,-1.5f*hips,1.35f*shift);
            bone[2].localRotation*=Quaternion.Euler(-1.2f*gait,-2.7f*chest,.8f*shift);
            bone[3].localRotation*=Quaternion.Euler(-.65f*gait*load,1.22f*chest,-.7f*shift);
            bone[4].localRotation*=Quaternion.Euler(.45f*gait,1.25f*chest,-.31f*shift);

            float drop = 0;
            // Shoulder and elbow trails are offset from heel strike. Hands clear the hem at mid-swing.
            for (int i = 0; i < 2; i++)
            {
                int s = i * 2 - 1, k = 5 + 8 * i;
                float phase = Mathf.Repeat(cycle + i * .5f, 1);
                float counter = Mathf.Cos(Tau * (phase + .019f)) * drive;
                float follow = Mathf.Cos(Tau * (phase - .047f)) * drive;
                float lift = (2 + 3*weight + 3*power + 4*brake + air*(14-5*power)) * s;
                // A powered shoulder spends longer at the limits of travel, while
                // the elbow follows it through a shorter, more deliberate arc.
                counter = Mathf.Lerp(counter, counter*(1.26f-.26f*counter*counter), power);
                float arm = counter*(19+14*run)*(1-.19f*power) + run*6 + weight*3 + breath;
                float elbow = -3-weight*10-run*44 + follow*(4+run*4)*(1-.6f*power) - 5*power;
                float lead = s*Jump.Lead*Jump.Forward;
                float reach = Mathf.Lerp(16,-31,Jump.Rise) + lead*(26+12*Jump.Tuck) - 9*Jump.Tuck;
                if (grounded)
                {
                    arm += counter*(6*run-1)*(1-.19f*power);
                    elbow += run*(4*follow*(1-.6f*power)-2);
                }
                float trail=Mathf.Sin(Tau*(phase-.07f));
                arm+=gait*(counter*(1.7f-5.6f*power)+trail*3.8f-1.4f);
                elbow+=gait*(3.4f*trail+2.2f*follow+3.1f-4.4f*power);
                lift+=s*gait*(power*2.1f-1.25f);
                arm = Mathf.Lerp(arm,reach,air) + 23*bend + 13*landing;
                elbow = Mathf.Lerp(elbow,-22-22*Jump.Tuck+lead*14,air) - 8*landing;
                bone[k].localRotation = Quaternion.Euler(0, 3*s*counter, s*(.68f*breath+1.8f*run));
                bone[k+1].localRotation = Quaternion.Euler(arm,s*(2-6*run),lift);
                bone[k+2].localRotation = Quaternion.Euler(elbow,0,0);
                bone[k+3].localPosition = wristRest[i];
                bone[k+3].localRotation = Quaternion.Euler((4*follow-2)*(1-.85f*power),-5*s,-s*2);

                float settle=Mathf.Cos(2*phaseAngle-1.39f);
                bone[k].localRotation*=Quaternion.Euler(0,s*1.6f*trail*gait,
                    s*gait*(1.4f*follow-(.95f+1.55f*power)*settle));
                bone[k+3].localRotation*=Quaternion.Euler(5.1f*trail*gait*(1-.68f*power),
                    s*3.4f*follow*gait,-s*gait*(1.7f+2.3f*power));

                drop = Mathf.Max(drop, feet[i].Pose(root, bone[k+4], bone[k+5], bone[k+6], s,
                    phase, weight, drive, stride, run, Jump, power, grounded, pivot));
            }
            // A downhill supporting leg can run out of reach. Lower both hips before
            // solving either leg and ease back up once the shoe leaves the surface.
            pelvisDrop = Mathf.Max(drop, Mathf.MoveTowards(pelvisDrop, 0, dt * .62f));
            bone[0].localPosition -= Vector3.up * pelvisDrop;
            for (int i = 0; i < 2; i++)
            {
                int k = 9 + 8 * i;
                feet[i].Apply(root, bone[k], bone[k+1], bone[k+2], bone[k+3]);
            }
            if (flying) Surge.Measure(move,dt,elapsed);
            flight.Apply(bone, move, flying, flightBank, grounded, dt, elapsed, Surge);
            if (Outfit.Equipped) renderer.SetBlendShapeWeight(0, 100 * Mathf.Clamp01(FlightBlend / .57f));
        }
    }
}

using UnityEngine;
using UnityEngine.Rendering;

namespace Titanium.Harbor
{
    // Four bounded volumes in one draw. Each vertex carries the camera and
    // surface coordinates in its own nozzle frame for the exhaust shader.
    sealed class SuitJets
    {
        const int Count = 4, Sparks = 12;
        const int Boxes = 8 * Count, Ring = 112;
        internal const int Wind = 36;
        const int Quads = Count*Sparks + Ring + Wind, Vertices = Boxes + 4*Quads;
        readonly Mesh mesh;
        readonly Texture2D noise;
        readonly Material material, finish;
        readonly MeshRenderer renderer;
        readonly Vector3[] points = new Vector3[Vertices];
        readonly Vector4[] eyes = new Vector4[Vertices];
        readonly Vector4[] lights = new Vector4[Count];
        readonly Vector3[] mouths=new Vector3[Count], axes=new Vector3[Count];
        readonly Transform[] bones;
        readonly Transform root;
        readonly JetStreams streams;

        public SuitJets(Transform parent, Transform[] joints, Material armour,bool peer)
        {
            root = parent;
            if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Null)streams=new JetStreams(root,peer);
            bones = joints;
            finish = armour;
            var go = new GameObject("Suit exhaust");
            go.transform.SetParent(root, false);
            go.layer = root.gameObject.layer;
            renderer = go.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.enabled = false;

            // A small, tileable field shared by all four jets. Leave game RNG alone.
            noise = new Texture2D(64,64,TextureFormat.RGBA32,false,true);
            var bytes = new byte[64*64*4];
            new System.Random(2261).NextBytes(bytes);
            noise.LoadRawTextureData(bytes);
            noise.Apply(false,true);
            material = renderer.sharedMaterial = new Material(Resources.Load<Shader>("Harbor/Exhaust")) { mainTexture=noise };
            mesh = go.AddComponent<MeshFilter>().sharedMesh = new Mesh { name="Thrust" };
            mesh.MarkDynamic();
            var local = new Vector3[points.Length];
            int[] box = {
                0,2,1, 1,2,3, 4,5,6, 5,7,6, 0,4,2, 2,4,6,
                1,3,5, 3,7,5, 0,1,4, 1,5,4, 2,6,3, 3,6,7
            };
            var indices = new int[Count*box.Length + 6*Quads];
            for (int i=0;i<Count;i++)
            {
                for (int j=0;j<8;j++) local[8*i+j] = Corner(j);
                for (int j=0;j<box.Length;j++) indices[i*box.Length+j] = 8*i+box[j];
            }
            for (int i=0;i<Quads;i++)
            {
                int v=Boxes+4*i, t=Count*box.Length+6*i;
                local[v]=new Vector3(-1,-1); local[v+1]=new Vector3(-1,1);
                local[v+2]=new Vector3(1,1); local[v+3]=new Vector3(1,-1);
                indices[t]=v; indices[t+1]=v+1; indices[t+2]=v+2;
                indices[t+3]=v; indices[t+4]=v+2; indices[t+5]=v+3;
            }
            mesh.vertices=points;
            mesh.SetUVs(0,local);
            mesh.triangles=indices;
        }

        static Vector3 Corner(int j) => new Vector3((j&1)==0 ? -3 : 3,
            (j&2)==0 ? -3 : 3, j<4 ? -.12f : 1);

        public void Release()
        {
            streams?.Release();
            Object.Destroy(mesh);
            Object.Destroy(material);
            Object.Destroy(noise);
        }

        public void Hide()
        {
            streams?.Hide();
            renderer.enabled = false;
            finish.SetFloat("_JetPower",0);
        }

        public void Draw(Transform camera, float weight, float speed, float load, float time, float correction, FlightSurge surge,int occupied=0)
        {
            renderer.enabled = true;
            var viewer = root.InverseTransformPoint(camera.position);
            float strength = weight * (.27f + .14f*load + .75f*surge.Power + .36f*surge.Pulse);
            for (int i=0;i<Count;i++)
            {
                bool boot = i < 2;
                int s = i%2*2-1;
                var joint = FlightPorts.Joint(bones,i);
                var offset = FlightPorts.Offset(boot,s);
                var nozzle = joint.TransformPoint(offset);
                var axis = boot ? -joint.up : joint.TransformDirection(FlightPose.PalmNormal(s));
                var frame = Quaternion.LookRotation(axis, boot ? joint.forward : -joint.up);
                // Let the high side carry the roll-in, then reverse the
                // differential to arrest it as the shoulders settle.
                float trim = Mathf.Clamp(-s * correction,-1,1);
                float pulse = 1 + (boot ? .11f : .19f)*trim + .035f*Mathf.Sin(time*31+i*2.7f) + .021f*Mathf.Sin(time*53+i);
                float length = (.33f + .29f*load + .21f*speed + .88f*surge.Power) * (boot ? 1 : .61f) * weight * pulse;
                length *= 1 + .36f*surge.Flow + .52f*(boot ? surge.Kick : surge.Push);
                float radius = (boot ? .075f : .046f) * (.68f+.10f*load+.31f*surge.Power+.19f*surge.Pulse) * Mathf.Sqrt(weight);
                Vector3 eye = Quaternion.Inverse(frame) * (camera.position - nozzle);
                var view = new Vector4(eye.x/radius, eye.y/radius, eye.z/length, i);
                var light = nozzle + axis * (.052f * weight);
                lights[i] = new Vector4(light.x,light.y,light.z,boot ? 1 : .64f);

                var centre = root.InverseTransformPoint(nozzle);
                var basis = Quaternion.Inverse(root.rotation)*frame;
                mouths[i]=centre;
                bool wet=nozzle.y<HarborWalk.Sea;
                bool firing=!boot && (occupied&(1<<(i-2)))!=0;
                streams?.Submit(i,camera,nozzle,axis,length,firing?0:surge.Power,strength,wet);
                if(wet || firing)
                {
                    lights[i].w=0;
                    length=radius=0;
                }
                axes[i]=basis*Vector3.forward*length;
                for (int j=0;j<8;j++)
                {
                    Vector3 c = Corner(j);
                    points[8*i+j] = centre + basis * new Vector3(c.x*radius,c.y*radius,c.z*length);
                    eyes[8*i+j] = view;
                }

                // Fast, thin fragments of the hot boundary layer. Stagger
                // lifetimes so that each stream breaks up independently.
                for (int j=0;j<Sparks;j++)
                {
                    int id = i*Sparks+j;
                    float age = time*(2.7f + .07f*j) + id*.618034f;
                    float t = Mathf.Repeat(age,1);
                    float angle = id*2.4f + Mathf.Floor(age)*1.83f;
                    var radial = basis*new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0);
                    var drift = basis*Vector3.forward*length + radial*radius*(.5f+.17f*j);
                    var location = centre + radial*(radius*.66f) + drift*(.11f+.87f*t);
                    var sight = viewer - location;
                    var across = Vector3.Cross(sight, drift).normalized * (radius*.058f);
                    var trail = axes[i] * (.017f+.013f*t);
                    int v=Boxes+4*id;
                    points[v]=location-across-trail; points[v+1]=location-across+trail;
                    points[v+2]=location+across+trail; points[v+3]=location+across-trail;
                    var intensity = new Vector4(strength*4*t*(1-t),0,0,-1);
                    for (int k=0;k<4;k++) eyes[v+k]=intensity;
                }
            }
            DrawWake(viewer,surge,time,weight);
            mesh.vertices=points;
            mesh.SetUVs(1,eyes);
            mesh.RecalculateBounds();
            material.SetVector("_Flow",new Vector4(time, strength, load, 0));
            finish.SetVectorArray("_JetLights",lights);
            finish.SetFloat("_JetPower",strength);
        }

        // Keep the shoulder shock ring separate from the four hot trails.
        // Even the longest streaks share the moving outlet's own axis.
        void DrawWake(Vector3 eye, FlightSurge surge, float time, float weight)
        {
            int first = Count*Sparks;
            float wave = surge.Wave;
            for (int i=0;i<Ring+Wind;i++)
            {
                bool ring = i < Ring;
                float angle = ring ? i*(2*Mathf.PI/Ring) : i*2.399963f;
                var radial = new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0);
                var centre = Vector3.up*.98f;
                float light, width;
                Vector3 trail;
                if (ring)
                {
                    float r = .38f + 1.84f*wave;
                    float curl = Mathf.Sin(angle*7+wave*9);
                    centre += radial*(r+.041f*curl)
                        + Vector3.forward*(.44f-2.8f*wave+.036f*Mathf.Sin(angle*5));
                    trail = new Vector3(-radial.y,radial.x,0)*(.143f*r);
                    width = (.043f + .21f*wave)*(1+.24f*curl);
                    light = surge.Pulse*(.090f+.056f*Mathf.Sin(angle*5+wave*6)+.032f*Mathf.Cos(angle*13));
                }
                else
                {
                    float t = Mathf.Repeat(time*(1.85f+.17f*(i%5))+i*.75488f,1);
                    int port=i%Count;
                    Vector3 axis=axes[port];
                    Vector3 edge=Vector3.Cross(axis,radial).normalized;
                    centre=mouths[port]+axis*(.61f+t*(.52f+.39f*surge.Flow))
                        +edge*(port<2?.043f:.025f)*(.6f+.09f*(i%7));
                    trail=axis*(.053f+.009f*(i%6)+.068f*surge.Flow);
                    width=(port<2?.006f:.004f)*(1+.75f*surge.Flow);
                    light=lights[port].w>0?t*(1-t)*(.46f+1.14f*surge.Flow+1.25f*surge.Pulse):0;
                }
                var across = Vector3.Cross(eye-centre,trail).normalized * width;
                int v = Boxes+4*(first+i);
                points[v]=centre-across-trail; points[v+1]=centre-across+trail;
                points[v+2]=centre+across+trail; points[v+3]=centre+across-trail;
                for(int k=0;k<4;k++) eyes[v+k]=new Vector4(light*weight,0,0,-1);
            }
        }
    }
}

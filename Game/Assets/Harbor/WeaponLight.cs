using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Titanium.Harbor
{
    // Stream all arcs, tracer sections, impact flecks and halos through one
    // additive mesh. World-space points stay behind as the shooter moves.
    internal sealed class WeaponLight
    {
        readonly Transform eye;
        readonly GameObject root=new("Suit discharge");
        readonly Mesh mesh=new(){name="Discharge ribbons"};
        readonly Material glow=new(Resources.Load<Shader>("Harbor/Discharge"));
        readonly MeshRenderer draw;
        readonly List<Vector3> points=new(1024),uv=new(1024);
        readonly List<Color> colors=new(1024);
        readonly List<int> indices=new(1536);
        readonly Transform[] guns=new Transform[2];
        readonly Transform shell;
        SkinnedMeshRenderer sleeves;
        Mesh armMesh;
        readonly AudioSource source;
        readonly AudioClip[] clips=new AudioClip[5];
        readonly Light spill;
        readonly Trail[] recent=new Trail[30];
        static readonly Color Blue=new(.055f,.54f,1.7f,.85f),Gold=new(1.65f,.48f,.05f,.92f);
        int next;
        float clock;
        Vector3 previous;
        bool flying;
        struct Trail { internal Vector3 a,b;internal float age,duration,width;internal bool spark; }

        public WeaponLight(Camera view,bool peer)
        {
            eye=view.transform;
            steel.color=new Color(.25f,.32f,.39f);
            steel.SetFloat("_Smoothness",.57f);
            steel.SetFloat("_Metallic",.78f);
            mesh.MarkDynamic();
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            draw=root.AddComponent<MeshRenderer>();
            draw.sharedMaterial=glow;
            draw.shadowCastingMode=ShadowCastingMode.Off;
            draw.receiveShadows=false;
            source=new GameObject("Weapon effects").AddComponent<AudioSource>();
            source.transform.SetParent(root.transform,false);
            source.spatialBlend=peer?1:.38f;
            source.minDistance=5;source.maxDistance=110;
            GameMix.Level(source,peer?.39f:.31f);
            spill=new GameObject("Muzzle light").AddComponent<Light>();
            spill.transform.SetParent(root.transform,false);
            spill.range=3;spill.shadows=LightShadows.None;
            for(int i=0;i<2;i++)
            {
                guns[i]=Part("Wrist pod",root.transform,pod);
                for(int j=0;j<3;j++)
                {
                    float a=j*2*Mathf.PI/3;
                    var tube=Part("Rotary tube",guns[i],pod);
                    tube.localPosition=new Vector3(.32f*Mathf.Cos(a),.32f*Mathf.Sin(a),.64f);
                    tube.localScale=new Vector3(.37f,.37f,.62f);
                }
            }
            shell=Part("Micro missile",root.transform,rocket);
            shell.localScale=new Vector3(.095f,.095f,.53f);
            Hide();
        }

        readonly Material steel=new(Resources.Load<Material>("Harbor/Base"));
        readonly Mesh pod=Turn(false),rocket=Turn(true);

        // A stepped casing with raised bands and a recessed bore. The forward
        // axis is local Z. Only the two profiles are shared across the parts.
        static Mesh Turn(bool pointed)
        {
            Vector2[] rings=pointed?new Vector2[]{new(0,-.43f),new(.31f,-.43f),new(.46f,-.5f),
                new(.5f,-.43f),new(.5f,-.36f),new(.42f,-.35f),new(.42f,.21f),new(.37f,.3f),new(0,.5f)}:
                new Vector2[]{new(0,-.5f),new(.37f,-.5f),new(.5f,-.4f),new(.5f,-.28f),new(.43f,-.25f),
                new(.43f,.19f),new(.5f,.21f),new(.5f,.29f),new(.42f,.32f),new(.42f,.47f),new(.37f,.50f),
                new(.26f,.50f),new(.24f,.32f),new(0,.32f)};
            const int sides=12;
            Vector3[] v=new Vector3[rings.Length*sides];
            int[] triangles=new int[(rings.Length-1)*sides*6];
            for(int i=0;i<v.Length;i++)
            {
                var ring=rings[i/sides];
                float a=(i%sides)*Mathf.PI*2/sides;
                v[i]=new Vector3(Mathf.Cos(a)*ring.x,Mathf.Sin(a)*ring.x,ring.y);
                if(i>=v.Length-sides)continue;
                int j=i%sides==sides-1?i+1-sides:i+1;
                triangles[i*6]=i;triangles[i*6+1]=j;triangles[i*6+2]=i+sides;
                triangles[i*6+3]=i+sides;triangles[i*6+4]=j;triangles[i*6+5]=j+sides;
            }
            var result=new Mesh{name="Machined casing",vertices=v,triangles=triangles};
            result.RecalculateNormals();
            return result;
        }
        Transform Part(string name,Transform parent,Mesh form)
        {
            var part=new GameObject(name);
            part.AddComponent<MeshFilter>().sharedMesh=form;
            part.AddComponent<MeshRenderer>().sharedMaterial=steel;
            part.transform.SetParent(parent,false);
            return part.transform;
        }

        // The normal first-person body casts shadows only. Keep the actual
        // animated hand and gauntlet triangles visible at the emitters.
        internal void Arms(WalkerRig rig)
        {
            if(!sleeves)
            {
                var armour=rig.Outfit.Plates;
                var weights=armour.boneWeights;
                var tris=armour.GetTriangles(0);
                int count=0;
                bool Arm(int i)=>weights[i].boneIndex0 is 6 or 7 or 8 or 14 or 15 or 16;
                for(int i=0;i<tris.Length;i+=3)
                {
                    if(!Arm(tris[i]) || !Arm(tris[i+1]) || !Arm(tris[i+2]))continue;
                    for(int j=0;j<3;j++)tris[count++]=tris[i+j];
                }
                armMesh=Object.Instantiate(armour);
                armMesh.subMeshCount=1;
                armMesh.SetTriangles(tris,0,count,0);
                var arms=new GameObject("First person gauntlets"){layer=rig.Skin.gameObject.layer};
                arms.transform.SetParent(rig.Skin.transform,false);
                sleeves=arms.AddComponent<SkinnedMeshRenderer>();
                sleeves.sharedMesh=armMesh;
                sleeves.sharedMaterial=rig.Outfit.Finish;
                sleeves.bones=rig.Bones;
                sleeves.rootBone=rig.Skin.rootBone;
                sleeves.localBounds=rig.Skin.localBounds;
                sleeves.shadowCastingMode=ShadowCastingMode.Off;
            }
            sleeves.enabled=true;
            sleeves.SetBlendShapeWeight(0,rig.Skin.GetBlendShapeWeight(0));
        }

        public void Begin(float dt)
        {
            clock+=dt;
            if(sleeves)sleeves.enabled=false;
            points.Clear();uv.Clear();colors.Clear();indices.Clear();
            spill.enabled=false;
            for(int i=0;i<2;i++)if(guns[i].gameObject.activeSelf)guns[i].gameObject.SetActive(false);
            shell.gameObject.SetActive(false);
            for(int i=0;i<recent.Length;i++)
            {
                ref Trail t=ref recent[i];
                if(t.duration<=0)continue;
                t.age+=dt;
                if(t.age>=t.duration){t.duration=0;continue;}
                float f=t.age/t.duration;
                Color c=Gold;c.a*=1-f;
                if(t.spark)
                {
                    Vector3 tip=t.a+t.b*f+Vector3.down*f*f*.6f;
                    Line(tip,tip-.09f*t.b,t.width*(1-f),c);
                }
                else Line(Vector3.Lerp(t.a,t.b,f*.8f),t.b,t.width,c);
            }
        }

        public void Fade(float dt)
        {
            if(sleeves)sleeves.enabled=false;
            if(!draw.enabled)return;
            Begin(dt);End();
        }

        public void End()
        {
            flying=shell.gameObject.activeSelf;
            draw.enabled=points.Count!=0;
            if(!draw.enabled)return;
            mesh.Clear(false);
            mesh.SetVertices(points);
            mesh.SetUVs(0,uv);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0,true);
        }

        void Quad(Vector3 a,Vector3 b,Vector3 width,Color c,bool radial)
        {
            int k=points.Count;
            points.Add(a-width);points.Add(a+width);points.Add(b+width);points.Add(b-width);
            float f=radial?1:0,z=radial?0:(a-b).magnitude;
            uv.Add(new(-1,-f,0));uv.Add(new(1,-f,0));uv.Add(new(1,f,z));uv.Add(new(-1,f,z));
            for(int i=0;i<4;i++)colors.Add(c);
            indices.Add(k);indices.Add(k+1);indices.Add(k+2);
            indices.Add(k);indices.Add(k+2);indices.Add(k+3);
        }
        void Line(Vector3 a,Vector3 b,float width,Color c)
        {
            var normal=Vector3.Cross(eye.position-a,b-a).normalized;
            if(normal.sqrMagnitude<.5f)normal=eye.right;
            Quad(a,b,normal*width,c,false);
        }
        void Glow(Vector3 at,float r,Color c)
        {
            Quad(at-eye.up*r,at+eye.up*r,eye.right*r,c,true);
        }
        void Illuminate(Vector3 at,Color tint,float value)
        {
            spill.enabled=true;spill.transform.position=at;
            spill.intensity=value;spill.color=tint;
        }
        public void Charge(Vector3 at,float f)
        {
            Illuminate(at,Blue,2*f);
            Glow(at,.14f+.33f*f,Blue);
            for(int i=0;i<8;i++)
            {
                float a=clock*7+i*.7854f;
                Vector3 offset=(eye.right*Mathf.Sin(a)+eye.up*Mathf.Cos(a))*(.19f-.1f*f);
                Line(at+offset,at+offset*.58f,.015f,Blue);
            }
        }
        public void Beam(Vector3 at,Vector3 end,bool core,bool hit)
        {
            float r=core?.39f:.135f;
            var c=core?new Color(.24f,.76f,1.65f,1.25f):Blue;
            Line(at,end,r,c);
            if(core)
            {
                Vector3 dir=(end-at).normalized;
                Vector3 across=Vector3.Cross(dir,eye.up).normalized;
                Vector3 high=Vector3.Cross(dir,across);
                float length=Mathf.Min(7,(end-at).magnitude);
                for(int i=0;i<3;i++)
                {
                    float t=Mathf.Repeat(clock*3.4f+i/3f,1);
                    float radius=.06f+.19f*t;
                    Vector3 centre=at+dir*t*length;
                    Vector3 prev=centre+across*radius;
                    for(int j=1;j<=20;j++)
                    {
                        float angle=j*Mathf.PI*.1f;
                        var p=centre+(across*Mathf.Cos(angle)+high*Mathf.Sin(angle))*radius;
                        Line(prev,p,.038f*(1-t),Blue);prev=p;
                    }
                }
            }
            Glow(at,r*1.64f,c);
            Illuminate(at,c,core?4:1.3f);
            if(!hit)return;
            end+=(at-end).normalized*.045f;
            Glow(end,r*3.6f,c);
            for(int i=0;i<9;i++)
            {
                float t=Mathf.Repeat(i*.618f+clock*4,1),a=i*2.39f+Mathf.Floor(clock*4+i*.618f);
                var p=(eye.right*Mathf.Sin(a)+eye.up*Mathf.Cos(a)-eye.forward*.5f)*r*3;
                Line(end+p*t,end+p*(t+.18f),r*.14f*(1-t),Gold);
            }
        }
        public Vector3 Barrel(int side,Vector3 socket,Vector3 dir,float amount)
        {
            var gun=guns[side];
            gun.gameObject.SetActive(true);
            gun.SetPositionAndRotation(socket,Quaternion.LookRotation(dir.sqrMagnitude>.5f?dir:Vector3.forward)*Quaternion.Euler(0,0,clock*970));
            gun.localScale=new Vector3(.096f,.096f,.24f*amount);
            return socket+dir*.225f*amount;
        }
        public void Tracer(Vector3 at,Vector3 end,bool hit)
        {
            Glow(at,.24f,Gold);
            Illuminate(at,Gold,1.6f);
            Line(at,end,.036f,Gold);
            recent[next++%recent.Length]=new Trail{a=at,b=end,duration=.072f,width=.033f};
            if(hit)Burst(end,.34f);
        }
        public void Fly(Vector3 at,Vector3 dir)
        {
            shell.gameObject.SetActive(true);
            shell.SetPositionAndRotation(at,Quaternion.LookRotation(dir));
            var tail=at-dir*.25f;
            Line(tail,tail-dir*1.6f,.18f,Gold);
            Glow(tail,.34f,Gold);
            if(flying)recent[next++%recent.Length]=new Trail{a=previous,b=tail,duration=.22f,width=.068f};
            previous=tail;
        }
        public void Burst(Vector3 at,float size)
        {
            Glow(at,size,Gold);
            Illuminate(at,Gold,4*size);
            int count=size>1?22:4;
            for(int i=0;i<count;i++)
            {
                float y=(i+.5f)*2/count-1;
                var dir=Quaternion.AngleAxis(i*137.51f,Vector3.up)*new Vector3(Mathf.Sqrt(1-y*y),y,0);
                recent[next++%recent.Length]=new Trail{a=at,b=dir*size*1.7f,width=.08f*size,
                    duration=.13f+.14f*size,spark=true};
            }
        }

        // Original short, non-musical effects. The pitch drop, noise envelope
        // and transient length differ for each system.
        public void Sound(int id,Vector3 position)
        {
            if(!clips[id])
            {
                int count=id switch {0=>6000,1=>15500,2=>2400,3=>9500,_=>14100};
                var samples=new float[count];
                var random=new System.Random(127+id);
                float phase=0,noise=0;
                for(int i=0;i<count;i++)
                {
                    float t=i/(float)count;
                    phase+=(id switch {0=>.34f,1=>.13f,2=>.19f,3=>.054f,_=>.061f})*Mathf.Exp(-3*t)+.013f;
                    noise=Mathf.Lerp(noise,(float)random.NextDouble()*2-1,id==2?.87f:.24f);
                    samples[i]=Mathf.Min(1,i*.025f)*(1-t)*(1-t)*
                        ((id<2?.39f:.16f)*Mathf.Sin(phase)+noise*(id<2?.35f:.81f));
                }
                clips[id]=AudioClip.Create("Suit discharge "+id,count,1,24000,false);
                clips[id].SetData(samples,0);
            }
            source.transform.position=position;
            source.PlayOneShot(clips[id]);
        }

        public void Hide()
        {
            if(sleeves)sleeves.enabled=false;
            draw.enabled=spill.enabled=flying=false;
            shell.gameObject.SetActive(false);
            foreach(var g in guns)g.gameObject.SetActive(false);
            System.Array.Clear(recent,0,recent.Length);
            if(source.isPlaying)source.Stop();
        }
        public void Release()
        {
            if(sleeves)Object.Destroy(sleeves.gameObject);
            if(armMesh)Object.Destroy(armMesh);
            Object.Destroy(pod);Object.Destroy(rocket);Object.Destroy(steel);
            Object.Destroy(root);Object.Destroy(glow);Object.Destroy(mesh);
            foreach(var c in clips)if(c)Object.Destroy(c);
        }
    }
}

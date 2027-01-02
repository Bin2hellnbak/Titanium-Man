using System;
using System.Text;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Titanium.Harbor
{
    // The main menu is the only entry into multiplayer. No service, socket,
    // transport or second rig is created just by playing solo.
    sealed partial class CrewSession
    {
        internal const int TickRate=20;
        readonly HarborWalk pilot;
        internal readonly CrewVoice Voice;
        internal readonly HelmetCall Call;
        internal OtherPilot Peer=>other;
        internal void Signal(byte message) { if(HasPeer && crew && crew.IsSpawned) crew.Signal(message); }
        NetworkManager manager;
        UnityTransport transport;
        CrewState crew;
        OtherPilot other;
        CityFinder finder;
        float noticeUntil, deadline, nextSend, pausedSince;
        string notice, failure;
        bool waiting, owns, closing, previousBackground;
        uint ticket, sequence;
        ulong guest=CrewState.Free;
        internal bool Browsing {get; private set;}
        internal bool Connecting {get; private set;}
        internal bool Active {get; private set;}
        internal bool Hosting {get; private set;}
        internal bool HasPeer => Active && (!Hosting || guest!=CrewState.Free);
        internal bool Busy => Active && crew && crew.Owner.Value!=CrewState.Free &&
            crew.Owner.Value!=manager.LocalClientId;
        internal Vector3 Start => HarborWalk.Spawn+(Active && !Hosting?Vector3.right*2:Vector3.zero);
        internal string Notice => Time.unscaledTime<noticeUntil?notice:null;
        internal string Status => !Active ? "" : Hosting ? "Hosting   /   "+(HasPeer?"2 of 2":"Waiting for pilot")+
            "    ·    "+finder.Address : "Connected    /    2 pilots";
        internal string Heading => Connecting ? "Connecting…" : Notice ??
            (finder?.Available!=true ? "Check your Wi-Fi or Radmin connection" :
            finder.Games.Count==0 ? "Looking for games on Wi-Fi and Radmin…" : "Choose a game");
        int Rooms => finder?.Games.Count??0;
        internal int Options => Connecting?1:Rooms+3;

        internal CrewSession(HarborWalk player)
        {
            pilot=player;
            Voice=new CrewVoice(player);
            Call=new HelmetCall(this,player);
        }

        internal void Browse()
        {
            if(Active || Connecting) return;
            finder?.Dispose();
            finder=new CityFinder(pilot.BuildId,false);
            Browsing=true;
            notice=null;
        }

        internal void Back()
        {
            if(Connecting) Leave();
            finder?.Dispose();
            finder=null;
            Browsing=false;
        }

        internal string Option(int index)
        {
            if(Connecting) return "Cancel";
            if(index==0) return "Host game";
            if(index<=Rooms)
            {
                var game=finder.Games[index-1];
                return game.Label+"   /   High Pass   "+game.Code;
            }
            return index==Rooms+1 ? "Join from copied IP" : "Back";
        }

        internal void Select(int index)
        {
            if(Connecting || index==Options-1) { Back(); return; }
            if(manager || closing) { Tell("Closing previous session…"); return; }
            if(index==0) { Begin(null); return; }
            if(index<=Rooms)
            {
                var game=finder.Games[index-1];
                if(game.Full) { Tell("Both slots are taken."); return; }
                if(!game.Compatible) { Tell("Update both games to the same version."); return; }
                Begin(game.Address);
                return;
            }
            string ip=GUIUtility.systemCopyBuffer?.Trim();
            if(string.IsNullOrEmpty(ip) || ip.Length>15 || !finder.Local(ip))
            { Tell("Copy the host’s local or Radmin IP first."); return; }
            Begin(ip);
        }

        void Begin(string address)
        {
            bool host=address==null;
            Hosting=host;
            if(host)
            {
                finder.Dispose();
                finder=new CityFinder(pilot.BuildId,true);
                if(!finder.Available)
                {
                    Hosting=false;
                    Browse();
                    Tell("Check your network and close any other host.");
                    return;
                }
            }
            previousBackground=Application.runInBackground;
            Application.runInBackground=true;
            Connecting=true;
            deadline=Time.unscaledTime+12;
            sequence=0;
            nextSend=0;
            var root=new GameObject("The City | LAN");
            root.SetActive(false);
            transport=root.AddComponent<UnityTransport>();
            transport.SetConnectionData(address??"127.0.0.1",CityFinder.GamePort,host?"0.0.0.0":null);
            transport.MaxConnectAttempts=7;
            transport.ConnectTimeoutMS=900;
            transport.DisconnectTimeoutMS=7500;
            manager=root.AddComponent<NetworkManager>();
            manager.NetworkConfig=new NetworkConfig{
                NetworkTransport=transport,EnableSceneManagement=false,TickRate=TickRate,
                ProtocolVersion=29,ConnectionApproval=true,ConnectionData=Encoding.UTF8.GetBytes(pilot.BuildId)
            };
            root.SetActive(true);
            manager.ConnectionApprovalCallback=Approve;
            manager.OnClientConnectedCallback+=Connected;
            manager.OnClientDisconnectCallback+=Disconnected;
            manager.OnTransportFailure+=Failed;
            var prefab=Resources.Load<GameObject>("Harbor/Crew");
            manager.AddNetworkPrefab(prefab);
            if(host)
            {
                if(manager.StartHost()) Object.Instantiate(prefab).GetComponent<NetworkObject>().Spawn();
                else Failed();
            }
            else if(!manager.StartClient()) Failed();
        }

        void Approve(NetworkManager.ConnectionApprovalRequest request,NetworkManager.ConnectionApprovalResponse reply)
        {
            ulong id=request.ClientNetworkId;
            reply.CreatePlayerObject=false;
            if(id==NetworkManager.ServerClientId) { reply.Approved=true; return; }
            var endpoint=transport.GetEndpoint(id);
            if(!finder.Local(endpoint.Address.Split(':')[0])) reply.Reason="Use the same LAN or Radmin network.";
            else if(guest!=CrewState.Free) reply.Reason="Game full.";
            else if(request.Payload==null || Encoding.UTF8.GetString(request.Payload)!=pilot.BuildId)
                reply.Reason="Different game version.";
            else { guest=id; reply.Approved=true; }
        }

        internal bool Member(ulong id) => id!=CrewState.Free && (id==NetworkManager.ServerClientId || id==guest);
        internal void Attach(CrewState state) { if(Connecting) crew=state; }

        void Connected(ulong id)
        {
            if(Hosting && id==guest) Tell("Your friend joined.");
        }

        void Disconnected(ulong id)
        {
            if(closing) return;
            if(!Hosting) { failure=Active ? "Host left. Continuing solo." : "Couldn’t join. Check version and network."; return; }
            if(id!=guest) return;
            if(crew && crew.IsSpawned) crew.Depart(id);
            guest=CrewState.Free;
            ClearCombat();
            Call.Reset();
            Voice.EndSession();
            other?.Hide();
            Tell("Your friend left. Still hosting.");
        }

        void Failed() => failure="Connection failed. Check the network and firewall.";

        internal void Leave()
        {
            Call.Reset();
            Voice.EndSession();
            if(!Active && !Connecting) return;
            closing=true;
            ClearCombat();
            wasPvp=false;
            if(Active) pilot.Gantry.Cancel();
            if(Active && !Hosting) pilot.Workshop.Restore();
            Active=Hosting=Connecting=waiting=owns=false;
            pausedSince=0;
            guest=CrewState.Free;
            other?.Dispose();
            other=null;
            finder?.Dispose();
            finder=null;
            crew=null;
            failure=null;
            notice=null;
            if(manager)
            {
                manager.OnClientConnectedCallback-=Connected;
                manager.OnClientDisconnectCallback-=Disconnected;
                manager.OnTransportFailure-=Failed;
                manager.Shutdown();
            }
            Application.runInBackground=previousBackground;
        }

        internal void Dispose()
        {
            Leave();
            Voice.Dispose();
            finder?.Dispose();
            if(manager) Object.Destroy(manager.gameObject);
        }

        internal void Tick()
        {
            if(closing && (!manager || !manager.ShutdownInProgress))
            {
                if(manager) Object.Destroy(manager.gameObject);
                manager=null;
                closing=false;
            }
            if(Browsing && !Connecting) finder?.Poll();
            if(!Connecting && !Active) return;
            if(Connecting && Time.unscaledTime>deadline) Failed();
            if(failure!=null || Active && (!crew || !crew.IsSpawned))
            {
                string why=failure??"Session ended. Continuing solo.";
                Leave();
                if(Browsing) Browse();
                Tell(why);
                return;
            }
            if(Connecting && crew && crew.IsSpawned && manager.IsConnectedClient)
            {
                Connecting=Browsing=false;
                Active=true;
                if(!Hosting) finder.Dispose();
                if(Hosting) crew.Site.Value=pilot.Workshop.Snapshot;
                pilot.Title.Play();
                pilot.Restart(true);
                Tell(Hosting ? "Hosting High Pass "+finder.Code+"   /   Waiting for a pilot" : "Joined High Pass");
            }
            if(!Active) return;
            CheckMode();
            if(!Hosting && !crew.Site.Value.Equals(pilot.Workshop.Snapshot)) pilot.Workshop.Receive(crew.Site.Value);
            if(Hosting) finder.Poll(HasPeer);
            if(owns && pilot.Paused)
            {
                if(pausedSince==0) pausedSince=Time.unscaledTime;
                if(Time.unscaledTime-pausedSince>20)
                {
                    pilot.Gantry.Cancel();
                    Tell("Gantry released while paused.");
                }
            }
            else pausedSince=0;
        }

        internal void Present()
        {
            bool connected=HasPeer && crew && crew.IsSpawned;
            if(connected && Time.unscaledTime>=nextSend)
            {
                nextSend=Time.unscaledTime+1f/TickRate;
                crew.Publish(new PilotFrame(pilot,++sequence));
            }
            if(connected) other?.Render(Busy);
            Call.Update();
            Voice.Tick(connected && (other?.Nearby==true || Call.Linked) ? crew : null);
            if(connected) other?.Speak(Voice.Hear);
        }

        internal void Listen(SpeechFrame frame,ulong sender)
        {
            if(HasPeer && Member(sender) && Voice.Hear && other!=null && (other.Nearby || Call.Linked))
                other.Listen(frame);
        }

        internal void Receive(PilotFrame frame,ulong sender)
        {
            if(!HasPeer || !Member(sender) || !frame.Valid) return;
            other??=new OtherPilot(pilot);
            if(other.Accept(frame) && !Hosting) pilot.Clock.Advance(frame.Day-pilot.Clock.SharedTime);
        }

        internal void Construct(int stage,Vector3 point,float yaw=0)
        {
            if(crew && crew.IsSpawned) crew.Build(stage,point,yaw);
        }

        internal void BuildAt(ulong id,int stage,Vector3 point,float yaw)
        {
            if(!Hosting || !Member(id) || !crew) return;
            if(id!=NetworkManager.ServerClientId && other==null) return;
            var actor=id==NetworkManager.ServerClientId ? pilot.transform.position : other.Position;
            if(pilot.Workshop.Accept(stage,point,actor,yaw)) crew.Site.Value=pilot.Workshop.Snapshot;
        }

        internal void Request()
        {
            if(!Active) { pilot.Gantry.Begin(); return; }
            if(waiting) { Cancel(); Tell("Request cancelled."); return; }
            if(Busy) { Tell("Gantry occupied. Try again or call the armour."); return; }
            waiting=true;
            crew.Claim(++ticket);
        }

        internal void Answer(uint id,bool accepted)
        {
            if(!Active || !waiting || id!=ticket) return;
            waiting=false;
            if(!accepted) { Tell("Gantry occupied. Try again or call the armour."); return; }
            owns=true;
            other?.EndBay();
            if(!pilot.Fitting && !pilot.Choosing && !pilot.Falls.Locked && !pilot.Rig.Outfit.Equipped)
                pilot.Gantry.Begin();
            if(!pilot.Gantry.Active) Cancel();
        }

        internal void Cancel()
        {
            if(!owns && !waiting) return;
            owns=waiting=false;
            if(!closing && crew && crew.IsSpawned) crew.Release();
        }

        internal void Tell(string text)
        {
            notice=text;
            noticeUntil=Time.unscaledTime+4;
        }
    }
}

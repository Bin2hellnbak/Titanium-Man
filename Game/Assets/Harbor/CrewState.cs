using Unity.Netcode;
using UnityEngine;

namespace Titanium.Harbor
{
    // One host-owned object for the whole session. Poses can be superseded,
    // but requests, answers and releases must arrive reliably and in order.
    public sealed class CrewState : NetworkBehaviour
    {
        internal const ulong Free = ulong.MaxValue;
        internal readonly NetworkVariable<bool> Combat=new(false);
        [Rpc(SendTo.NotServer, InvokePermission=RpcInvokePermission.Server)]
        internal void ReportRpc(bool hitHost,byte remaining)=>session.Report(hitHost,remaining);

        internal readonly NetworkVariable<ulong> Owner = new(Free);
        internal struct SitePlan : INetworkSerializeByMemcpy, System.IEquatable<SitePlan>
        {
            public Vector4 State;
            public float Angle;
            public Vector4 Steel, Circuits;
            public bool Equals(SitePlan other)=>State.Equals(other.State) && Angle.Equals(other.Angle) &&
                Steel.Equals(other.Steel) && Circuits.Equals(other.Circuits);
        }
        internal readonly NetworkVariable<SitePlan> Site=new();
        CrewSession session;

        internal void Build(int stage,Vector3 point,float yaw)
        {
            if(IsServer) session.BuildAt(NetworkManager.ServerClientId,stage,point,yaw);
            else BuildRpc(stage,point,yaw);
        }

        [Rpc(SendTo.Server, Delivery=RpcDelivery.Reliable)]
        void BuildRpc(int stage,Vector3 point,float yaw,RpcParams rpc=default) =>
            session.BuildAt(rpc.Receive.SenderClientId,stage,point,yaw);

        public override void OnNetworkSpawn()
        {
            session=FindAnyObjectByType<HarborWalk>().Crew;
            session.Attach(this);
        }

        internal void Publish(PilotFrame pose)
        {
            if(IsServer) HostPoseRpc(pose);
            else GuestPoseRpc(pose);
        }

        [Rpc(SendTo.NotServer, Delivery=RpcDelivery.Unreliable, InvokePermission=RpcInvokePermission.Server)]
        void HostPoseRpc(PilotFrame pose) => session.Receive(pose,NetworkManager.ServerClientId);

        [Rpc(SendTo.Server, Delivery=RpcDelivery.Unreliable)]
        void GuestPoseRpc(PilotFrame pose,RpcParams rpc=default) =>
            session.Receive(pose,rpc.Receive.SenderClientId);

        internal void Signal(byte message)
        {
            if(IsServer) HostLinkRpc(message);
            else GuestLinkRpc(message);
        }

        [Rpc(SendTo.NotServer, InvokePermission=RpcInvokePermission.Server)]
        void HostLinkRpc(byte message) => session.Call.Receive(message,NetworkManager.ServerClientId);

        [Rpc(SendTo.Server)]
        void GuestLinkRpc(byte message,RpcParams rpc=default) =>
            session.Call.Receive(message,rpc.Receive.SenderClientId);

        internal void Talk(SpeechFrame frame)
        {
            if(IsServer) HostVoiceRpc(frame);
            else GuestVoiceRpc(frame);
        }

        [Rpc(SendTo.NotServer, Delivery=RpcDelivery.Unreliable, InvokePermission=RpcInvokePermission.Server)]
        void HostVoiceRpc(SpeechFrame frame) => session.Listen(frame,NetworkManager.ServerClientId);

        [Rpc(SendTo.Server, Delivery=RpcDelivery.Unreliable)]
        void GuestVoiceRpc(SpeechFrame frame,RpcParams rpc=default) =>
            session.Listen(frame,rpc.Receive.SenderClientId);

        internal void Claim(uint ticket)
        {
            if(IsServer) Decide(NetworkManager.ServerClientId,ticket);
            else ClaimRpc(ticket);
        }

        [Rpc(SendTo.Server)]
        void ClaimRpc(uint ticket,RpcParams rpc=default) => Decide(rpc.Receive.SenderClientId,ticket);

        void Decide(ulong sender,uint ticket)
        {
            if(!session.Member(sender)) return;
            bool accepted=Owner.Value==Free;
            if(accepted) Owner.Value=sender;
            if(sender==NetworkManager.ServerClientId) session.Answer(ticket,accepted);
            else AnswerRpc(ticket,accepted);
        }

        [Rpc(SendTo.NotServer, InvokePermission=RpcInvokePermission.Server)]
        void AnswerRpc(uint ticket,bool accepted) => session.Answer(ticket,accepted);

        internal void Release()
        {
            if(IsServer) Depart(NetworkManager.ServerClientId);
            else ReleaseRpc();
        }

        [Rpc(SendTo.Server)]
        void ReleaseRpc(RpcParams rpc=default) => Depart(rpc.Receive.SenderClientId);

        internal void Depart(ulong sender)
        {
            if(IsServer && Owner.Value==sender) Owner.Value=Free;
        }
    }
}

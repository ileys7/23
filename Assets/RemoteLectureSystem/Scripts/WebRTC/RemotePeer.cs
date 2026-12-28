using System;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 클라이언트에서 사용되는 Peer
    /// </summary>
    public class RemotePeer : WebRTCPeer
    {
        private bool _sendAddTrack;

        public override void Send(Packet msg)
        {
            msg.RecordSize();
            userToken.Send(new ArraySegment<byte>(msg.Buffer, 0, msg.Position));
        }

        protected override void OnInit()
        {
        }
    }
}
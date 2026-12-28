using System;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 서버에서 사용되는 접속 유저용 Peer
    /// </summary>
    public class UserPeer : WebRTCPeer
    {
        protected override void OnInit()
        {
            //RtcPeer.OnTrack += e =>
            //{
            //    if (e.Track is VideoStreamTrack videoTrack)
            //    {
            //        videoTrack.OnVideoReceived += tex => { onVideoReceived?.Invoke(tex); };
            //    }
            //};

            EnableUpdateStats(true);

            onRemoved += OnRemoved;
        }

        private void OnRemoved(WebRTCPeer peer)
        {
            EnableUpdateStats(false);
        }

        public override void Send(Packet msg)
        {
            msg.RecordSize();

            // 소켓 버퍼로 보내기 전에 복사해 놓음.
            byte[] clone = new byte[msg.Position];
            Array.Copy(msg.Buffer, clone, msg.Position);

            userToken.Send(new ArraySegment<byte>(clone, 0, msg.Position));
        }

        public int GetPing()
        {
            if (ActiveCandidatePairStats == null)
            {
                return 0;
            }

            return (int)(ActiveCandidatePairStats.currentRoundTripTime * 1000f);
        }

        protected override void ProcessMessage(ENetProtocol protocolID, Packet msg)
        {
            //switch (protocolID)
            //{
            //    case ENetProtocol.CS_ACK_START_TRACK:
            //        AddTracks();
            //        break;
            //}
        }
    }
}
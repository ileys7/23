using RemoteLectureSystem;

namespace RemoteLectureSystemExample
{
    /// <summary>
    /// 클라이언트에서 사용되는 정보, 메시지처리 클래스
    /// </summary>
    public class NetRemote : RemotePeer
    {
        private string _userName;

        public void Init(string userName)
        {
            _userName = userName;
        }

        protected override void OnMessage(Packet msg)
        {
            EProtocol protocolID = (EProtocol)msg.PopProtocolID();

            switch (protocolID)
            {
                case EProtocol.SC_REQ_USER_INFO:
                    // 유저정보 요청 받았을시 처리.
                    Packet packet = Packet.Create((short)EProtocol.CS_ACK_USER_INFO);
                    packet.Push("12345abcde");  // 임시
                    packet.Push(_userName);
                    Send(packet);
                    break;
            }
        }
    }
}

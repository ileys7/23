using UnityEngine;
using RemoteLectureSystem;

namespace RemoteLectureSystemExample
{
    /// <summary>
    /// 서버에서 사용되는 유저 클래스, 메시지 처리와 유저정보등을 저장
    /// </summary>
    public class NetUser : UserPeer
    {
        //private UserPeer _userPeer;
        private string _deviceID;
        private string _userName;
        private UiUser _uiUser;

        //public UserPeer userPeer => _userPeer;
        public string UserName => _userName;

        public void Init(UiUser ui)
        {
            _uiUser = ui;
            onRemoved += OnRemoved;
        }

        protected override void OnMessage(Packet msg)
        {
            EProtocol protocolID = (EProtocol)msg.PopProtocolID();

            switch (protocolID)
            {
                case EProtocol.CS_ACK_USER_INFO:
                    // 유저정보 응답 받았을시 처리
                    _deviceID = msg.PopString();
                    _userName = msg.PopString();
                    _uiUser.SetUserName(_userName);
                    //Debug.Log($"Device ID {_deviceID} Name {_userName}");
                    break;
            }
        }

        private void OnRemoved(WebRTCPeer peer)
        {
            // UI 제거
            Object.Destroy(_uiUser.gameObject);
        }
    }
}
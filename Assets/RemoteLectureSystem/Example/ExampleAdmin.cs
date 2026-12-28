using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using RemoteLectureSystem;
using UnityEngine.UIElements;

namespace RemoteLectureSystemExample
{
    public class ExampleAdmin : RTCAdmin<NetUser>
    {
        #region Editor
        public UnityEngine.UI.Button buttonStart;
        public UnityEngine.UI.Button buttonEnd;
        public Transform content;
        public UiUser uiUserPrefab;
        public Dropdown dropdownMic;
        public Text textIP;
        #endregion

        //private List<NetUser> _userList = new List<NetUser>();

        // TEST
        private UIDocument _document;
        public VisualElement image;

        protected override void OnAwake()
        {
            buttonStart.onClick.AddListener(() =>
            {
                buttonStart.interactable = false;
                buttonEnd.interactable = true;
                StartAdmin(dropdownMic.value);
            });
            buttonEnd.onClick.AddListener(() =>
            {
                buttonStart.interactable = true;
                buttonEnd.interactable = false;
                EndAdmin();
            });

            onClientConnected += OnClientConnected;
            //onClientRemoved += OnClientRemoved;

            buttonEnd.interactable = false;

            dropdownMic.AddOptions(Microphone.devices.ToList());

            textIP.text = GetLocalIP();

            // TEST
            _document = FindObjectOfType<UIDocument>();
            image = _document.rootVisualElement.Q("Image");
        }

        private void OnClientConnected(NetUser peer)
        {
            //NetUser netUser = new NetUser(peer);

            // UI 생성
            var ui = Object.Instantiate(uiUserPrefab, content);
            ui.Init(peer);
            peer.Init(ui);

            //_userList.Add(peer);

            // 접속시 유저 정보를 요청한다.
            Packet packet = Packet.Create((short)EProtocol.SC_REQ_USER_INFO);
            peer.Send(packet);
        }

        //private void OnClientRemoved(NetUser peer)
        //{
        //    var find = _userList.Find(item => item.userPeer == peer);
        //    if (find != null)
        //    {
        //        _userList.Remove(find);
        //    }
        //}
    }
}

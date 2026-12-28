using System.Collections.Generic;
using Unity.WebRTC;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 관리자
    /// </summary>
    /// <typeparam name="T">접속한 유저용 피어</typeparam>
    public class RTCAdmin<T> : MonoBehaviour where T : UserPeer
    {
        private NetServer _netServer = new NetServer();
        private List<T> _userList = new List<T>();
        private Coroutine _webrtcUpdate;
        private bool _started;

        // 클라이언트 접속시 호출
        public event System.Action<T> onClientConnected;
        // 클라이언트 종료시 호출
        public event System.Action<T> onClientRemoved;

        public bool IsStarted => _started;

        protected virtual void OnAwake() {}
        protected virtual void OnStart() {}

        public List<T> UserList => _userList;

        private void Awake()
        {
            DontDestroyOnLoad(this);

            _netServer.onClientConnected += OnClientConnected;
            _netServer.Init(100, Define.BUFFER_SIZE);

            OnAwake();
        }

        private void Start()
        {
            MainThreadDispatcher.Instance.Init();

            OnStart();
        }

        /// <summary>
        /// 관리자를 시작한다.
        /// </summary>
        public void StartAdmin(int micIndex = -1)
        {
            _webrtcUpdate = StartCoroutine(WebRTC.Update());

            // 소켓 서버 시작, 리슨
            _netServer.Start(null, Define.PORT, 100);
            _started = true;
        }

        /// <summary>
        /// 관리자를 종료한다.
        /// </summary>
        public void EndAdmin()
        {
            MicManager.Instance.ReleaseMicrophone();
            _netServer.End();
            StopCoroutine(_webrtcUpdate);
            _started = false;
        }

        public void SetMic(string deviceID)
        {
            // 마이크
            MicManager.Instance.InitMicrophone(deviceID);
        }

        public void SendAll(Packet packet)
        {
            lock (_userList)
            {
                for (int i = 0; i < _userList.Count; i++)
                {
                    _userList[i].Send(packet);
                }
            }
        }

        public string GetLocalIP()
        {
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
                return string.Empty;

            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }

            return string.Empty;
        }

        private void OnClientConnected(UserToken userToken)
        {
            Debug.Log("OnClientConnected");

            lock (_userList)
            {
                // UserPeer 생성
                T user = WebRTCPeer.CreateInstance<T>(userToken);
                user.transform.SetParent(transform);
                user.onRemoved += OnUserRemoved;
                onClientConnected?.Invoke(user);
                _userList.Add(user);

                Packet packet = Packet.Create((short)ENetProtocol.SC_REQ_START_TRACK);
                user.Send(packet);
            }
        }

        private void OnUserRemoved(WebRTCPeer peer)
        {
            //Debug.Log("Remove User " + _userList.Count);
            lock (_userList)
            {
                var user = peer as T;
                _userList.Remove(user);
                onClientRemoved?.Invoke(user);
            }
        }
    }
}
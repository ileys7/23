using Unity.WebRTC;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 사용자
    /// </summary>
    /// <typeparam name="T">클라이언트 피어</typeparam>
    public class RTCClient<T> : MonoBehaviour where T : RemotePeer
    {
        private NetClient _netClient = new NetClient();
        private T _remotePeer;
        private Camera _captureCamera;
        private Coroutine _webrtcUpdate;
        private bool _connected;

        public event System.Action<bool, T> onConnected;   // 접속성공 유무
        public event System.Action onDisConnected;         // 접속종료

        public T Peer => _remotePeer;
        public bool IsConnected => _connected;

        protected virtual void OnAwake() { }
        protected virtual void OnStart() { }

        private void Awake()
        {
            _netClient.onConnected += OnConnected;

            OnAwake();
        }

        private void Start()
        {
            MainThreadDispatcher.Instance.Init();

            OnStart();
        }

        private void OnDestroy()
        {
            _netClient.Close();
        }

        /// <summary>
        /// 클라이언트를 시작한다.
        /// </summary>
        /// <param name="captureCamera">WebRTC 녹화 카메라</param>
        /// <param name="micIndex">음성 전송용 마이크 디바이스 인덱스</param>
        /// <param name="ip">서버 IP</param>
        public void StartClient(Camera captureCamera, int micIndex, string ip)
        {
            _webrtcUpdate = StartCoroutine(WebRTC.Update());
            _captureCamera = captureCamera;
            _netClient.Start(ip, 10);

            // 마이크
            //MicManager.Instance.InitMicrophone(micIndex);
        }

        /// <summary>
        /// 클라이언트를 종료한다.
        /// </summary>
        public void EndClient()
        {
            if (_remotePeer)
                _remotePeer.Remove();
        }

        private void OnConnected(bool connected, UserToken serverToken)
        {
            Debug.Log($"OnConnected {connected}");

            if (connected)
            {
                _remotePeer = WebRTCPeer.CreateInstance<T>(serverToken);
                _remotePeer.transform.SetParent(transform);
                _remotePeer.InitStream(_captureCamera, null);
                //_remotePeer.SetVideoStream(_captureCamera, true);
                //_remotePeer.SetAudioStream(MicManager.Instance.MicAudioSource, false);
                _remotePeer.onRemoved += OnRemoved;
                _connected = true;
            }
            else
            {
                _connected = false;
            }

            onConnected?.Invoke(connected, _remotePeer);
        }

        public void SendChangeStreamState(EStreamType streamType)
        {
            if (_remotePeer == null)
                return;

            if (_remotePeer.streamState.GetSendState(streamType) == EStreamState.None)
            {
                _remotePeer.streamState.RequestSendStream(streamType);
            }
            else
            {
                //_remotePeer.streamState.DisableSendStream(streamType);
            }
        }

        private void OnRemoved(WebRTCPeer peer)
        {
            Debug.Log("OnRemoved");
            onDisConnected?.Invoke();

            _netClient.Close();
            MicManager.Instance.ReleaseMicrophone();
            StopCoroutine(_webrtcUpdate);
            _connected = false;
        }
    }
}
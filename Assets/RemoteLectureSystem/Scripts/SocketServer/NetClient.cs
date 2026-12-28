using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 소켓 통신 클라이언트
    /// </summary>
    public class NetClient : NetBase
    {
        private Socket _socket;
        private UserToken _serverToken;
        private bool _waitTimeOut;

        public event Action<bool, UserToken> onConnected;   // 접속성공유무, UserToken

        public void Start(string ip, float timeOutSecond)
        {
            LogicMessageDispatcher.Instance.StartDispatcher();

            IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse(ip), Define.PORT);
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            _socket.NoDelay = true;

            // 비동기 접속
            SocketAsyncEventArgs event_arg = new SocketAsyncEventArgs();
            event_arg.Completed += OnConnected;
            event_arg.RemoteEndPoint = endpoint;

            _waitTimeOut = true;
            LogicMessageDispatcher.Instance.StartCoroutine(ConnectCoroutine(timeOutSecond));

            bool pending = _socket.ConnectAsync(event_arg);
            if (!pending)
            {
                OnConnected(null, event_arg);
            }
        }

        public void Close()
        {
            if (_serverToken != null)
                _serverToken.Close();
        }

        private IEnumerator ConnectCoroutine(float time)
        {
            yield return new WaitForSeconds(time);
            if (_waitTimeOut)
            {
                Debug.Log("Wait Time Out");
                //_socket.Close();
                MainThreadDispatcher.Instance.Request(() => onConnected?.Invoke(false, null));
            }
        }

        private void OnConnected(object sender, SocketAsyncEventArgs e)
        {
            _waitTimeOut = false;

            if (e.SocketError == SocketError.Success)
            {
                Debug.Log("OnConnected Success");

                _serverToken = new UserToken(LogicMessageDispatcher.Instance);
                _serverToken.OnConnected();

                MainThreadDispatcher.Instance.Request(() => onConnected?.Invoke(true, _serverToken));
                OnConnectCompleted(_socket, _serverToken);
            }
            else
            {
                MainThreadDispatcher.Instance.Request(() => onConnected?.Invoke(false, null));
                // failed.
                Debug.Log($"Failed to connect. {e.SocketError}");
            }
        }

        /// <summary>
        /// 원격 서버에 접속 성공 했을 때 호출됩니다.
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="token"></param>
        private void OnConnectCompleted(Socket socket, UserToken token)
        {
            token.onSessionClosed += OnSessionClosed;

            // SocketAsyncEventArgsPool에서 빼오지 않고 그때 그때 할당해서 사용한다.
            // 풀은 서버에서 클라이언트와의 통신용으로만 쓰려고 만든것이기 때문이다.
            // 클라이언트 입장에서 서버와 통신을 할 때는 접속한 서버당 두개의 EventArgs만 있으면 되기 때문에 그냥 new해서 쓴다.
            // 서버간 연결에서도 마찬가지이다.
            // 풀링처리를 하려면 c->s로 가는 별도의 풀을 만들어서 써야 한다.
            SocketAsyncEventArgs receive_event_arg = new SocketAsyncEventArgs();
            receive_event_arg.Completed += OnReceiveCompleted;
            receive_event_arg.UserToken = token;
            receive_event_arg.SetBuffer(new byte[1024], 0, 1024);

            SocketAsyncEventArgs send_event_arg = new SocketAsyncEventArgs();
            send_event_arg.Completed += OnSendCompleted;
            send_event_arg.UserToken = token;
            send_event_arg.SetBuffer(null, 0, 0);

            BeginReceive(socket, receive_event_arg, send_event_arg);
        }

        private void OnSessionClosed(UserToken token)
        {
            token.SetEventArgs(null, null);
        }
    }
}


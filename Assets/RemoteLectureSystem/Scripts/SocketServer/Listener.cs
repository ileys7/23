using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

namespace RemoteLectureSystem
{
    class Listener
    {
        private SocketAsyncEventArgs _acceptArgs;
        private Socket _listenSocket;
        private Thread _listenThread;

        // Accept처리의 순서를 제어하기 위한 이벤트 변수.
        AutoResetEvent _flowControlEvent;

        public event Action<Socket, object> EventClientConnected;

        public void Start(string ip, int port, int backlog)
        {
            _listenSocket = new Socket(AddressFamily.InterNetwork,
                SocketType.Stream, ProtocolType.Tcp);

            IPAddress address;
            if (string.IsNullOrEmpty(ip) || ip == "0.0.0.0")
            {
                address = IPAddress.Any;
            }
            else
            {
                address = IPAddress.Parse(ip);
            }

            IPEndPoint endpoint = new IPEndPoint(address, port);

            try
            {
                _listenSocket.Bind(endpoint);
                _listenSocket.Listen(backlog);

                _acceptArgs = new SocketAsyncEventArgs();
                _acceptArgs.Completed += new EventHandler<SocketAsyncEventArgs>(OnAcceptCompleted);

                _listenThread = new Thread(StartListen);
                _listenThread.Start();
            }
            catch (Exception e)
            {
                Debug.LogError($"Start Error {e.Message}");
            }
        }

        public void Stop()
        {
            if (_listenThread != null)
            {
                _listenThread.Abort();
            }

            _listenSocket.Close();
        }

        private void StartListen()
        {
            _flowControlEvent = new AutoResetEvent(false);

            while (true)
            {
                _acceptArgs.AcceptSocket = null;
                bool pending = true;

                try
                {
                    // 비동기 accept를 호출
                    pending = _listenSocket.AcceptAsync(this._acceptArgs);
                }
                catch (Exception e)
                {
                    Debug.LogError($"StartListen Error {e.Message}");
                    continue;
                }

                // 즉시 완료 되면 이벤트가 발생하지 않으므로 리턴값이 false일 경우 콜백 매소드를 직접 호출해 줍니다.
                // pending상태라면 비동기 요청이 들어간 상태이므로 콜백 매소드를 기다리면 됩니다.
                // http://msdn.microsoft.com/ko-kr/library/system.net.sockets.socket.acceptasync%28v=vs.110%29.aspx
                if (!pending)
                {
                    OnAcceptCompleted(null, _acceptArgs);
                }

                // 클라이언트 접속 처리가 완료되면 이벤트 객체의 신호를 전달받아 다시 루프를 수행하도록 합니다.
                _flowControlEvent.WaitOne();
            }
        }

        /// <summary>
        /// AcceptAsync의 콜백 매소드
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e">AcceptAsync 매소드 호출시 사용된 EventArgs</param>
        void OnAcceptCompleted(object sender, SocketAsyncEventArgs e)
        {
            if (e.SocketError == SocketError.Success)
            {
                // 다음 연결을 받아들인다.
                _flowControlEvent.Set();

                EventClientConnected?.Invoke(e.AcceptSocket, e.UserToken);
                return;
            }
            else
            {
                Debug.Log("Accept Fail");
            }

            // 다음 연결을 받아들인다.
            _flowControlEvent.Set();
        }
    }
}
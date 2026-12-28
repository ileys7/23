using System;
using System.Net.Sockets;
using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 소켓 통신 서버
    /// </summary>
    public class NetServer : NetBase
    {
        private bool _init;
        private Listener _listener = new Listener();
        private BufferManager _bufferManager;
        private SocketAsyncEventArgsPool _receiveArgsPool;
        private SocketAsyncEventArgsPool _sendArgsPool;
        private ServerUserManager _userManager = new ServerUserManager();

        public event System.Action<UserToken> onClientConnected;

        public void Init(int maxConnection, int bufferSize)
        {
            if (_init)
                return;

            _bufferManager = new BufferManager(maxConnection * bufferSize, bufferSize);
            _receiveArgsPool = new SocketAsyncEventArgsPool(maxConnection);
            _sendArgsPool = new SocketAsyncEventArgsPool(maxConnection);

            _bufferManager.InitBuffer();

            for (int i = 0; i < maxConnection; i++)
            {
                {
                    SocketAsyncEventArgs arg = new SocketAsyncEventArgs();
                    arg.Completed += OnReceiveCompleted;

                    _bufferManager.SetBuffer(arg);

                    _receiveArgsPool.Push(arg);
                }

                {
                    SocketAsyncEventArgs arg = new SocketAsyncEventArgs();
                    arg.Completed += OnSendCompleted;

                    arg.SetBuffer(null, 0, 0);

                    _sendArgsPool.Push(arg);
                }
            }

            _init = true;
        }

        public void Start(string ip, int port, int backlog)
        {
            if (!_init)
            {
                Debug.LogError("Init First!");
                return;
            }

            LogicMessageDispatcher.Instance.StartDispatcher();

            _listener.EventClientConnected += OnClientConnected;
            _listener.Start(ip, port, backlog);

            _userManager.StartHeartbeatChecking(10, 10);

            Debug.Log("Start SignalingServer");
        }

        public void End()
        {
            _listener.Stop();
            _listener.EventClientConnected -= OnClientConnected;

            _userManager.CloseAll();
        }

        private void OnClientConnected(Socket socket, object token)
        {
            Debug.Log($"OnClientConnected {socket.Handle}");

            // 플에서 하나 꺼내와 사용한다.
            SocketAsyncEventArgs receiveArgs = _receiveArgsPool.Pop();
            SocketAsyncEventArgs sendArgs = _sendArgsPool.Pop();

            // UserToken은 매번 새로 생성하여 깨끗한 인스턴스로 넣어준다.
            UserToken userToken = new UserToken(LogicMessageDispatcher.Instance);
            userToken.onSessionClosed += OnSessionClosed;
            receiveArgs.UserToken = userToken;
            sendArgs.UserToken = userToken;

            _userManager.Add(userToken);

            userToken.OnConnected();

            BeginReceive(socket, receiveArgs, sendArgs);

            // heartbeat 시작
            Packet packetHeartBeat = Packet.Create((short) ENetProtocol.SC_START_HEARTBEAT);
            byte sendInterval = 10;
            packetHeartBeat.Push(sendInterval);
            userToken.Send(packetHeartBeat);

            // 메인스레드로 onClientConnected 호출
            MainThreadDispatcher.Instance.Request(() => onClientConnected?.Invoke(userToken));
        }

        private void OnSessionClosed(UserToken token)
        {
            _userManager.Remove(token);

            // Free the SocketAsyncEventArg so they can be reused by another client
            // 버퍼는 반환할 필요가 없다. SocketAsyncEventArg가 버퍼를 물고 있기 때문에
            // 이것을 재사용 할 때 물고 있는 버퍼를 그대로 사용하면 되기 때문이다.
            if (_receiveArgsPool != null)
            {
                _receiveArgsPool.Push(token.ReceiveEventArgs);
            }

            if (_sendArgsPool != null)
            {
                _sendArgsPool.Push(token.SendEventArgs);
            }

            token.SetEventArgs(null, null);
        }
    }
}
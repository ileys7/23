using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

namespace RemoteLectureSystem
{
    public class UserToken
    {
        private enum State
        {
            // 대기중.
            Idle,

            // 연결됨.
            Connected,

            // 종료가 예약됨.
            // sending_list에 대기중인 상태에서 disconnect를 호출한 경우,
            // 남아있는 패킷을 모두 보낸 뒤 끊도록 하기 위한 상태값.
            ReserveClosing,

            // 소켓이 완전히 종료됨.
            Closed,
        }

        private int _closed;
        private State _curState = State.Idle;

        private SocketAsyncEventArgs _receiveEventArgs;
        private SocketAsyncEventArgs _sendEventArgs;
        private MessageResolver _messageResolver = new MessageResolver();
        private IPeer _peer; // session객체. 어플리케이션에서 구현하여 사용.
        List<ArraySegment<byte>> _sendingList = new List<ArraySegment<byte>>();
        private object _lockSending = new object();

        IMessageDispatcher _dispatcher;
        HeartbeatSender _heartbeatSender;
        bool _autoHeartbeat;

        public Socket socket { get; set; }
        public long LatestHeartbeatTime { get; private set; }
        public SocketAsyncEventArgs ReceiveEventArgs => _receiveEventArgs;
        public SocketAsyncEventArgs SendEventArgs => _sendEventArgs;
        public bool IsConnected => _curState == State.Connected;
        public IPeer Peer => _peer;

        public event Action<UserToken> onSessionClosed;

        public UserToken(IMessageDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
            LatestHeartbeatTime = DateTime.Now.Ticks;
        }

        public void OnConnected()
        {
            _curState = State.Connected;
            _closed = 0;
            _autoHeartbeat = true;
        }

        public void SetPeer(IPeer peer)
        {
            _peer = peer;
        }

        public void SetEventArgs(SocketAsyncEventArgs receiveEventArgs, SocketAsyncEventArgs sendEventArgs)
        {
            _receiveEventArgs = receiveEventArgs;
            _sendEventArgs = sendEventArgs;
        }

        /// <summary>
        ///	이 매소드에서 직접 바이트 데이터를 해석해도 되지만 Message resolver클래스를 따로 둔 이유는
        ///	추후에 확장성을 고려하여 다른 resolver를 구현할 때 CUserToken클래스의 코드 수정을 최소화 하기 위함이다.
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="offset"></param>
        /// <param name="transfer"></param>
        public void OnReceive(byte[] buffer, int offset, int transfer)
        {
            _messageResolver.OnReceive(buffer, offset, transfer, OnMessageCompleted);
        }

        void OnMessageCompleted(ArraySegment<byte> buffer)
        {
            if (_dispatcher != null)
            {
                // 로직 스레드에서 처리.
                _dispatcher.OnMessage(this, buffer);
            }
            else
            {
                // IO스레드에서 직접 호출.
                Packet msg = new Packet(buffer, this);
                OnMessage(msg);
            }
        }

        public void OnMessage(Packet msg)
        {
            Debug.Log("MSG : " + msg.ProtocolID);
            // active close를 위한 코딩.
            //   서버에서 종료하라고 연락이 왔는지 체크한다.
            //   만약 종료신호가 맞다면 disconnect를 호출하여 받은쪽에서 먼저 종료 요청을 보낸다.
            switch ((ENetProtocol)msg.ProtocolID)
            {
                case ENetProtocol.SC_REQ_CLOSE:
                    Disconnect();
                    return;

                case ENetProtocol.SC_START_HEARTBEAT:
                {
                    // 순서대로 파싱해야 하므로 프로토콜 아이디는 버린다.
                    msg.PopProtocolID();

                    // 전송 인터벌.
                    byte interval = msg.PopByte();
                    _heartbeatSender = new HeartbeatSender(this, interval);

                    if (_autoHeartbeat)
                    {
                        StartHeartbeat();
                    }
                }
                    return;

                case ENetProtocol.CS_UPDATE_HEARTBEAT:
                    LatestHeartbeatTime = DateTime.Now.Ticks;
                    return;
            }


            if (_peer != null)
            {
                try
                {
                    switch ((ENetProtocol) msg.ProtocolID)
                    {
                        case ENetProtocol.CS_ACK_CLOSE:
                            _peer.Remove();
                            //onSessionClosed?.Invoke(this);
                            break;

                        default:
                            _peer.ProcessMessage(msg);
                            break;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"OnMessage Error {e.Message}");
                    Close();
                }
            }

            //if ((ENetProtocol) msg.ProtocolID == ENetProtocol.CS_ACK_CLOSE)
            //{
            //    Debug.Log("Session Closed");

            //}
        }

        public void Close()
        {
            Debug.Log("Close");
            // 중복 수행을 막는다.
            if (Interlocked.CompareExchange(ref _closed, 1, 0) == 1)
            {
                return;
            }

            if (_curState == State.Closed)
            {
                return;
            }

            _curState = State.Closed;

            socket.Close();
            socket = null;

            _sendEventArgs.UserToken = null;
            _receiveEventArgs.UserToken = null;

            onSessionClosed?.Invoke(this);

            _sendingList.Clear();
            _messageResolver.ClearBuffer();

            if (_peer != null)
            {
                Packet msg = Packet.Create((short) ENetProtocol.CS_ACK_CLOSE);
                if (_dispatcher != null)
                {
                    _dispatcher.OnMessage(this, new ArraySegment<byte>(msg.Buffer, 0, msg.Position));
                }
                else
                {
                    OnMessage(msg);
                }
            }

            StopHeartbeat();

            //Debug.Log("Close");
        }

        public void Send(ArraySegment<byte> data)
        {
            lock (_lockSending)
            {
                _sendingList.Add(data);

                if (_sendingList.Count > 1)
                {
                    // 큐에 무언가가 들어 있다면 아직 이전 전송이 완료되지 않은 상태이므로 큐에 추가만 하고 리턴한다.
                    // 현재 수행중인 SendAsync가 완료된 이후에 큐를 검사하여 데이터가 있으면 SendAsync를 호출하여 전송해줄 것이다.
                    return;
                }

                StartSend();
            }
        }

        public void Send(Packet msg)
        {
            msg.RecordSize();
            Send(new ArraySegment<byte>(msg.Buffer, 0, msg.Position));
        }

        /// <summary>
        /// 비동기 전송을 시작한다.
        /// </summary>
        void StartSend()
        {
            try
            {
                _sendEventArgs.BufferList = _sendingList;

                // 비동기 전송 시작.
                bool pending = socket.SendAsync(_sendEventArgs);
                if (!pending)
                {
                    ProcessSend(_sendEventArgs);
                }
            }
            catch (Exception e)
            {
                if (socket == null)
                {
                    Close();
                    return;
                }

                Debug.LogError("send error!! close socket. " + e.Message);
                throw new Exception(e.Message, e);
            }
        }


        /// <summary>
        /// 비동기 전송 완료시 호출되는 콜백 매소드.
        /// </summary>
        /// <param name="e"></param>
        public void ProcessSend(SocketAsyncEventArgs e)
        {
            if (e.BytesTransferred <= 0 || e.SocketError != SocketError.Success)
            {
                // 연결이 끊겨서 이미 소켓이 종료된 경우일 것이다.
                //Console.WriteLine(string.Format("Failed to send. error {0}, transferred {1}", e.SocketError, e.BytesTransferred));
                return;
            }

            lock (_lockSending)
            {
                // 리스트에 들어있는 데이터의 총 바이트 수.
                var size = _sendingList.Sum(obj => obj.Count);

                // 전송이 완료되기 전에 추가 전송 요청을 했다면 sending_list에 무언가 더 들어있을 것이다.
                if (e.BytesTransferred != size)
                {
                    //todo:세그먼트 하나를 다 못보낸 경우에 대한 처리도 해줘야 함.
                    // 일단 close시킴.
                    if (e.BytesTransferred < _sendingList[0].Count)
                    {
                        Debug.LogError($"Need to send more! transferred {e.BytesTransferred},  packet size {size}");

                        Close();
                        return;
                    }

                    // 보낸 만큼 빼고 나머지 대기중인 데이터들을 한방에 보내버린다.
                    int sentIndex = 0;
                    int sum = 0;
                    for (int i = 0; i < _sendingList.Count; ++i)
                    {
                        sum += _sendingList[i].Count;
                        if (sum <= e.BytesTransferred)
                        {
                            // 여기 까지는 전송 완료된 데이터 인덱스.
                            sentIndex = i;
                            continue;
                        }

                        break;
                    }

                    // 전송 완료된것은 리스트에서 삭제한다.
                    _sendingList.RemoveRange(0, sentIndex + 1);

                    // 나머지 데이터들을 한방에 보낸다.
                    StartSend();
                    return;
                }

                // 다 보냈고 더이상 보낼것도 없다.
                _sendingList.Clear();

                // 종료가 예약된 경우, 보낼건 다 보냈으니 진짜 종료 처리를 진행한다.
                if (_curState == State.ReserveClosing)
                {
                    socket.Shutdown(SocketShutdown.Send);
                }
            }
        }

        /// <summary>
        /// 클라이언트에서 연결 종료시 사용.
        /// </summary>
        public void Disconnect()
        {
            // close the socket associated with the client
            try
            {
                if (_sendingList.Count <= 0)
                {
                    this.socket.Shutdown(SocketShutdown.Send);
                    return;
                }

                _curState = State.ReserveClosing;
            }
            // throws if client process has already closed
            catch (Exception)
            {
                Close();
            }
        }

        /// <summary>
        /// 서버에서 클라이언트를 종료시 사용, 서버가 클라이언트에게 보낸후 클라이언트가 종료하게함
        /// </summary>
        public void DisconnectSend()
        {
            try
            {
                Packet close = Packet.Create((short) ENetProtocol.SC_REQ_CLOSE);
                Send(close);
            }
            catch (Exception)
            {
                Close();
            }
        }

        public void StartHeartbeat()
        {
            if (_heartbeatSender != null)
            {
                _heartbeatSender.Play();
            }
        }

        public void StopHeartbeat()
        {
            if (_heartbeatSender != null)
            {
                _heartbeatSender.Stop();
            }
        }

        public void DisableAutoHeartbeat()
        {
            StopHeartbeat();
            _autoHeartbeat = false;
        }

        public void UpdateHeartbeatManually(float time)
        {
            if (_heartbeatSender != null)
            {
                _heartbeatSender.Update(time);
            }
        }
    }
}
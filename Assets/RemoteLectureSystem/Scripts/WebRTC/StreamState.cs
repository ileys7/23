using UnityEngine;

namespace RemoteLectureSystem
{
    public class StreamState
    {
        private WebRTCPeer _peer;
        private EStreamState[] _sendState = new EStreamState[2];
        private EStreamState[] _receiveState = new EStreamState[2];

        public event System.Action<EStreamType, EStreamState> onSendStateChanged;
        public event System.Action<EStreamType, EStreamState> onReceiveStateChanged;
        public StreamState(WebRTCPeer peer)
        {
            _peer = peer;
        }

        /// <summary>
        /// 스트림을 보내도 될지 요청한다. (현재 유저가 관리자에게 요청할때 사용)
        /// </summary>
        public void RequestSendStream(EStreamType streamType)
        {
            if (_sendState[(int)streamType] != EStreamState.None)
                return;

            // 오디오는 마이크가 없을시 보내지 않는다.
            if (streamType == EStreamType.Audio)
            {
                if (!MicManager.Instance.IsInit)
                {
                    Debug.LogWarning("마이크가 존재하지 않습니다.");
                    return;
                }
            }

            Packet packet = Packet.Create((short)ENetProtocol.NET_REQ_SEND_STREAM);
            packet.Push((int)streamType);
            _peer.Send(packet);

            SetSendStreamState(streamType, EStreamState.ReqStream);
        }

        /// <summary>
        /// 요청, 수락과정없이 바로 보내기 (현재 관리자가 유저에게 보낼시 사용)
        /// </summary>
        /// <param name="streamType"></param>
        public void EnableStream(EStreamType streamType, bool value)
        {
            // 오디오는 마이크가 없을시 보내지 않는다.
            if (streamType == EStreamType.Audio)
            {
                if (!MicManager.Instance.IsInit)
                {
                    Debug.LogWarning("마이크가 존재하지 않습니다.");
                    return;
                }
            }

            //Packet packet = Packet.Create((short)ENetProtocol.NET_FORCE_SEND_STREAM);
            //packet.Push((int)streamType);
            //_peer.Send(packet);

            _peer.EnableStream(streamType, value);
            SetSendStreamState(streamType, EStreamState.PlayStream);
        }

        /// <summary>
        /// 스트림을 받는것을 수락한다.
        /// </summary>
        public void AcceptReceiveStream(EStreamType streamType)
        {
            if (_receiveState[(int)streamType] != EStreamState.ReqStream)
                return;

            Packet packet = Packet.Create((short)ENetProtocol.NET_ACK_RECEIVE_STREAM);
            packet.Push((int)streamType);
            _peer.Send(packet);

            SetReceiveStreamState(streamType, EStreamState.PlayStream);
        }

        public EStreamState GetSendState(EStreamType streamType)
        {
            return _sendState[(int)streamType];
        }

        public EStreamState GetReceiveState(EStreamType streamType)
        {
            return _receiveState[(int)streamType];
        }

        public void Reset()
        {
            for (int i = 0; i < _sendState.Length; i++)
            {
                _sendState[i] = EStreamState.None;
            }

            for (int i = 0; i < _receiveState.Length; i++)
            {
                _receiveState[i] = EStreamState.None;
            }
        }

        public void ProcessMessage(ENetProtocol protocolID, Packet msg)
        {
            switch (protocolID)
            {
                case ENetProtocol.NET_REQ_SEND_STREAM:
                    {
                        EStreamType streamType = (EStreamType)msg.PopInt32();
                        SetReceiveStreamState(streamType, EStreamState.ReqStream);
                    }
                    break;
                case ENetProtocol.NET_ACK_RECEIVE_STREAM:
                    {
                        EStreamType streamType = (EStreamType)msg.PopInt32();
                        _peer.EnableStream(streamType, true);
                        SetSendStreamState(streamType, EStreamState.PlayStream);
                    }
                    break;
                //case ENetProtocol.NET_FORCE_SEND_STREAM:
                //{
                //        EStreamType streamType = (EStreamType)msg.PopInt32();
                //        SetReceiveStreamState(streamType, EStreamState.PlayStream);
                //    }
                //    break;
                //case ENetProtocol.NET_DISABLE_STREAM:
                //    {
                //        EStreamType streamType = (EStreamType)msg.PopInt32();
                //        SetReceiveStreamState(streamType, EStreamState.None);
                //    }
                //    break;
                default:
                    break;
            }
        }

        private void SetSendStreamState(EStreamType streamType, EStreamState state)
        {
            _sendState[(int)streamType] = state;
            onSendStateChanged?.Invoke(streamType, state);
        }

        private void SetReceiveStreamState(EStreamType streamType, EStreamState state)
        {
            _receiveState[(int)streamType] = state;
            onReceiveStateChanged?.Invoke(streamType, state);
        }
    }
}
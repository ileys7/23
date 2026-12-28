using System;
using System.Collections;
using System.Collections.Generic;
using Unity.WebRTC;
using UnityEngine;

namespace RemoteLectureSystem
{
    public abstract class WebRTCPeer : MonoBehaviour, IPeer
    {
        private UserToken _userToken;
        private RTCPeerConnection _rtcPeer;
        private MediaStream _mediaStream;
        private StreamState _streamState;
        private bool _isRemoved;
        private RTCRtpTransceiver _sendingTransceiver;
        private VideoStreamTrack _videoStreamTrack;
        private AudioStreamTrack _audioStreamTrack;
        private List<RTCRtpSender> _senderList = new List<RTCRtpSender>();
        private readonly Queue<RTCIceCandidate> _pendingIceCandidates =
            new Queue<RTCIceCandidate>();
        private bool _remoteDescriptionSet;

        private AudioSource _audioSource;   // 출력용
        private RTCIceCandidatePairStats _activeCandidatePairStats;  // RtcStatsCoroutine이 수행되어야 업데이트 된다

        public List<RTCRtpSender> SenderList => _senderList;
        public RTCIceCandidatePairStats ActiveCandidatePairStats => _activeCandidatePairStats;

        protected abstract void OnInit();
        protected virtual void ProcessMessage(ENetProtocol protocolID, Packet msg) {} // 여기서 처리되지 않는 메시지는 구상클래스에서 처리
        protected virtual void OnMessage(Packet msg) { } // 사용자 메시지 처리
        public abstract void Send(Packet msg);

        public UserToken userToken => _userToken;
        public StreamState streamState => _streamState;

        public event System.Action<WebRTCPeer> onRemoved;
        public event System.Action<Texture> onVideoReceived;

        public static T CreateInstance<T>(UserToken userToken) where T : WebRTCPeer
        {
            GameObject obj = new GameObject("WebRTCPeer");
            var rtComponent = obj.AddComponent(typeof(T));
            T peer = rtComponent as T;
            peer.Init(userToken);

            return peer;
        }

        public void Init(UserToken token)
        {
            _streamState = new StreamState(this);
            _userToken = token;
            token.SetPeer(this);

            _rtcPeer = new RTCPeerConnection();
            _rtcPeer.OnIceCandidate = OnIceCandidate;

            _streamState.Reset();

            // 듣기용 오디오 
            _audioSource = gameObject.AddComponent<AudioSource>();
            _rtcPeer.OnTrack += e =>
            {
                if (e.Track is VideoStreamTrack videoTrack)
                {
                    videoTrack.OnVideoReceived += tex =>
                    {
                        onVideoReceived?.Invoke(tex);
                    };
                }

                if (e.Track is AudioStreamTrack track)
                {
                    SetAudioTrackToAudioSource(track);
                }
            };

            OnInit();
        }

        /// <summary>
        /// 미디어 스트림을 보내기 위해 초기화
        /// </summary>
        public void InitStream(Camera renderCamera, AudioSource audioSource)
        {
            _mediaStream = new MediaStream();

            if (renderCamera != null)
            {
                _videoStreamTrack = renderCamera.CaptureStreamTrack(WebRTCSettings.StreamSize.x, WebRTCSettings.StreamSize.y);
                _mediaStream.AddTrack(_videoStreamTrack);
            }

            if (audioSource != null)
            {
                _audioStreamTrack = new AudioStreamTrack(audioSource);
                _mediaStream.AddTrack(_audioStreamTrack);
            }

            foreach (var track in _mediaStream.GetTracks())
            {
                var sender = _rtcPeer.AddTrack(track, _mediaStream);
                _senderList.Add(sender);
                if (track.Kind == TrackKind.Video)
                {
                    
                    //pc1VideoSenders.Add(pc1Sender);
                    //pc2VideoSenders.Add(pc2Sender);
                }
            }


            StartCoroutine(NegotiationPeer());
        }

        public void ChangeVideoStream(Camera renderCamera)
        {
            if (renderCamera == null)
                return;

            _videoStreamTrack.Dispose();

            foreach (var sender in _senderList)
            {
                if (sender.Track.Kind != TrackKind.Video)
                    continue;

                Debug.Log("Replace");
                _videoStreamTrack = renderCamera.CaptureStreamTrack(WebRTCSettings.StreamSize.x, WebRTCSettings.StreamSize.y);
                sender.ReplaceTrack(_videoStreamTrack);
            }
        }

        //public void SetAudioStream(AudioSource audioSource, bool enabledStream)
        //{
        //    if (audioSource == null)
        //        return;

        //    if (_audioTrack == null)
        //    {
        //        // 스트림 추가
        //        _audioTrack = new AudioStreamTrack(audioSource);
        //        _audioTrack.Enabled = enabledStream;

        //    }
        //    else
        //    {
        //        // 스트림 교체
        //        foreach (var sender in _senderList)
        //        {
        //            if (sender.Track != _audioTrack)
        //                continue;

        //            _audioTrack.Dispose();
        //            _audioTrack = new AudioStreamTrack(audioSource);
        //            _audioTrack.Enabled = enabledStream;
        //            sender.ReplaceTrack(_audioTrack);
        //        }
        //    }
        //}

        public void EnableStream(EStreamType streamType, bool enable)
        {
            //return; // TODO Test

            Debug.Log("Enable Stream " + streamType  + " " + enable);
            if (streamType == EStreamType.Video)
            {
                if (_videoStreamTrack == null)
                    return;

                _videoStreamTrack.Enabled = enable;
            }
            else if (streamType == EStreamType.Audio)
            {
                if (_audioStreamTrack == null)
                    return;

                _audioStreamTrack.Enabled = enable;
            }
        }

        public bool IsEnabledStream(EStreamType streamType)
        {
            if (streamType == EStreamType.Video)
            {
                if (_videoStreamTrack == null)
                    return false;

                return _videoStreamTrack.Enabled;
            }
            else if (streamType == EStreamType.Audio)
            {
                if (_audioStreamTrack == null)
                    return false;

                return _audioStreamTrack.Enabled;
            }

            return false;
        }

        public void ProcessMessage(Packet msg)
        {
            // 프로토콜 번호가 0이하면 처리, 아니라면 사용자가 만든 패킷이므로 델리게이트로 전달
            if (msg.ProtocolID < 0)
            {
                ENetProtocol protocolID = (ENetProtocol) msg.PopProtocolID();

                //Debug.Log("OnMessage " + protocolID);

                switch (protocolID)
                {
                    case ENetProtocol.NET_OFFER_SDP:
                    {
                        RTCSessionDescription desc = new RTCSessionDescription()
                        {
                            type = (RTCSdpType) msg.PopInt32(),
                            sdp = msg.PopString()
                        };
                        //Debug.Log($"type {desc.type} sdp {desc.sdp}");

                        StartCoroutine(ReceiveOffer(desc));
                    }
                        break;
                    case ENetProtocol.NET_ANSWER_SDP:
                    {
                        // 받은 SDP 정보를 적용한다.
                        RTCSessionDescription desc = new RTCSessionDescription()
                        {
                            type = (RTCSdpType) msg.PopInt32(),
                            sdp = msg.PopString()
                        };

                        StartCoroutine(ReceiveAnswer(desc));

                        //Debug.Log($"NET_ANSWER_SDP {desc.sdp.Length}");
                        }
                        break;
                    case ENetProtocol.NET_ICE_CANDIDATE:
                        RTCIceCandidateInit init = new RTCIceCandidateInit();
                        init.candidate = msg.PopString();
                        init.sdpMid = msg.PopString();
                        bool indexNotNull = msg.PopBool();
                        int sdpMLineIndex = msg.PopInt32();

                        if (indexNotNull)
                        {
                            init.sdpMLineIndex = sdpMLineIndex;
                        }

                        var iceCandidate = new RTCIceCandidate(init);
                        if (!_remoteDescriptionSet)
                            _pendingIceCandidates.Enqueue(iceCandidate);
                        else
                            AddIceCandidate(iceCandidate);
                        break;
                    case ENetProtocol.NET_REQ_ENABLE_STREAM:
                        EStreamType streamType = msg.PopEnum<EStreamType>();
                        bool enable = msg.PopBool();
                        EnableStream(streamType, enable);
                        break;
                    default:
                        // 위에서 처리하지못한 메시지는 구상클래스가 처리하게 한다.
                        ProcessMessage(protocolID, msg);
                        // 스트림상태 클래스 처리
                        _streamState.ProcessMessage(protocolID, msg);
                        break;
                }
            }
            else
            {
                OnMessage(msg);
            }
        }

        public void Remove()
        {
            MainThreadDispatcher.Instance.Request(() =>
            {
                if (_isRemoved)
                    return;

                Debug.Log("WebRTCPeer Remove");

                onRemoved?.Invoke(this);

                _streamState.Reset();

                foreach (var sender in _senderList)
                {
                    sender.Dispose();
                }

                _senderList.Clear();

                _mediaStream?.Dispose();
                _mediaStream = null;

                while (_pendingIceCandidates.Count > 0)
                    _pendingIceCandidates.Dequeue().Dispose();

                _rtcPeer.Dispose();
                _rtcPeer = null;

                _isRemoved = true;

                Destroy(gameObject);
            });
        }

        //public void AddTracks()
        //{
        //    // 이미 추가된 트랙을 제외하고 추가한다.
        //    if (_videoTrack != null)
        //    {
        //        if (!_senderList.Exists(item => item.Track.Id == _videoTrack.Id))
        //        {
        //            var sender = _rtcPeer.AddTrack(_videoTrack);
        //            _senderList.Add(sender);
        //        }
        //    }

        //    if (_audioTrack != null)
        //    {
        //        if (!_senderList.Exists(item => item.Track.Id == _audioTrack.Id))
        //        {
        //            var sender = _rtcPeer.AddTrack(_audioTrack);
        //            _senderList.Add(sender);
        //        }
        //    }
        //}

        public void SetAudioTrackToAudioSource(AudioStreamTrack track)
        {
            _audioSource.SetTrack(track);
            _audioSource.loop = true;
            _audioSource.Play();
        }

        /// <summary>
        /// WebRTC 상태를 가져오기위한 코루틴을 수행, 종료
        /// </summary>
        /// <param name="enable"></param>
        public void EnableUpdateStats(bool enable)
        {
            //if (enable)
            //{
            //    if (_statsCoroutine == null)
            //    {
            //        _statsCoroutine = StartCoroutine(RtcStatsCoroutine());
            //    }
            //}
            //else
            //{
            //    if (_statsCoroutine != null)
            //    {
            //        StopCoroutine(_statsCoroutine);
            //        _statsCoroutine = null;
            //    }
            //}
        }

        private IEnumerator NegotiationPeer()
        {
            var opCreateOffer = _rtcPeer.CreateOffer();
            yield return opCreateOffer;

            if (opCreateOffer.IsError)
            {
                Debug.Log($"NegotiationPeer {opCreateOffer.Error}");
                yield break;
            }

            var offerDesc = opCreateOffer.Desc;
            yield return _rtcPeer.SetLocalDescription(ref offerDesc);
            //Debug.Log($"Offer from LocalPeer \n {offerDesc.sdp}");

            // 상대방에게 SDP 전송
            Packet packet = Packet.Create((short)ENetProtocol.NET_OFFER_SDP);
            packet.Push((int)offerDesc.type);
            packet.Push(offerDesc.sdp);
            Send(packet);
        }

        private IEnumerator ReceiveOffer(RTCSessionDescription desc)
        {
            Debug.Log("ReceiveOffer start");

            // 받은 SDP 정보로 설정
            var setRemoteDescription =
                _rtcPeer.SetRemoteDescription(ref desc);
            yield return setRemoteDescription;
            if (setRemoteDescription.IsError)
            {
                Debug.LogError(setRemoteDescription.Error);
                yield break;
            }
            _remoteDescriptionSet = true;
            FlushPendingIceCandidates();

            var opCreateAnswer = _rtcPeer.CreateAnswer();
            yield return opCreateAnswer;

            if (opCreateAnswer.IsError)
            {
                Debug.LogError(opCreateAnswer.Error);
                yield break;
            }

            var answerDesc = opCreateAnswer.Desc;
            yield return _rtcPeer.SetLocalDescription(ref answerDesc);
            //Debug.Log($"Answer from RemotePeer \n {answerDesc.sdp}");

            // SDP 응답
            Packet packet = Packet.Create((short)ENetProtocol.NET_ANSWER_SDP);
            packet.Push((int)answerDesc.type);
            packet.Push(answerDesc.sdp);
            Send(packet);
        }

        private IEnumerator ReceiveAnswer(RTCSessionDescription desc)
        {
            var setRemoteDescription =
                _rtcPeer.SetRemoteDescription(ref desc);
            yield return setRemoteDescription;
            if (setRemoteDescription.IsError)
            {
                Debug.LogError(setRemoteDescription.Error);
                yield break;
            }

            _remoteDescriptionSet = true;
            FlushPendingIceCandidates();
        }

        private void FlushPendingIceCandidates()
        {
            while (_pendingIceCandidates.Count > 0)
                AddIceCandidate(_pendingIceCandidates.Dequeue());
        }

        private void AddIceCandidate(RTCIceCandidate iceCandidate)
        {
            if (_rtcPeer.AddIceCandidate(iceCandidate))
                return;

            iceCandidate.Dispose();
            Debug.LogError(
                "AddIceCandidate failed after remote description");
        }

        private void OnIceCandidate(RTCIceCandidate rtcIceCandidate)
        {
            Debug.Log($"OnIceCandidate");
            // IceCandidate 전송
            Packet packet = Packet.Create((short) ENetProtocol.NET_ICE_CANDIDATE);
            packet.Push(rtcIceCandidate.Candidate);
            packet.Push(rtcIceCandidate.SdpMid);
            packet.Push(rtcIceCandidate.SdpMLineIndex != null);
            packet.Push(rtcIceCandidate.SdpMLineIndex ?? 0);
            Send(packet);
        }

        public void SendReqEnableStream(EStreamType streamType, bool enable)
        {
            var packet = Packet.Create((short)ENetProtocol.NET_REQ_ENABLE_STREAM);
            packet.Push(streamType);
            packet.Push(enable);
            Send(packet);
        }
    }
}

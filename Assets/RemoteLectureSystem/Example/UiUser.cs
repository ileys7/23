using System;
using UnityEngine;
using UnityEngine.UI;
using RemoteLectureSystem;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

namespace RemoteLectureSystemExample
{
    /// <summary>
    /// 서버에서 사용되는 유저용 UI
    /// </summary>
    public class UiUser : MonoBehaviour
    {
        #region Editor
        public RawImage rawImage;
        public Text textName;
        public Text textPing;
        public Button buttonVideo;
        public Image imageVideo;
        public Button buttonAudio;
        public Image imageAudio;
        public Button buttonMic;
        public Image imageMic;
        public Button buttonExpand;
        #endregion

        private Sprite _videoOn;
        private Sprite _videoOff;
        private Sprite _speakerOn;
        private Sprite _speakerOff;
        private Sprite _microphoneOn;
        private Sprite _microphoneOff;

        private UserPeer _user;

        private void Awake()
        {
            buttonVideo.onClick.AddListener(() => AcceptStream(EStreamType.Video));
            buttonAudio.onClick.AddListener(() => AcceptStream(EStreamType.Audio));
            buttonMic.onClick.AddListener(() =>
            {
                bool enable = !_user.IsEnabledStream(EStreamType.Audio);
                _user.streamState.EnableStream(EStreamType.Audio, enable);
            });
            buttonExpand.onClick.AddListener(() =>
            {
                var ui = FindObjectOfType<UiLargeScreenView>(true);
                ui.Open(rawImage.texture);
            });
        }

        private void Start()
        {
            _videoOn = Resources.Load<Sprite>("video_on");
            _videoOff = Resources.Load<Sprite>("video_off");
            _speakerOn = Resources.Load<Sprite>("speaker_on");
            _speakerOff = Resources.Load<Sprite>("speaker_off");
            _microphoneOn = Resources.Load<Sprite>("microphone_on");
            _microphoneOff = Resources.Load<Sprite>("microphone_off");

            OnReceiveSteamStateChanged(EStreamType.Video, EStreamState.None);
            OnReceiveSteamStateChanged(EStreamType.Audio, EStreamState.None);
        }

        private void Update()
        {
            textPing.text = $"{_user.GetPing()}ms";
            //rawImage.texture = _user.ReceivedTexture;
        }

        public void Init(UserPeer user)
        {
            _user = user;

            user.streamState.onReceiveStateChanged += OnReceiveSteamStateChanged;
            user.streamState.onSendStateChanged += OnSendSteamStateChanged;

            user.onVideoReceived += (tex) =>
            {
                rawImage.texture = tex;
                var admin = FindObjectOfType<ExampleAdmin>();
                admin.image.style.backgroundImage = new StyleBackground(tex as Texture2D);
            };
        }

        public void SetUserName(string userName)
        {
            textName.text = userName;
        }

        private void OnReceiveSteamStateChanged(EStreamType streamType, EStreamState streamState)
        {
            if (streamType == EStreamType.Video)
            {
                switch (streamState)
                {
                    case EStreamState.None:
                        imageVideo.sprite = _videoOff;
                        buttonVideo.GetComponent<Image>().color = Color.white;
                        break;
                    case EStreamState.ReqStream:
                        imageVideo.sprite = _videoOff;
                        buttonVideo.GetComponent<Image>().color = Color.green;
                        break;
                    case EStreamState.PlayStream:
                        imageVideo.sprite = _videoOn;
                        buttonVideo.GetComponent<Image>().color = Color.green;
                        break;
                }
            }
            else if (streamType == EStreamType.Audio)
            {
                switch (streamState)
                {
                    case EStreamState.None:
                        imageAudio.sprite = _speakerOff;
                        buttonAudio.GetComponent<Image>().color = Color.white;
                        break;
                    case EStreamState.ReqStream:
                        imageAudio.sprite = _speakerOff;
                        buttonAudio.GetComponent<Image>().color = Color.green;
                        break;
                    case EStreamState.PlayStream:
                        imageAudio.sprite = _speakerOn;
                        buttonAudio.GetComponent<Image>().color = Color.green;
                        break;
                }
            }
        }

        private void OnSendSteamStateChanged(EStreamType streamType, EStreamState streamState)
        {
            if (streamType == EStreamType.Audio)
            {
                switch (streamState)
                {
                    case EStreamState.None:
                    case EStreamState.ReqStream:
                        SetSendMicButton(false);
                        break;
                    case EStreamState.PlayStream:
                        SetSendMicButton(true);
                        break;
                }
            }
        }

        private void AcceptStream(EStreamType streamType)
        {
            _user.streamState.AcceptReceiveStream(streamType);
            //if (_user.userPeer.GetStreamState(streamType) == EStreamState.ReqStream)
            //{
            //    _user.userPeer.SendAcceptStream(streamType);
            //}
        }

        private void SetSendMicButton(bool send)
        {
            if (send)
            {
                imageMic.sprite = _microphoneOn;
                buttonMic.GetComponent<Image>().color = Color.green;
            }
            else
            {
                imageMic.sprite = _microphoneOff;
                buttonMic.GetComponent<Image>().color = Color.white;
            }
        }
    }
}
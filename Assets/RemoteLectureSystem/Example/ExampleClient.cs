using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using RemoteLectureSystem;

namespace RemoteLectureSystemExample
{
    public class ExampleClient : RTCClient<NetRemote>
    {
        public enum EDirection
        {
            Left,
            Right,
            Up,
            Down
        }

        #region Editor
        public InputField inputIP;
        public InputField inputName;
        public Button buttonStart;
        public Button buttonEnd;

        public Button buttonLeft;
        public Button buttonRight;
        public Button buttonUp;
        public Button buttonDown;

        public Camera captureCamera;
        public GameObject rotateObject;
        public GameObject moveObject;

        public Button buttonVideo;
        public Button buttonAudio;
        public Dropdown dropdownMic;
        #endregion

        private bool[] _moveDirections = new bool[4];

        protected override void OnAwake()
        {
#if UNITY_ANDROID
        Application.targetFrameRate = 60;
#endif
            buttonStart.onClick.AddListener(() =>
            {
                StartClient(captureCamera, dropdownMic.value, inputIP.text);
                buttonStart.interactable = false;
                buttonEnd.interactable = true;
            });

            buttonEnd.onClick.AddListener(() =>
            {
                EndClient();
                buttonStart.interactable = true;
                buttonEnd.interactable = false;
            });

            buttonVideo.onClick.AddListener(() =>
            {
                SendChangeStreamState(EStreamType.Video);
            });

            buttonAudio.onClick.AddListener(() =>
            {
                SendChangeStreamState(EStreamType.Audio);
            });

            onConnected += (connected, peer) =>
            {
                if (connected)
                {
                    peer.Init(inputName.text);
                    peer.streamState.onSendStateChanged += OnSteamSendStateChanged;
                }
                else
                {
                    buttonStart.interactable = true;
                    buttonEnd.interactable = false;
                }
            };

            onDisConnected += () =>
            {
                buttonStart.interactable = true;
                buttonEnd.interactable = false;
                ResetStreamState();
            };

            ResetStreamState();

            buttonEnd.interactable = false;

            AddMoveButtonTrigger(buttonLeft, EDirection.Left);
            AddMoveButtonTrigger(buttonRight, EDirection.Right);
            AddMoveButtonTrigger(buttonUp, EDirection.Up);
            AddMoveButtonTrigger(buttonDown, EDirection.Down);

            dropdownMic.AddOptions(Microphone.devices.ToList());
        }

        private void Update()
        {
            float t = Time.deltaTime;
            rotateObject.transform.Rotate(100 * t, 200 * t, 300 * t);

            if (Input.GetKey(KeyCode.W) || _moveDirections[(int)EDirection.Up])
            {
                moveObject.transform.position += new Vector3(0f, Time.deltaTime, 0f);
            }
            if (Input.GetKey(KeyCode.S) || _moveDirections[(int)EDirection.Down])
            {
                moveObject.transform.position += new Vector3(0f, -Time.deltaTime, 0f);
            }
            if (Input.GetKey(KeyCode.A) || _moveDirections[(int)EDirection.Left])
            {
                moveObject.transform.position += new Vector3(-Time.deltaTime, 0f, 0f);
            }
            if (Input.GetKey(KeyCode.D) || _moveDirections[(int)EDirection.Right])
            {
                moveObject.transform.position += new Vector3(Time.deltaTime, 0f, 0f);
            }
        }

        private void AddMoveButtonTrigger(Button button, EDirection moveDirection)
        {
            var trigger = button.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerDown;
            entry.callback.AddListener((data) =>
            {
                _moveDirections[(int)moveDirection] = true;
            });
            trigger.triggers.Add(entry);

            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerUp;
            entry.callback.AddListener((data) =>
            {
                _moveDirections[(int)moveDirection] = false;
            });
            trigger.triggers.Add(entry);
        }

        private void ResetStreamState()
        {
            OnSteamSendStateChanged(EStreamType.Video, EStreamState.None);
            OnSteamSendStateChanged(EStreamType.Audio, EStreamState.None);
        }

        private void OnSteamSendStateChanged(EStreamType streamType, EStreamState streamState)
        {
            Button button = null;
            string strTemp = string.Empty;
            if (streamType == EStreamType.Video)
            {
                button = buttonVideo;
                strTemp = "영상 ";
            }
            else if (streamType == EStreamType.Audio)
            {
                button = buttonAudio;
                strTemp = "음성 ";
            }

            switch (streamState)
            {
                case EStreamState.None:
                    strTemp += "요청";
                    break;
                case EStreamState.ReqStream:
                    strTemp += "요청중";
                    break;
                case EStreamState.PlayStream:
                    strTemp += "중지";
                    break;
            }

            button.GetComponentInChildren<Text>().text = strTemp;
        }
    }
}

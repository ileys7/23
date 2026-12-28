using UnityEngine;

namespace RemoteLectureSystem
{
    /// <summary>
    /// 마이크 사용을 위한 매니저
    /// </summary>
    public class MicManager : MonoBehaviour
    {
        private static MicManager _instance = null;

        public static MicManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = GameObject.FindObjectOfType<MicManager>();

                    if (_instance == null)
                    {
                        _instance = Instantiate<GameObject>(Resources.Load<GameObject>("MicManager")).GetComponent<MicManager>();
                    }
                }

                return _instance;
            }
        }

        //private AudioStreamTrack _audioStreamTrack;
        private AudioSource _micAudioSource;
        private string _deviceID;
        private int _minFreq;
        private int _maxFreq;
        private bool _init;

        public AudioSource MicAudioSource => _init ? _micAudioSource : null;

        public bool IsInit => _init;

        private void Awake()
        {
            _micAudioSource = gameObject.GetComponent<AudioSource>();
            _micAudioSource.loop = true;
        }

        public void InitMicrophone(string deviceID)
        {
            if (string.IsNullOrEmpty(deviceID))
                return;

            _deviceID = deviceID;
            GetMicCaps(deviceID);

            Debug.Log("StartMicrophone " + deviceID);
            _micAudioSource.clip = Microphone.Start(deviceID, true, 1, _maxFreq);

            while (!(Microphone.GetPosition(_deviceID) > 0)) { } // 딜레이를 줄인다
            _micAudioSource.Play();
            _init = true;
        }

        public void ReleaseMicrophone()
        {
            if (!_init)
                return;

            _micAudioSource.clip = null;
            _micAudioSource.Stop();//Stops the audio
            Microphone.End(_deviceID);//Stops the recording of the device
            _init = false;
        }

        void GetMicCaps(string deviceID)
        {
            Microphone.GetDeviceCaps(deviceID, out _minFreq, out _maxFreq);

            if (_maxFreq - _minFreq < 1)
            {
                _minFreq = 0;
                _maxFreq = 44100;
            }
        }
    }
}
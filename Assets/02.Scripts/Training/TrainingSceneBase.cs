using Sirenix.OdinInspector;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class TrainingSceneBase : MonoBehaviour
{
    #region Editor
    [SerializeField, BoxGroup("Base Data"), PropertySpace(0f, 5f)]
    private Transform _playerTransform;
    #endregion

    private TrainingData _curTrainingData;
    private VRPlayer _player;

    private bool _progressQuestion;
    //private int _curQuestionCount;
    private UI_CheckAnswer _uiCheckAnswer;
    private AudioSource _bgmAudioSource;

    private bool _useTimer;
    private bool _showTimeEndResult;
    private float _curTime;
    private bool _isPaused;
    private bool _isEnding;
    private bool _hasStartedTraining;


    private UI_Timer _uiTimer;

    protected virtual void OnInit() {}
    protected virtual void OnUpdate() {}
    protected abstract void OnStartTraining();
    protected abstract void OnEndTraining();
    protected abstract void OnStartQuestion();
    protected abstract void OnEndQuestion();

    public abstract ETrainingType TrainingType { get; }
    public TrainingData CurTrainingData => _curTrainingData;
    public VRPlayer Player => _player;
    public bool IsProgressQuestion => _progressQuestion;
    public bool IsPaused => _isPaused;
    public bool IsEnding => _isEnding;

    //public int CurQuestionCount => _curQuestionCount;

    public ReactiveProperty<int> Score = new ReactiveProperty<int>();
    public ReactiveProperty<int> CurQuestionCount = new ReactiveProperty<int>();

    public event System.Action<VRPlayer> onPlayerCreated;

    protected virtual void Awake()
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        DesktopTrainingTestController.PrepareDesktopScene();
#endif
        _curTrainingData = TrainingSetting.Data.FindData(TrainingType);

        if (_curTrainingData == null)
        {
            Debug.LogError($"TrainingSetting에 {TrainingType} 데이터가 없습니다.");
        }
    }

    protected virtual void Start()
    {
        var playerTransform = GetPlayerTransform();
        if (playerTransform == null)
        {
            Debug.LogError("PlayerTransform을 지정하세요.");
        }

        // 플레이어 생성
        var inst = Instantiate(Resources.Load("Player/VRPlayer")) as GameObject;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        DesktopTrainingTestController.PrepareDesktopScene();
#endif
        _player = inst.GetComponent<VRPlayer>();
        _player.transform.SetPositionAndRotation(playerTransform.position, playerTransform.rotation);
        onPlayerCreated?.Invoke(_player);

        // UI
        _uiCheckAnswer = UIManagerVR.Instance.GetUI<UI_CheckAnswer>();
        _uiTimer = UIManagerVR.Instance.GetUI<UI_Timer>();

        // BGM
        _bgmAudioSource = SoundManager.Instance.PlaySoundLoop(_curTrainingData.Bgm, _player.transform.position, 1f);

        OnInit();

        var rtcClient = RTCClient.Instance;
        if (rtcClient != null && rtcClient.IsWaitingForAdministratorStart)
        {
            Observable.Timer(System.TimeSpan.FromSeconds(0.5f))
                .Subscribe(_ =>
                {
                    if (rtcClient != null &&
                        rtcClient.IsWaitingForAdministratorStart)
                    {
                        UIManagerVR.Instance.GetUI<UI_TrainingGuide>()
                            .OpenWaitingForAdministrator(
                                _curTrainingData,
                                rtcClient.AssignedRoomName);
                        Debug.Log(
                            $"[RTC-CONTROL] WAITING UI scene={TrainingType}");
                    }
                })
                .AddTo(gameObject);
            Debug.Log(
                $"[RTC-CONTROL] READY scene={TrainingType} " +
                $"room={rtcClient.AssignedRoomName}");
            return;
        }

        Observable.Timer(System.TimeSpan.FromSeconds(2f)).Subscribe(_ =>
        {
            if (rtcClient != null &&
                rtcClient.ShouldStartTrainingFromAdministrator)
            {
                StartTrainingFromAdministrator();
            }
            else
            {
                StartTraining();
            }
        }).AddTo(gameObject);
    }

    private void Update()
    {
        var rtcClient = RTCClient.Instance;
        if (rtcClient != null && rtcClient.IsWaitingForAdministratorStart)
        {
            var waitingGuide = UIManagerVR.Instance.GetUI<UI_TrainingGuide>();
            if (waitingGuide != null &&
                !waitingGuide.gameObject.activeInHierarchy)
            {
                waitingGuide.OpenWaitingForAdministrator(
                    _curTrainingData,
                    rtcClient.AssignedRoomName);
            }
            return;
        }

        if (_isPaused || _isEnding)
            return;

        OnUpdate();

        if (_useTimer && IsProgressQuestion)
        {
            _curTime -= Time.deltaTime;
            _uiTimer.SetTime(_curTime);

            if (_curTime <= 0f)
            {
                if (_showTimeEndResult)
                {
                    SetQuestionResult(false, 0.2f);
                }
                else
                {
                    EndQuestion();
                }
            }
        }
    }

    public void StartTraining()
    {
        BeginTraining(false);
    }

    public void StartTrainingFromAdministrator()
    {
        BeginTraining(true);
    }

    private void BeginTraining(bool startQuestionImmediately)
    {
        if (_isEnding || _hasStartedTraining)
            return;

        _hasStartedTraining = true;

        // 시작 음성 후 시작
        float audioLength = 1f;
        if (GlobalSetting.Data.StartAudio)
        {
            PlaySound(GlobalSetting.Data.StartAudio);
            audioLength = GlobalSetting.Data.StartAudio.length + 0.5f;
        }
     
        Observable.Timer(System.TimeSpan.FromSeconds(audioLength + 0.2f)).Subscribe(_ =>
        {
            if (_isEnding)
                return;

            var guide = UIManagerVR.Instance.GetUI<UI_TrainingGuide>();
            UIManagerVR.Instance.GetUI<UI_Menu>().Open();
            OnStartTraining();

            if (startQuestionImmediately)
            {
                guide.Close();
                StartQuestion();
                Debug.Log(
                    $"[RTC-CONTROL] START synchronized scene={TrainingType}");
            }
            else
            {
                guide.OpenGuide(_curTrainingData, StartQuestion);
            }

        }).AddTo(gameObject);
    }

    public virtual void EndTraining()
    {
        CompleteTraining(false);
    }

    public void EndTrainingAndReturnToWaitingScene()
    {
        CompleteTraining(true);
    }

    private void CompleteTraining(bool returnToWaitingScene)
    {
        if (_isEnding)
        {
            if (returnToWaitingScene)
                LoadStartScene();
            return;
        }

        SetPaused(false);
        _isEnding = true;

        PlaySound(GlobalSetting.Data.EndAudio);
        OnEndTraining();

        if (returnToWaitingScene)
        {
            Debug.Log("[RTC-CONTROL] END returning to waiting scene");
            LoadStartScene();
            return;
        }

        UIManagerVR.Instance.GetUI<UI_TrainingGuide>().OpenEndTraining(Score.Value, LoadStartScene);
    }

    public void SetPaused(bool paused)
    {
        if (_isEnding || _isPaused == paused)
            return;

        _isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        Debug.Log($"Training {(paused ? "paused" : "resumed")} by administrator.");
    }

    protected virtual void OnDestroy()
    {
        if (!_isPaused)
            return;

        Time.timeScale = 1f;
        AudioListener.pause = false;
    }


    protected virtual void StartQuestion()
    {
        if (_isEnding || _progressQuestion)
            return;

        _progressQuestion = true;
        CurQuestionCount.Value++;
        OnStartQuestion();
    }

    public virtual void EndQuestion()
    {
        if (_isEnding)
            return;

        _progressQuestion = false;

        //if (_uiTimer)
        //{
        //    _uiTimer.Close();
        //}

        OnEndQuestion();

        Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            if (CurQuestionCount.Value >= _curTrainingData.TrainingCount)
            {
                EndTraining();
            }
            else
            {
                StartQuestion();
            }
        }).AddTo(this);
    }

    public virtual Transform GetPlayerTransform()
    {
        return _playerTransform;
    }

    public void PlaySound(AudioClip clip)
    {
        PlaySound(clip, _player.CenterCamera.transform.position);
    }

    public void PlaySound(AudioClip clip, Vector3 position)
    {
        if (clip == null)
            return;

        AudioSource.PlayClipAtPoint(clip, position);
    }

    public void SetQuestionResult(bool correct, float waitTime = 2f)
    {
        if (_isEnding)
            return;

        _progressQuestion = false;
        _uiCheckAnswer.Open(correct);
        if (correct)
        {
            Score.Value += _curTrainingData.QuestionPerScore;
            PlaySound(GlobalSetting.Data.CorrectAudio);
        }
        else
        {
            PlaySound(GlobalSetting.Data.IncorrectAudio);
        }

        Observable.Timer(System.TimeSpan.FromSeconds(waitTime))
            .Subscribe(_ => EndQuestion())
            .AddTo(this);
    }

    public void SetTimer(float timeLimit, bool showTimeEndResult = true)
    {
        if (_uiTimer == null)
        {
            Debug.LogError("UI_Timer가 존재하지 않습니다.");
        }

        _uiTimer.Open();
        _showTimeEndResult = showTimeEndResult;
        _curTime = timeLimit;
        _useTimer = true;
    }

    public void Restart()
    {
        SceneManager.LoadScene(_curTrainingData.scene.Name);
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    public void StartQuestionFromDesktopTest()
    {
        StartQuestion();
    }
#endif

    public void LoadStartScene()
    {
        SceneManager.LoadScene("Client");
        //SceneManager.LoadScene(GlobalSetting.Data.StartScene.Name);
    }
}

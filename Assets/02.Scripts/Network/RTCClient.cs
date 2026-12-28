using RemoteLectureSystem;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RTCClient : RTCClient<RTCRemotePeer>
{
    public enum ERecoveryExecutionPath
    {
        ActiveScene,
        SceneReload
    }

    //#region Editor
    //public Transform captureCameraParent;
    //#endregion

    private static RTCClient _instance;
    public static RTCClient Instance
    {
        get
        {
            if (_instance == null)
                _instance = FindObjectOfType<RTCClient>();
            return _instance;
        }
    }

    private const string SERVER_IP_KEY = "ServerIP";
    private const float STATUS_REPORT_INTERVAL_SECONDS = 1f;
    private const float AUTO_RECONNECT_DELAY_SECONDS = 3f;

    private Camera _camera;
    private bool _connecting;
    private List<RoomInfo> _roomList;
    private readonly List<RTCManagedUserEntry> _selectableUsers =
        new List<RTCManagedUserEntry>();
    private string _selectedUserId = string.Empty;
    private bool _userSelectionLocked;
    private bool _hasAdminRoomAssignment;
    private string _assignedRoomName = string.Empty;
    private bool _awaitingAdministratorStart;
    private ERemoteTrainingControl _remoteTrainingControl = ERemoteTrainingControl.Running;
    private ETrainingState _reportedTrainingState = ETrainingState.Wait;
    private float _trainingElapsedSeconds;
    private float _nextStatusReportAt;
    private int _statusReportSequence;
    private TrainingSceneBase _activeTraining;
    private bool _hasPendingRecoverySnapshot;
    private int _pendingRecoveryScore;
    private int _pendingRecoveryQuestionCount;
    private bool _autoReconnectScheduled;

    private enum ERemoteTrainingControl
    {
        Waiting,
        Running,
        Paused,
        EndRequested
    }

    public string UserName { get; set; }
    public int UserAge { get; set; }
    public EGender UserGender { get; set; }
    public List<RoomInfo> RoomList => _roomList;
    public ETrainingState ReportedTrainingState => _reportedTrainingState;
    public float TrainingElapsedSeconds => _trainingElapsedSeconds;
    public int StatusReportSequence => _statusReportSequence;
    public string FixedDeviceId => RTCDeviceIdentity.GetOrCreate();
    public IReadOnlyList<RTCManagedUserEntry> SelectableUsers =>
        _selectableUsers;
    public string SelectedUserId => _selectedUserId;
    public bool UserSelectionLocked => _userSelectionLocked;
    public bool HasAdminRoomAssignment => _hasAdminRoomAssignment;
    public string AssignedRoomName => _assignedRoomName;
    public bool IsWaitingForAdministratorStart =>
        _hasAdminRoomAssignment && _awaitingAdministratorStart;
    public bool ShouldStartTrainingFromAdministrator =>
        _hasAdminRoomAssignment &&
        !_awaitingAdministratorStart &&
        _reportedTrainingState == ETrainingState.Progress;
    public bool HasRecoverableTraining => HasRecoverableLocalTraining();

    public System.Action<List<RoomInfo>> onUpdateRoomList;
    public System.Action<IReadOnlyList<RTCManagedUserEntry>>
        onManagedUserListReceived;
    public System.Action<EManagedUserSelectionResult, string>
        onManagedUserSelectionCompleted;

    protected override void OnAwake()
    {
        if (_instance != null && _instance != this)
        {
            bool loadedStartScene =
                gameObject.scene.name == GlobalSetting.Data.StartScene.Name;
            Destroy(gameObject);

            if (loadedStartScene)
                _instance.StartLobby();
        }
        else
        {
            DontDestroyOnLoad(this);
            _instance = this;

            SceneManager.sceneLoaded += SceneLoaded;
        }
    }

    protected override void OnStart()
    {
        Debug.Log($"!!!D {SystemInfo.deviceType}");
        Debug.Log($"!!!D {SystemInfo.deviceModel}");
        Debug.Log($"!!!D {SystemInfo.deviceName}");

        // 캡쳐 카메라
        VRPlayer vrPlayer = FindObjectOfType<VRPlayer>();
        GameObject obj = new GameObject("Capture Camera");
        obj.transform.SetParent(vrPlayer.CenterCamera.transform);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localEulerAngles = Vector3.zero;
        _camera = obj.AddComponent<Camera>();

        Observable.Timer(System.TimeSpan.FromSeconds(1f))
            .Subscribe(_ =>
            {
                UIManagerVR.Instance.OpenOneUI<UI_ClientUserInfo>();
            });
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartClient();
        }

        RefreshLocalTrainingState();

        if (_reportedTrainingState == ETrainingState.Progress)
        {
            _trainingElapsedSeconds += Time.unscaledDeltaTime;
        }

        if (IsConnected && Time.realtimeSinceStartup >= _nextStatusReportAt)
        {
            SendTrainingStatus();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
    }

    private void OnEnable()
    {
        onConnected += OnConnected;
        onDisConnected += OnDisconnected;
    }

    private void OnDisable()
    {
        onConnected -= OnConnected;
        onDisConnected -= OnDisconnected;
        //if (Peer != null)
        //{
        //    Peer.streamState.onReceiveStateChanged -= OnSteamSendStateChanged;
        //}
    }

    public void StartClient()
    {
        if (IsConnected || _connecting)
            return;

        string serverIP = GetServerIP();
        if (string.IsNullOrWhiteSpace(serverIP))
        {
            UIManagerVR.Instance.OpenOneUI<UI_ClientSetting>();
            return;
        }

        StartClient(_camera, 0, serverIP);
        UIManagerVR.Instance.GetUI<UI_ClientPopupMessage>().OpenPopup("접속중 입니다...");

        _connecting = true;
    }

    private void OnConnected(bool connected, RTCRemotePeer peer)
    {
        if (connected)
        {
            _autoReconnectScheduled = false;
            if (!_userSelectionLocked)
            {
                UIManagerVR.Instance.OpenOneUI<UI_ClientUserInfo>();
            }
            else if (_activeTraining == null &&
                _reportedTrainingState != ETrainingState.Progress &&
                _reportedTrainingState != ETrainingState.Paused)
            {
                UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
            }
            else
            {
                Debug.Log("[RTC-RECONNECT] socket reconnected during training");
            }
        }
        else
        {
            if (HasRecoverableLocalTraining())
            {
                _userSelectionLocked = false;
                ScheduleAutoReconnect();
            }
            else
            {
                UIManagerVR.Instance.OpenOneUI<UI_ClientSetting>();
                ScheduleAutoReconnect();
            }
        }
        _connecting = false;
    }

    private void OnDisconnected()
    {
        if (HasRecoverableLocalTraining())
        {
            _userSelectionLocked = false;
            _connecting = false;
            ScheduleAutoReconnect();
            return;
        }

        ClearManagedUserSelection();
        if (_connecting)
        {
            UIManagerVR.Instance.OpenOneUI<UI_ClientSetting>();
        }
        else
        {
            UIManagerVR.Instance.OpenOneUI<UI_ClientUserInfo>();
        }

        _connecting = false;
    }

    private bool HasRecoverableLocalTraining()
    {
        return _activeTraining != null ||
               _reportedTrainingState == ETrainingState.Progress ||
               _reportedTrainingState == ETrainingState.Paused;
    }

    private void ScheduleAutoReconnect()
    {
        if (_autoReconnectScheduled || IsConnected)
            return;

        _autoReconnectScheduled = true;
        Debug.Log(
            $"[RTC-RECONNECT] retry scheduled in " +
            $"{AUTO_RECONNECT_DELAY_SECONDS:0} seconds");
        ScheduleReconnectTimer(() =>
            {
                _autoReconnectScheduled = false;
                if (!IsConnected && !_connecting)
                    StartClient();
            })
            .AddTo(this);
    }

    private static System.IDisposable ScheduleReconnectTimer(
        System.Action callback)
    {
        return Observable.Timer(
                System.TimeSpan.FromSeconds(AUTO_RECONNECT_DELAY_SECONDS))
            .ObserveOnMainThread()
            .Subscribe(_ => callback());
    }

    public static ERecoveryExecutionPath GetRecoveryExecutionPath(
        bool hasActiveTrainingScene)
    {
        return hasActiveTrainingScene
            ? ERecoveryExecutionPath.ActiveScene
            : ERecoveryExecutionPath.SceneReload;
    }

    public static ERecoveryExecutionPath ExecuteRecoveryPath(
        bool hasActiveTrainingScene,
        System.Action restoreActiveScene,
        System.Action requestSceneReload)
    {
        var path = GetRecoveryExecutionPath(hasActiveTrainingScene);
        if (path == ERecoveryExecutionPath.ActiveScene)
            restoreActiveScene();
        else
            requestSceneReload();
        return path;
    }

    public static void ApplyRecoverySnapshot(
        System.Action<int> setScore,
        System.Action<int> setQuestionCount,
        System.Action<bool> setPaused,
        ETrainingState state,
        int score,
        int currentTrainingCount)
    {
        setScore(score);
        setQuestionCount(currentTrainingCount);
        setPaused(state == ETrainingState.Paused);
    }

#if UNITY_EDITOR
    public static System.IDisposable ScheduleEditorTestReconnect(
        System.Action callback)
    {
        return ScheduleReconnectTimer(callback);
    }
#endif

    private void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var training = FindObjectOfType<TrainingSceneBase>();
        _activeTraining = training;
        if (training == null)
            return;

        // 플레이어 캡처 카메라 추가
        training.onPlayerCreated -= SetCaptureCamera;
        training.onPlayerCreated += SetCaptureCamera;

        training.Score.Subscribe(score =>
        {
            if (!IsConnected || Peer == null)
                return;

            var packet = Packet.Create((short) EProtocol.CS_SND_SCORE_CHANGED);
            packet.Push(score);
            Peer.Send(packet);
        }).AddTo(this);

        training.CurQuestionCount.Subscribe(count =>
        {
            if (!IsConnected || Peer == null)
                return;

            var packet = Packet.Create((short)EProtocol.CS_SND_COUNT_CHANGED);
            packet.Push(count);
            packet.Push(training.CurTrainingData.TrainingCount);
            Peer.Send(packet);
        }).AddTo(this); ;

        if (_hasPendingRecoverySnapshot)
        {
            training.Score.Value = _pendingRecoveryScore;
            training.CurQuestionCount.Value =
                _pendingRecoveryQuestionCount;
            _hasPendingRecoverySnapshot = false;
        }
        ApplyRemoteTrainingControl(training);
        SetReportedTrainingState(_reportedTrainingState, true);
    }

    public void StartLobby()
    {
        // 로비로 바로 진행
        Observable.Timer(System.TimeSpan.FromSeconds(1f))
            .Subscribe(_ =>
            {
                SetCaptureCamera(FindObjectOfType<VRPlayer>());
                UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
            });
    }

    private void SetCaptureCamera(VRPlayer player)
    {
        if (player == null || !IsConnected || Peer == null)
            return;

        GameObject obj = new GameObject("Capture Camera");
        obj.transform.SetParent(player.CenterCamera.transform);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localEulerAngles = Vector3.zero;
        var captureCamera = obj.AddComponent<Camera>();
        Peer.ChangeVideoStream(captureCamera);
    }

    public void SetServerIP(string ip)
    {
        PlayerPrefs.SetString(SERVER_IP_KEY, ip);
    }

    public void EnterRoom(int roomID)
    {
        UIManagerVR.Instance.GetUI<UI_ClientPopupMessage>()?.OpenPopup(
            "관리자 PC에서 방에 배정할 때까지 기다려 주세요.");
    }

    public string GetServerIP()
    {
        if (PlayerPrefs.HasKey(SERVER_IP_KEY))
            return PlayerPrefs.GetString(SERVER_IP_KEY);

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        return "127.0.0.1";
#else
        return string.Empty;
#endif
    }

    public void SetRoomList(List<RoomInfo> roomList)
    {
        _roomList = roomList;
        onUpdateRoomList?.Invoke(roomList);
    }

    public void SetManagedUserList(List<RTCManagedUserEntry> users)
    {
        _selectableUsers.Clear();
        if (users != null)
            _selectableUsers.AddRange(users);
        onManagedUserListReceived?.Invoke(_selectableUsers);

        if (HasRecoverableLocalTraining() &&
            !string.IsNullOrWhiteSpace(_selectedUserId) &&
            !_userSelectionLocked)
        {
            SelectManagedUser(_selectedUserId);
        }
    }

    public bool SelectManagedUser(string userId)
    {
        if (!IsConnected ||
            Peer == null ||
            _userSelectionLocked ||
            string.IsNullOrWhiteSpace(userId) ||
            _selectableUsers.All(user => user.userId != userId))
        {
            return false;
        }

        var packet = Packet.Create(
            (short)EProtocol.CS_REQ_SELECT_MANAGED_USER);
        packet.Push(userId);
        Peer.Send(packet);
        return true;
    }

    public void ApplyManagedUserSelection(
        EManagedUserSelectionResult result,
        string userId,
        string displayName)
    {
        if (result == EManagedUserSelectionResult.Success)
        {
            _selectedUserId = userId;
            UserName = displayName;
            _userSelectionLocked = true;
            Debug.Log(
                $"[RTC-USER-SELECT] client locked user={userId} " +
                $"device={FixedDeviceId}");
        }

        onManagedUserSelectionCompleted?.Invoke(result, displayName);
    }

    private void ClearManagedUserSelection()
    {
        _selectableUsers.Clear();
        _selectedUserId = string.Empty;
        UserName = string.Empty;
        _userSelectionLocked = false;
        ClearAdminRoomAssignment();
    }

    public void ExitRoom()
    {
        ClearAdminRoomAssignment();
        SetReportedTrainingState(ETrainingState.Wait, true);
        UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
        Packet packet = Packet.Create((short)EProtocol.CS_SND_ROOM_EXIT);
        Peer.Send(packet);
    }

    public void RoomRemoved()
    {
        ClearAdminRoomAssignment();
        SetReportedTrainingState(ETrainingState.Wait, true);

        if (GlobalSetting.Data.StartScene.Name == SceneManager.GetActiveScene().name)
        {
            UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
            return;
        }

        Debug.Log("RoomRemoved");
        //_instance.EndClient();
        Observable.Timer(System.TimeSpan.FromSeconds(1f))
            .Subscribe(_ =>
            {
                SceneManager.LoadScene(GlobalSetting.Data.StartScene.Name);
            })
            .AddTo(this);
    }

    public void ApplyAdminRoomAssignment(
        string roomName,
        ETrainingType trainingType,
        EDifficulty difficulty)
    {
        _hasAdminRoomAssignment = true;
        _assignedRoomName = roomName ?? string.Empty;
        _awaitingAdministratorStart = true;
        _remoteTrainingControl = ERemoteTrainingControl.Waiting;
        SetReportedTrainingState(ETrainingState.Wait, true);
        var data = TrainingSetting.Data.FindData(trainingType);
        if (data == null)
        {
            Debug.LogError(
                $"[RTC-ROOM-ASSIGN] training data missing: {trainingType}");
            return;
        }

        TrainingManager.Instance.PrepareTrainingScene(data, difficulty);
        Debug.Log(
            $"[RTC-ROOM-ASSIGN] client room={roomName} " +
            $"user={_selectedUserId} scene={data.scene.Name} waiting=true");
    }

    private void ClearAdminRoomAssignment()
    {
        _hasAdminRoomAssignment = false;
        _assignedRoomName = string.Empty;
        _awaitingAdministratorStart = false;
    }

    public void PrepareRemoteTrainingStart()
    {
        _awaitingAdministratorStart = false;
        _remoteTrainingControl = ERemoteTrainingControl.Running;
        _trainingElapsedSeconds = 0f;
        SetReportedTrainingState(ETrainingState.Progress, true);
    }

    public void SetRemoteTrainingPaused(bool paused)
    {
        _remoteTrainingControl = paused
            ? ERemoteTrainingControl.Paused
            : ERemoteTrainingControl.Running;
        SetReportedTrainingState(
            paused ? ETrainingState.Paused : ETrainingState.Progress,
            true);

        var training = FindObjectOfType<TrainingSceneBase>();
        if (training != null)
        {
            training.SetPaused(paused);
        }
    }

    public void EndRemoteTraining()
    {
        _remoteTrainingControl = ERemoteTrainingControl.EndRequested;
        SetReportedTrainingState(ETrainingState.Complete, true);

        var training = FindObjectOfType<TrainingSceneBase>();
        if (training != null)
        {
            training.EndTrainingAndReturnToWaitingScene();
        }
    }

    public void RestoreRemoteTrainingSession(
        ETrainingType trainingType,
        EDifficulty difficulty,
        ETrainingState state,
        float elapsedSeconds,
        int score,
        int currentTrainingCount,
        int totalTrainingCount,
        string sessionId)
    {
        _trainingElapsedSeconds = Mathf.Max(0f, elapsedSeconds);
        _reportedTrainingState = state;
        _remoteTrainingControl = state == ETrainingState.Paused
            ? ERemoteTrainingControl.Paused
            : ERemoteTrainingControl.Running;
        _pendingRecoveryScore = score;
        _pendingRecoveryQuestionCount = currentTrainingCount;
        _hasPendingRecoverySnapshot = true;

        var training = FindObjectOfType<TrainingSceneBase>();
        ExecuteRecoveryPath(
            training != null,
            () =>
            {
                _activeTraining = training;
                ApplyRecoverySnapshot(
                    value => training.Score.Value = value,
                    value => training.CurQuestionCount.Value = value,
                    training.SetPaused,
                    state,
                    score,
                    currentTrainingCount);
                _hasPendingRecoverySnapshot = false;
                SetReportedTrainingState(state, true);
                Debug.Log(
                    $"[RTC-RECONNECT] active scene restored " +
                    $"session={sessionId} state={state} " +
                    $"elapsed={elapsedSeconds:0.0} score={score} " +
                    $"count={currentTrainingCount}/{totalTrainingCount}");
            },
            () =>
            {
                var data = TrainingSetting.Data.FindData(trainingType);
                if (data == null)
                {
                    Debug.LogError(
                        $"[RTC-RECONNECT] recovery training data missing: " +
                        $"{trainingType}");
                    return;
                }

                TrainingManager.Instance.StartTraining(data, difficulty);
                Debug.Log(
                    $"[RTC-RECONNECT] scene reload requested " +
                    $"session={sessionId} state={state} " +
                    $"elapsed={elapsedSeconds:0.0}");
            });
    }

    private void ApplyRemoteTrainingControl(TrainingSceneBase training)
    {
        switch (_remoteTrainingControl)
        {
            case ERemoteTrainingControl.Waiting:
                break;
            case ERemoteTrainingControl.Running:
                training.SetPaused(false);
                break;
            case ERemoteTrainingControl.Paused:
                training.SetPaused(true);
                break;
            case ERemoteTrainingControl.EndRequested:
                Observable.NextFrame()
                    .Subscribe(_ =>
                    {
                        if (training != null)
                        {
                            training.EndTrainingAndReturnToWaitingScene();
                        }
                    })
                    .AddTo(training);
                break;
        }
    }

    private void RefreshLocalTrainingState()
    {
        if (_awaitingAdministratorStart)
        {
            SetReportedTrainingState(ETrainingState.Wait, false);
            return;
        }

        var training = _activeTraining;
        if (training == null)
            return;

        var state = training.IsEnding
            ? ETrainingState.Complete
            : training.IsPaused
                ? ETrainingState.Paused
                : ETrainingState.Progress;
        SetReportedTrainingState(state, false);
    }

    private void SetReportedTrainingState(ETrainingState state, bool sendImmediately)
    {
        if (_reportedTrainingState == state && !sendImmediately)
            return;

        _reportedTrainingState = state;
        if (sendImmediately && IsConnected)
        {
            SendTrainingStatus();
        }
    }

    private void SendTrainingStatus()
    {
        if (!IsConnected || Peer == null)
            return;

        var training = _activeTraining;
        var packet = Packet.Create((short)EProtocol.CS_SND_TRAINING_STATUS);
        packet.Push(_reportedTrainingState);
        packet.Push(_trainingElapsedSeconds);
        packet.Push(training != null ? training.Score.Value : 0);
        packet.Push(training != null ? training.CurQuestionCount.Value : 0);
        packet.Push(training != null && training.CurTrainingData != null
            ? training.CurTrainingData.TrainingCount
            : 0);
        packet.Push(SystemInfo.deviceName);
        Peer.Send(packet);

        _statusReportSequence++;
        _nextStatusReportAt =
            Time.realtimeSinceStartup + STATUS_REPORT_INTERVAL_SECONDS;
    }

}

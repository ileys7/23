using RemoteLectureSystem;
using System;
using System.Linq;
using UnityEngine;

public class RTCUserPeer : UserPeer
{
    private readonly string _connectionParticipantId =
        $"CON-{Guid.NewGuid():N}";
    private string _fixedDeviceId = string.Empty;
    private string _userName;
    private string _selectedUserId = string.Empty;
    private string _selectedUserName = string.Empty;
    private string _sessionUserId = string.Empty;
    private string _sessionUserName = string.Empty;
    private int _userAge;
    private EGender _userGender;
    private int _score;
    private int _totalTrainingCount;
    private int _curTrainingCount;
    private string _deviceName = string.Empty;
    private ETrainingState _trainingState = ETrainingState.Wait;
    private float _trainingElapsedSeconds;
    private float _lastStatusReportAt = -1f;
    private int _statusReportCount;
    private string _trainingSessionId;
    private string _trainingStartedAtUtc;
    private bool _trainingResultRecorded;
    private ETrainingEndReason? _pendingEndReason;

    private TrainingRoom _room;
    public Widget_UserItem _ui;
    private Texture _videoTexture;

    public TrainingRoom Room
    {
        get => _room;
        set => _room = value;
    }

    public Widget_UserItem UI => _ui;

    public string UserName => HasSelectedManagedUser
        ? _selectedUserName
        : _userName;
    public string SelectedUserId => _selectedUserId;
    public string SelectedUserName => _selectedUserName;
    public bool HasSelectedManagedUser =>
        !string.IsNullOrWhiteSpace(_selectedUserId);
    public string ParticipantId => string.IsNullOrWhiteSpace(_fixedDeviceId)
        ? _connectionParticipantId
        : _fixedDeviceId;
    public string FixedDeviceId => _fixedDeviceId;
    public int UserAge => _userAge;
    public EGender UserGender => _userGender;
    public int Score => _score;
    public int TotalTrainingCount => _totalTrainingCount;
    public int CurTrainingCount => _curTrainingCount;
    public string DeviceName => _deviceName;
    public string DeviceAlias => RTCServer.Instance.DeviceRegistry.GetAlias(
        ParticipantId,
        _deviceName);
    public string AssignedUserId =>
        RTCServer.Instance.DeviceRegistry.GetAssignedUserId(ParticipantId);
    public string AssignedUserName =>
        RTCServer.Instance.ManagedUsers.Get(AssignedUserId)?.displayName
        ?? string.Empty;
    public ETrainingState TrainingState => _trainingState;
    public float TrainingElapsedSeconds => _trainingElapsedSeconds;
    public float SecondsSinceLastStatusReport => _lastStatusReportAt < 0f
        ? float.PositiveInfinity
        : Time.realtimeSinceStartup - _lastStatusReportAt;
    public int StatusReportCount => _statusReportCount;
    public Texture VideoTexture => _videoTexture;
    public string TrainingSessionId => _trainingSessionId;
    public bool IsReadyForTraining =>
        HasSelectedManagedUser &&
        !string.IsNullOrWhiteSpace(_fixedDeviceId) &&
        _statusReportCount > 0 &&
        _trainingState == ETrainingState.Wait &&
        RTCServer.Instance.DeviceRegistry.GetHealth(
            RTCServer.Instance.DeviceRegistry.Get(_fixedDeviceId)) ==
            ERTCDeviceConnectionHealth.Online;

    public string TrainingReadinessText
    {
        get
        {
            if (!HasSelectedManagedUser)
                return "사용자 선택 대기";
            if (string.IsNullOrWhiteSpace(_fixedDeviceId))
                return "장치 확인 중";
            if (_statusReportCount == 0)
                return "상태 수신 대기";
            if (_trainingState == ETrainingState.Progress ||
                _trainingState == ETrainingState.Paused)
                return "훈련 중";
            if (_trainingState == ETrainingState.Complete)
                return "완료 처리 중";

            var health = RTCServer.Instance.DeviceRegistry.GetHealth(
                RTCServer.Instance.DeviceRegistry.Get(_fixedDeviceId));
            return health == ERTCDeviceConnectionHealth.Online
                ? "준비 완료"
                : $"통신 {RTCDeviceRegistry.GetHealthText(health)}";
        }
    }

    public void Init()
    {
        onRemoved += OnRemoved;

        _ui = new Widget_UserItem();
        _ui.Init(UIManager.Instance.GetUI<UI_AdminMain>().widgetUserItem.Instantiate());

        onVideoReceived += (tex) =>
        {
            _ui.SetVideoTexture(tex);
            _videoTexture = tex;
        };
    }
    
    //public void StartTraining(ETrainingType trainingType, EDifficulty difficulty)
    //{
    //    var packet = Packet.Create((short)EProtocol.SC_REQ_TRAINING_START);
    //    packet.Push((int)trainingType);
    //    packet.Push((int)difficulty);
    //    Send(packet);
    //}

    protected override void OnMessage(Packet msg)
    {
        EProtocol protocolID = (EProtocol)msg.PopProtocolID();

        switch (protocolID)
        {
            case EProtocol.CS_ACK_USER_INFO:
                // 유저정보 응답 받았을시 처리
                _userName = msg.PopString();
                _userAge = msg.PopInt32();
                _userGender = msg.PopEnum<EGender>();

                _ui.SetUser(this);
                CheckEnableVideoStream();
                UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();

                Send(RTCServer.Instance.CreateRoomListPacket());
                break;
            case EProtocol.CS_REQ_SELECT_MANAGED_USER:
                HandleManagedUserSelection(msg.PopString());
                break;
            case EProtocol.CS_SND_ROOM_EXIT:
                if (_room != null)
                {
                    _room.RemoveUser(this);
                }
                break;
            case EProtocol.CS_SND_SCORE_CHANGED:
                _score = msg.PopInt32();
                _ui.UpdateInfo();
                break;
            case EProtocol.CS_SND_COUNT_CHANGED:
                _curTrainingCount = msg.PopInt32();
                _totalTrainingCount = msg.PopInt32();
                _ui.UpdateInfo();
                break;
            case EProtocol.CS_SND_TRAINING_STATUS:
                ApplyTrainingStatus(
                    msg.PopEnum<ETrainingState>(),
                    msg.PopFloat(),
                    msg.PopInt32(),
                    msg.PopInt32(),
                    msg.PopInt32(),
                    msg.PopString());
                break;
            case EProtocol.CS_SND_DEVICE_IDENTITY:
                ApplyDeviceIdentity(msg.PopString(), msg.PopString());
                break;
            case EProtocol.CS_REQ_ENTER_ROOM:
                msg.PopInt32();
                SendRoomAssignmentFailure(ERoomEnterResult.Fail);
                Debug.LogWarning(
                    "[RTC-ROOM-ASSIGN] client self-entry rejected; " +
                    "administrator assignment is required");
                break;
        }
    }

    public void SendManagedUserList()
    {
        var users = RTCServer.Instance.ManagedUsers.Users
            .OrderBy(user => user.displayName)
            .ThenBy(user => user.userId)
            .ToArray();
        var packet = Packet.Create(
            (short)EProtocol.SC_SND_MANAGED_USER_LIST);
        packet.Push(users.Length);
        foreach (var user in users)
        {
            packet.Push(user.userId);
            packet.Push(user.displayName);
        }
        Send(packet);
    }

    public void ApplyManagedUserSelection(RTCManagedUserEntry user)
    {
        if (user == null || HasSelectedManagedUser)
            return;

        _selectedUserId = user.userId;
        _selectedUserName = user.displayName;
        _userName = user.displayName;
        _ui.SetUser(this);
        CheckEnableVideoStream();
        Send(RTCServer.Instance.CreateRoomListPacket());
        Debug.Log(
            $"[RTC-USER-SELECT] locked user={_selectedUserId} " +
            $"device={_fixedDeviceId}");
    }

    public void SendRoomAssignment(TrainingRoom room)
    {
        var packet = Packet.Create(
            (short)EProtocol.SC_SND_ADMIN_ROOM_ASSIGNMENT);
        packet.Push(true);
        packet.Push(room.RoomName);
        packet.Push(room.TrainingType);
        packet.Push(room.Difficulty);
        Send(packet);
    }

    public void SendLobbyAssignment()
    {
        var packet = Packet.Create(
            (short)EProtocol.SC_SND_ADMIN_ROOM_ASSIGNMENT);
        packet.Push(false);
        Send(packet);
    }

    private void HandleManagedUserSelection(string userId)
    {
        var result = RTCServer.Instance.TrySelectManagedUser(
            this,
            userId,
            out var selectedUser);
        var packet = Packet.Create(
            (short)EProtocol.SC_ACK_SELECT_MANAGED_USER);
        packet.Push(result);
        packet.Push(selectedUser?.userId ?? string.Empty);
        packet.Push(selectedUser?.displayName ?? string.Empty);
        Send(packet);

        if (result != EManagedUserSelectionResult.Success)
        {
            Debug.LogWarning(
                $"[RTC-USER-SELECT] rejected result={result} " +
                $"user={userId} device={_fixedDeviceId}");
        }
    }

    private void SendRoomAssignmentFailure(ERoomEnterResult result)
    {
        var packet = Packet.Create((short)EProtocol.SC_ACK_ENTER_ROOM);
        packet.Push(result);
        Send(packet);
    }

    private void OnRemoved(WebRTCPeer peer)
    {
        if (_room != null)
        {
            _room.RemoveUser(this);
        }

        // UI 제거
        //Object.Destroy(_uiUser.gameObject);
    }

    public void ClearTrainingData()
    {
        _score = 0;
        _curTrainingCount = 0;
        _totalTrainingCount = 0;
        _trainingState = ETrainingState.Wait;
        _trainingElapsedSeconds = 0f;
        _lastStatusReportAt = -1f;
        _statusReportCount = 0;
        _ui?.UpdateInfo();
    }

    public void CheckEnableVideoStream()
    {
        SendReqEnableStream(EStreamType.Video, _room == RTCServer.Instance.SelectedRoom);
    }

    public void BeginTrainingSession(string sessionId, DateTime startedAtUtc)
    {
        _trainingSessionId = sessionId;
        _trainingStartedAtUtc = startedAtUtc.ToUniversalTime().ToString("O");
        _sessionUserId = _selectedUserId;
        _sessionUserName = _selectedUserName;
        _trainingResultRecorded = false;
        _pendingEndReason = null;
    }

    public bool HasTrainingResult => _trainingResultRecorded;

    public void RequestTrainingEnd(ETrainingEndReason endReason)
    {
        _pendingEndReason = endReason;
    }

    public bool RecordTrainingResult(ETrainingEndReason endReason)
    {
        if (_trainingResultRecorded ||
            string.IsNullOrEmpty(_trainingSessionId) ||
            _room == null)
        {
            return false;
        }

        var record = new TrainingResultRecord
        {
            sessionId = _trainingSessionId,
            participantId = ParticipantId,
            fixedDeviceId = _fixedDeviceId,
            deviceAlias = DeviceAlias,
            managedUserId = !string.IsNullOrWhiteSpace(_sessionUserId)
                ? _sessionUserId
                : AssignedUserId,
            reportedUserName = UserName,
            roomId = _room.RoomID,
            roomName = _room.RoomName,
            trainingType = _room.TrainingType,
            difficulty = _room.Difficulty,
            userName = !string.IsNullOrWhiteSpace(_sessionUserName)
                ? _sessionUserName
                : !string.IsNullOrWhiteSpace(AssignedUserName)
                    ? AssignedUserName
                    : string.IsNullOrWhiteSpace(UserName)
                    ? "Unknown User"
                    : UserName,
            deviceName = string.IsNullOrWhiteSpace(_deviceName) ? "Unknown Device" : _deviceName,
            startedAtUtc = _trainingStartedAtUtc,
            endedAtUtc = DateTime.UtcNow.ToString("O"),
            activeElapsedSeconds = _trainingElapsedSeconds,
            score = _score,
            currentTrainingCount = _curTrainingCount,
            totalTrainingCount = _totalTrainingCount,
            endReason = endReason
        };

        _trainingResultRecorded = RTCServer.Instance.RecordTrainingResult(record);
        return _trainingResultRecorded;
    }

    public RTCReconnectState CreateReconnectState()
    {
        if (string.IsNullOrWhiteSpace(_fixedDeviceId) ||
            _room == null ||
            (_room.State != ETrainingState.Progress &&
             _room.State != ETrainingState.Paused) ||
            _trainingResultRecorded)
        {
            return null;
        }

        return new RTCReconnectState
        {
            fixedDeviceId = _fixedDeviceId,
            selectedUserId = _selectedUserId,
            selectedUserName = _selectedUserName,
            room = _room,
            sessionId = _trainingSessionId,
            startedAtUtc = _trainingStartedAtUtc,
            trainingState = _room.State,
            elapsedSeconds = _trainingElapsedSeconds,
            score = _score,
            currentTrainingCount = _curTrainingCount,
            totalTrainingCount = _totalTrainingCount,
            deviceName = _deviceName,
            capturedAtUtc = DateTime.UtcNow
        };
    }

    public void RestoreReconnectState(RTCReconnectState state)
    {
        if (state == null || state.fixedDeviceId != _fixedDeviceId)
            return;

        _trainingSessionId = state.sessionId;
        _trainingStartedAtUtc = state.startedAtUtc;
        _selectedUserId = state.selectedUserId;
        _selectedUserName = state.selectedUserName;
        _userName = state.selectedUserName;
        _sessionUserId = state.selectedUserId;
        _sessionUserName = state.selectedUserName;
        _trainingState = state.trainingState;
        _trainingElapsedSeconds = state.elapsedSeconds;
        _score = state.score;
        _curTrainingCount = state.currentTrainingCount;
        _totalTrainingCount = state.totalTrainingCount;
        _deviceName = state.deviceName;
        _trainingResultRecorded = false;
        _pendingEndReason = null;
        _ui?.UpdateInfo();
    }

    private void ApplyTrainingStatus(
        ETrainingState state,
        float elapsedSeconds,
        int score,
        int currentTrainingCount,
        int totalTrainingCount,
        string deviceName)
    {
        var previousTrainingState = _trainingState;
        _trainingState = state;
        _trainingElapsedSeconds = elapsedSeconds;
        _score = score;
        _curTrainingCount = currentTrainingCount;
        _totalTrainingCount = totalTrainingCount;
        _deviceName = deviceName;
        _lastStatusReportAt = Time.realtimeSinceStartup;
        _statusReportCount++;
        if (!string.IsNullOrWhiteSpace(_fixedDeviceId))
        {
            RTCServer.Instance.DeviceRegistry.MarkStatusReceived(
                _fixedDeviceId,
                _deviceName);
        }
        _ui?.UpdateInfo();

        if (previousTrainingState != ETrainingState.Complete &&
            _trainingState == ETrainingState.Complete)
        {
            RecordTrainingResult(
                _pendingEndReason ?? ETrainingEndReason.Natural);
        }
    }

    private void ApplyDeviceIdentity(
        string fixedDeviceId,
        string deviceName)
    {
        if (string.IsNullOrWhiteSpace(fixedDeviceId))
            return;

        _fixedDeviceId = fixedDeviceId.Trim();
        if (!string.IsNullOrWhiteSpace(deviceName))
            _deviceName = deviceName.Trim();
        RTCServer.Instance.RegisterDevice(_fixedDeviceId, _deviceName);
        SendManagedUserList();
        _ui?.UpdateInfo();
    }

#if UNITY_EDITOR
    public void SetEditorTestIdentity(string userName)
    {
        _userName = userName;
        _ui?.SetUser(this);
    }

    public void SetEditorTestDeviceIdentity(
        string fixedDeviceId,
        string deviceName)
    {
        ApplyDeviceIdentity(fixedDeviceId, deviceName);
    }

    public void ApplyEditorTestTrainingStatus(
        ETrainingState state,
        float elapsedSeconds,
        int score,
        int currentTrainingCount,
        int totalTrainingCount,
        string deviceName)
    {
        ApplyTrainingStatus(
            state,
            elapsedSeconds,
            score,
            currentTrainingCount,
            totalTrainingCount,
            deviceName);
    }
#endif
}

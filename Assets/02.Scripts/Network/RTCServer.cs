using RemoteLectureSystem;
using System.Collections.Generic;
using System.Linq;
using UniRx;
using UnityEngine;

public sealed class RTCReconnectState
{
    public string fixedDeviceId;
    public string selectedUserId;
    public string selectedUserName;
    public TrainingRoom room;
    public string sessionId;
    public string startedAtUtc;
    public ETrainingState trainingState;
    public float elapsedSeconds;
    public int score;
    public int currentTrainingCount;
    public int totalTrainingCount;
    public string deviceName;
    public System.DateTime capturedAtUtc;
}

public class RTCServer : RTCAdmin<RTCUserPeer>
{
    private const double ReconnectStateLifetimeSeconds = 120d;
    private static RTCServer _instance = null;
    public static RTCServer Instance => _instance;

    private string _ip;
    private List<TrainingRoom> _roomList = new List<TrainingRoom>();
    private TrainingRoom _selectedRoom;
    private readonly TrainingResultStore _trainingResults = new TrainingResultStore();
    private readonly RTCDeviceRegistry _deviceRegistry = new RTCDeviceRegistry();
    private readonly RTCManagedUserRegistry _managedUsers =
        new RTCManagedUserRegistry();
    private readonly Dictionary<(string deviceId, string userId), RTCReconnectState> _reconnectStates =
        new Dictionary<(string deviceId, string userId), RTCReconnectState>();

    public string IP => _ip;
    public IReadOnlyList<TrainingRoom> RoomList => _roomList;
    public TrainingRoom SelectedRoom => _selectedRoom;
    public TrainingResultStore TrainingResults => _trainingResults;
    public RTCDeviceRegistry DeviceRegistry => _deviceRegistry;
    public RTCManagedUserRegistry ManagedUsers => _managedUsers;
    public TrainingResultExportInfo? LastResultExport { get; private set; }

    public event System.Action<TrainingRoom> onRoomSelected;

    protected override void OnAwake()
    {
        onClientConnected += OnClientConnected;
        onClientRemoved += OnClientRemoved;
        _ip = GetLocalIP();
        _instance = this;

        UIManager.Instance.Init();
        _trainingResults.onChanged += OnTrainingResultsChanged;
        _deviceRegistry.onChanged += OnDeviceRegistryChanged;
        _managedUsers.onChanged += OnManagedUsersChanged;
        var loadedResultCount = _trainingResults.LoadLatest();
        if (loadedResultCount > 0)
        {
            Debug.Log($"[RTC-RESULTS] Loaded previous results count={loadedResultCount}");
        }
        var loadedDeviceCount = _deviceRegistry.Load();
        if (loadedDeviceCount > 0)
        {
            Debug.Log($"[RTC-DEVICE] Loaded registry count={loadedDeviceCount}");
        }
        var loadedUserCount = _managedUsers.Load();
        if (loadedUserCount > 0)
        {
            Debug.Log($"[RTC-USERS] Loaded registry count={loadedUserCount}");
        }
    }

    protected override void OnStart()
    {
        UIManager.Instance.GetUI<UI_AdminStart>().ShowScreen();
    }

    public new void StartAdmin(int micIndex = -1)
    {
        if (IsStarted)
        {
            Debug.LogWarning(
                "[RTC-SERVER] StartAdmin ignored because the listener is already running.");
            return;
        }

        base.StartAdmin(micIndex);
    }

    private void OnDestroy()
    {
        if (IsStarted)
        {
            EndAdmin();
            Debug.Log("[RTC-SERVER] signaling listener stopped on destroy");
        }

        onClientConnected -= OnClientConnected;
        onClientRemoved -= OnClientRemoved;
        _trainingResults.onChanged -= OnTrainingResultsChanged;
        _deviceRegistry.onChanged -= OnDeviceRegistryChanged;
        _managedUsers.onChanged -= OnManagedUsersChanged;

        if (_instance == this)
            _instance = null;
    }

    private void OnClientConnected(RTCUserPeer peer)
    {
        // 접속시 유저 정보를 요청한다.
        peer.Init();
        Packet packet = Packet.Create((short)EProtocol.SC_REQ_USER_INFO);
        peer.Send(packet);
    
        //UpdateInfo();
    }

    private void OnClientRemoved(RTCUserPeer peer)
    {
        if (!string.IsNullOrWhiteSpace(peer.FixedDeviceId))
        {
            CaptureReconnectState(peer);
            if (!UserList.Any(user => user.FixedDeviceId == peer.FixedDeviceId))
                _deviceRegistry.MarkDisconnected(peer.FixedDeviceId);
        }
        UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();
    }

    public bool CaptureReconnectState(RTCUserPeer peer)
    {
        var state = peer?.CreateReconnectState();
        if (state == null)
            return false;

        _reconnectStates[(state.fixedDeviceId, state.selectedUserId)] = state;
        Debug.Log(
            $"[RTC-RECONNECT] captured device={state.fixedDeviceId} " +
            $"room={state.room.RoomID} state={state.trainingState} " +
            $"elapsed={state.elapsedSeconds:0.0}");
        return true;
    }

    public bool TryRestoreReconnect(RTCUserPeer peer)
    {
        if (peer == null || !peer.HasSelectedManagedUser ||
            string.IsNullOrWhiteSpace(peer.FixedDeviceId))
            return false;

        var key = (peer.FixedDeviceId, peer.SelectedUserId);
        if (!_reconnectStates.TryGetValue(key, out var state))
        {
            return false;
        }

        var expired =
            (System.DateTime.UtcNow - state.capturedAtUtc).TotalSeconds >
            ReconnectStateLifetimeSeconds;
        var validRoom =
            state.room != null &&
            _roomList.Contains(state.room) &&
            (state.room.State == ETrainingState.Progress ||
             state.room.State == ETrainingState.Paused);
        if (expired || !validRoom)
        {
            _reconnectStates.Remove(key);
            return false;
        }

        if (!state.room.RestoreUser(peer))
            return false;

        peer.RestoreReconnectState(state);
        state.room.SendReconnectRecovery(peer, state);
        _reconnectStates.Remove(key);
        Debug.Log(
            $"[RTC-RECONNECT] restored device={peer.FixedDeviceId} " +
            $"room={state.room.RoomID} state={state.trainingState} " +
            $"elapsed={state.elapsedSeconds:0.0}");
        return true;
    }

    public void CreateRoom(string roomName, ETrainingType trainingType, EDifficulty difficulty)
    {
        TrainingRoom room = new TrainingRoom(roomName, trainingType, difficulty);
        _roomList.Add(room);

        // UI
        UIManager.Instance.GetUI<UI_AdminMain>().UpdateRoomList();
        SendRoomInfo();
    }

    public void RemoveRoom(TrainingRoom _room)
    {
        if (_room == null)
            return;

        _room.Release();
        _roomList.Remove(_room);

        if (_selectedRoom == _room)
        {
            SelectRoom(null);
        }
        else
        {
            var admin = UIManager.Instance.GetUI<UI_AdminMain>();
            admin.UpdateRoomList();
            admin.UpdateUserList();
        }
        SendRoomInfo();
    }

    public void SelectRoom(TrainingRoom room)
    {
        if (room != null && !_roomList.Contains(room))
        {
            room = null;
        }

        _selectedRoom = room;

        foreach (var user in UserList)
        {
            user.CheckEnableVideoStream();
        }

        UIManager.Instance.GetUI<UI_AdminMain>().UpdateRoomList();
        UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();
        onRoomSelected?.Invoke(room);
    }

    public List<RTCUserPeer> GetLobbyUsers()
    {
        List<RTCUserPeer> lobbyUsers = new List<RTCUserPeer>();
        foreach (var user in UserList)
        {
            if (user.Room == null && user.HasSelectedManagedUser)
            {
                lobbyUsers.Add(user);
            }
        }

        return lobbyUsers;
    }

    public void SendRoomInfo()
    {
        SendAll(CreateRoomListPacket());
    }

    public TrainingRoom GetRoom(int roomID)
    {
        return _roomList.Find(item => item.RoomID == roomID);
    }

    public List<RTCUserPeer> GetCurRoomUser()
    {
        if (_selectedRoom == null)
        {
            return GetLobbyUsers();
        }
        else
        {
            return _selectedRoom.UserList;
        }
    }

    public Packet CreateRoomListPacket()
    {
        var packet = Packet.Create((short)EProtocol.SC_SND_ROOM_INFO);
        packet.Push(_roomList.Count);
        for (int i = 0; i < _roomList.Count; i++)
        {
            packet.Push(_roomList[i].RoomID);
            packet.Push(_roomList[i].RoomName);
            packet.Push(_roomList[i].TrainingType);
            packet.Push(_roomList[i].Difficulty);
            packet.Push(_roomList[i].State);
        }

        return packet;
    }

    public bool RecordTrainingResult(TrainingResultRecord record)
    {
        return _trainingResults.Add(record);
    }

    public void RegisterDevice(string fixedDeviceId, string deviceName)
    {
        _deviceRegistry.Register(fixedDeviceId, deviceName);
    }

    public bool SetDeviceAlias(
        string fixedDeviceId,
        string alias,
        string deviceName = null)
    {
        return _deviceRegistry.SetAlias(fixedDeviceId, alias, deviceName);
    }

    public RTCManagedUserEntry AddManagedUser(string displayName)
    {
        return _managedUsers.Add(displayName);
    }

    public bool UpdateManagedUser(string userId, string displayName)
    {
        return _managedUsers.UpdateDisplayName(userId, displayName);
    }

    public bool DeleteManagedUser(string userId)
    {
        if (_managedUsers.Get(userId) == null)
            return false;
        if (UserList.Any(user => user.SelectedUserId == userId))
            return false;

        _deviceRegistry.ClearAssignedUser(userId);
        return _managedUsers.Remove(userId);
    }

    public EManagedUserSelectionResult TrySelectManagedUser(
        RTCUserPeer peer,
        string userId,
        out RTCManagedUserEntry selectedUser)
    {
        selectedUser = _managedUsers.Get(userId);
        if (peer == null || selectedUser == null)
            return EManagedUserSelectionResult.InvalidUser;
        if (peer.HasSelectedManagedUser)
        {
            return peer.SelectedUserId == selectedUser.userId
                ? EManagedUserSelectionResult.Success
                : EManagedUserSelectionResult.Locked;
        }
        var selectedUserId = selectedUser.userId;
        if (UserList.Any(user =>
                user != peer &&
                user.SelectedUserId == selectedUserId))
        {
            return EManagedUserSelectionResult.AlreadyActive;
        }

        peer.ApplyManagedUserSelection(selectedUser);
        TryRestoreReconnect(peer);
        UIManager.Instance.GetUI<UI_AdminMain>()?.UpdateUserList();
        return EManagedUserSelectionResult.Success;
    }

    public bool TryAssignPlayerToRoom(
        RTCUserPeer peer,
        TrainingRoom room,
        out string reason)
    {
        if (peer == null || !UserList.Contains(peer))
        {
            reason = "접속 중인 플레이어가 아닙니다.";
            return false;
        }
        if (!peer.HasSelectedManagedUser)
        {
            reason = "Quest에서 사용자를 먼저 선택해야 합니다.";
            return false;
        }
        if (room == null || !_roomList.Contains(room))
        {
            reason = "대상 방이 존재하지 않습니다.";
            return false;
        }
        if (room.State != ETrainingState.Wait)
        {
            reason = "대기 상태인 방에만 배정할 수 있습니다.";
            return false;
        }
        if (peer.Room == room)
        {
            reason = $"{peer.UserName}님은 이미 {room.RoomName}에 있습니다.";
            return true;
        }
        if (peer.Room != null)
        {
            if (peer.Room.State != ETrainingState.Wait)
            {
                reason = "훈련 중인 플레이어는 이동할 수 없습니다.";
                return false;
            }
            peer.Room.RemoveUser(peer);
        }
        if (!room.AddUser(peer))
        {
            reason = "방 배정에 실패했습니다.";
            return false;
        }

        peer.SendRoomAssignment(room);
        reason = $"{peer.UserName}님을 {room.RoomName}에 배정했습니다.";
        Debug.Log(
            $"[RTC-ROOM-ASSIGN] user={peer.SelectedUserId} " +
            $"device={peer.FixedDeviceId} room={room.RoomID}");
        return true;
    }

    public bool TryMovePlayerToLobby(
        RTCUserPeer peer,
        out string reason)
    {
        if (peer == null || !UserList.Contains(peer))
        {
            reason = "접속 중인 플레이어가 아닙니다.";
            return false;
        }
        if (peer.Room == null)
        {
            reason = $"{peer.UserName}님은 이미 대기실에 있습니다.";
            return true;
        }
        if (peer.Room.State != ETrainingState.Wait)
        {
            reason = "훈련 중인 플레이어는 대기실로 이동할 수 없습니다.";
            return false;
        }

        peer.Room.RemoveUser(peer);
        peer.SendLobbyAssignment();
        reason = $"{peer.UserName}님을 대기실로 이동했습니다.";
        Debug.Log(
            $"[RTC-ROOM-ASSIGN] lobby user={peer.SelectedUserId} " +
            $"device={peer.FixedDeviceId}");
        return true;
    }

    public bool AssignDeviceUser(string fixedDeviceId, string userId)
    {
        if (!string.IsNullOrWhiteSpace(userId) &&
            _managedUsers.Get(userId) == null)
        {
            return false;
        }

        return _deviceRegistry.AssignUser(fixedDeviceId, userId);
    }

    public bool DeleteDisconnectedDevice(string fixedDeviceId)
    {
        return _deviceRegistry.RemoveDisconnected(fixedDeviceId);
    }

    public TrainingResultExportInfo ExportTrainingResults()
    {
        var export = _trainingResults.Export();
        LastResultExport = export;
        Debug.Log(
            $"[RTC-RESULTS] Exported count={export.RecordCount} " +
            $"csv={export.CsvPath} json={export.JsonPath}");
        return export;
    }

    public bool ClearTrainingResults()
    {
        var cleared = _trainingResults.ClearAll();
        if (cleared)
            LastResultExport = null;
        return cleared;
    }

    private void OnTrainingResultsChanged()
    {
        UIManager.Instance.GetUI<UI_AdminMain>()?.UpdateTrainingResultInfo();
    }

    private void OnDeviceRegistryChanged()
    {
        foreach (var user in UserList)
        {
            user.UI?.UpdateInfo();
        }
        UIManager.Instance.GetUI<UI_AdminMain>()?.RefreshDeviceStatus();
    }

    private void OnManagedUsersChanged()
    {
        foreach (var user in UserList)
        {
            user.UI?.RefreshManagedUserChoices();
            user.UI?.UpdateInfo();
            if (!user.HasSelectedManagedUser)
                user.SendManagedUserList();
        }

        UIManager.Instance.GetUI<UI_AdminMain>()?.RefreshManagedUserList();
    }
}

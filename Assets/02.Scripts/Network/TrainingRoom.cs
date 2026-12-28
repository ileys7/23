using RemoteLectureSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrainingRoom
{
    private static int _curRoomID;

    private int _roomID;
    private string _roomName;
    private ETrainingType _trainingType;
    private EDifficulty _difficulty;
    private ETrainingState _state;

    private List<RTCUserPeer> _userList = new List<RTCUserPeer>();

    public int RoomID => _roomID;
    public string RoomName => _roomName;
    public ETrainingType TrainingType => _trainingType;
    public EDifficulty Difficulty => _difficulty;
    public ETrainingState State => _state;
    public int UserNum => _userList.Count;
    public List<RTCUserPeer> UserList => _userList;
    public int ReadyUserNum => _userList.Count(user => user.IsReadyForTraining);
    public bool CanStartTraining =>
        _state == ETrainingState.Wait &&
        _userList.Count > 0 &&
        ReadyUserNum == _userList.Count;
    public string LastStartBlockReason { get; private set; } = string.Empty;

    public event System.Action onRoomInfoChanged;

    public TrainingRoom(string roomName, ETrainingType trainingType, EDifficulty difficulty)
    {
        _roomName = roomName;
        _trainingType = trainingType;
        _difficulty = difficulty;

        _roomID = _curRoomID;
        _curRoomID++;
    }

    public bool AddUser(RTCUserPeer user)
    {
        if (_state != ETrainingState.Wait ||
            user == null ||
            !user.HasSelectedManagedUser ||
            _userList.Contains(user) ||
            (user.Room != null && user.Room != this))
            return false;

        user.Room = this;
        _userList.Add(user);
        user.CheckEnableVideoStream();

        UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();
        onRoomInfoChanged?.Invoke();

        return true;
    }

    public void RemoveUser(RTCUserPeer user)
    {
        user.Room = null;
       _userList.Remove(user);
        user.CheckEnableVideoStream();

        UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();
        onRoomInfoChanged?.Invoke();
    }

    public bool RestoreUser(RTCUserPeer user)
    {
        if (user == null ||
            (_state != ETrainingState.Progress &&
             _state != ETrainingState.Paused))
        {
            return false;
        }
        if (_userList.Contains(user))
            return true;

        user.Room = this;
        _userList.Add(user);
        user.CheckEnableVideoStream();
        UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();
        onRoomInfoChanged?.Invoke();
        return true;
    }

    public void SendReconnectRecovery(
        RTCUserPeer user,
        RTCReconnectState state)
    {
        if (user == null || state == null || state.room != this)
            return;

        var packet = Packet.Create(
            (short)EProtocol.SC_SND_TRAINING_RECOVERY);
        packet.Push(_trainingType);
        packet.Push(_difficulty);
        packet.Push(_state);
        packet.Push(state.elapsedSeconds);
        packet.Push(state.score);
        packet.Push(state.currentTrainingCount);
        packet.Push(state.totalTrainingCount);
        packet.Push(state.sessionId ?? string.Empty);
        user.Send(packet);
    }

    public void Release()
    {
        Packet packet = Packet.Create((short)EProtocol.SC_SND_ROOM_REMOVED);
        SendAll(packet);

        foreach (var user in _userList)
        {
            user.Room = null;
            user.ClearTrainingData();
        }
        _userList.Clear();
    }

    public bool StartTraining()
    {
        if (_state != ETrainingState.Wait)
        {
            LastStartBlockReason = "방이 대기 상태가 아닙니다.";
            return false;
        }
        if (_userList.Count == 0)
        {
            LastStartBlockReason = "참가자가 없습니다.";
            return false;
        }

        var notReady = _userList
            .Where(user => !user.IsReadyForTraining)
            .Select(user =>
                $"{user.DeviceAlias}: {user.TrainingReadinessText}")
            .ToArray();
        if (notReady.Length > 0)
        {
            LastStartBlockReason =
                $"준비되지 않은 참가자 {notReady.Length}명 - " +
                string.Join(", ", notReady);
            Debug.LogWarning($"[RTC-READINESS] START BLOCKED {LastStartBlockReason}");
            onRoomInfoChanged?.Invoke();
            return false;
        }

        LastStartBlockReason = string.Empty;
        _state = ETrainingState.Progress;
        var sessionId = $"{_roomID}-{Guid.NewGuid():N}";
        var startedAtUtc = DateTime.UtcNow;

        foreach (var user in _userList)
        {
            user.ClearTrainingData();
            user.BeginTrainingSession(sessionId, startedAtUtc);
            var packet = Packet.Create((short)EProtocol.SC_REQ_TRAINING_START);
            packet.Push(_trainingType);
            packet.Push(_difficulty);
            user.Send(packet);
        }

        NotifyRoomInfoChanged();
        return true;
    }

    public void PauseTraining()
    {
        if (_state != ETrainingState.Progress)
            return;

        _state = ETrainingState.Paused;
        SendTrainingControl(EProtocol.SC_REQ_TRAINING_PAUSE);
        NotifyRoomInfoChanged();
    }

    public void ResumeTraining()
    {
        if (_state != ETrainingState.Paused)
            return;

        _state = ETrainingState.Progress;
        SendTrainingControl(EProtocol.SC_REQ_TRAINING_RESUME);
        NotifyRoomInfoChanged();
    }

    public void EndTraining()
    {
        if (_state != ETrainingState.Progress &&
            _state != ETrainingState.Paused)
        {
            return;
        }

        _state = ETrainingState.Complete;
        foreach (var user in _userList)
        {
            user.RequestTrainingEnd(ETrainingEndReason.Administrator);
        }
        SendTrainingControl(EProtocol.SC_REQ_TRAINING_END);
        RTCServer.Instance.StartCoroutine(FinalizeTrainingEnd());
        NotifyRoomInfoChanged();
    }

    private IEnumerator FinalizeTrainingEnd()
    {
        var deadline = Time.realtimeSinceStartup + 3f;
        while (_userList.Any(user => !user.HasTrainingResult) &&
               Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        foreach (var user in _userList)
        {
            if (!user.HasTrainingResult)
            {
                user.RecordTrainingResult(ETrainingEndReason.Administrator);
            }
            user.Room = null;
            user.CheckEnableVideoStream();
        }
        _userList.Clear();

        _state = ETrainingState.Wait;
        UIManager.Instance.GetUI<UI_AdminMain>().UpdateUserList();
        NotifyRoomInfoChanged();
    }

    private void SendTrainingControl(EProtocol protocol)
    {
        foreach (var user in _userList)
        {
            user.Send(Packet.Create((short)protocol));
        }
    }

    private void NotifyRoomInfoChanged()
    {
        onRoomInfoChanged?.Invoke();
        RTCServer.Instance.SendRoomInfo();
    }

    public void SendAll(Packet packet)
    {
        foreach (var user in _userList)
        {
            user.Send(packet);
        }
    }
}

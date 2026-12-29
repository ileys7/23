using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class UI_AdminMain : UIScreenBase
{
    private const string ClearResultsButtonText = "결과 전체 초기화";
    private const string ConfirmClearResultsButtonText =
        "다시 눌러 전체 삭제";
    private const float ClearResultsConfirmationSeconds = 5f;
    private const int AssignmentHistoryLimit = 30;

    private sealed class AssignmentHistoryEntry
    {
        public RTCUserPeer player;
        public TrainingRoom fromRoom;
        public TrainingRoom toRoom;
        public string playerName;
        public string occurredAt;
        public bool undone;
    }

    #region Editor
    public VisualTreeAsset widgetRoomItem;
    public VisualTreeAsset widgetUserItem;
    #endregion

    private Label _label_ip;
    private Button _button_create;
    private Button _button_export_results;
    private Button _button_show_result_history;
    private Button _button_manage_users;
    private Button _button_show_device_status;
    private Label _label_device_status_summary;
    private Label _label_result_count;
    private Label _label_connected_user_count;
    private Label _label_active_room_count;
    private ScrollView _room_list;

    private Button _button_lobby;
    private Label _label_lobby_user_num;

    private Widget_RoomInfo _roomInfo;
    private ScrollView _user_list;
    private Label _label_current_players;
    private VisualElement _selected_room_empty;
    private VisualElement _selected_room_section;
    private ScrollView _selected_room_player_list;
    private VisualElement _participantsOverlay;
    private VisualElement _participantsGridHost;
    private VisualElement _participantFocusView;
    private VisualElement _participantListParent;
    private int _participantListIndex;
    private Label _participantsTitle;
    private Label _participantsHint;
    private Label _participantsEmpty;
    private Label _participantVideoWaiting;
    private Image _participantFocusImage;
    private Button _participantsBack;
    private bool _participantsExpanded;
    private bool _participantFocusVisible;
    private TrainingRoom _participantsRoom;
    private RTCUserPeer _focusedParticipant;
    private Texture _focusedParticipantTexture;
    private Label _label_assignment_status;
    private Button _button_undo_assignment;
    private Button _button_show_assignment_history;
    private VisualElement _assignment_history_panel;
    private Button _button_close_assignment_history;
    private ScrollView _assignment_history_list;
    private readonly List<AssignmentHistoryEntry> _assignmentHistory =
        new List<AssignmentHistoryEntry>();
    private readonly List<Widget_RoomItem> _roomItems =
        new List<Widget_RoomItem>();
    private Widget_RoomItem _highlightedDropRoom;
    private RTCUserPeer _draggedPlayer;
    private VisualElement _dragCard;
    private Vector2 _dragOffset;

    private VisualElement _result_history_panel;
    private Button _button_close_result_history;
    private TextField _field_result_date;
    private TextField _field_result_user;
    private DropdownField _dropdown_result_training;
    private Button _button_reset_result_filters;
    private Label _label_filtered_result_count;
    private ScrollView _result_history_list;
    private Label _label_result_detail;
    private Button _button_export_selected_result;
    private Button _button_export_filtered_results;
    private Button _button_clear_results;
    private readonly List<TrainingResultRecord> _filteredResults =
        new List<TrainingResultRecord>();
    private TrainingResultRecord _selectedResult;
    private bool _resultHistoryVisible;
    private bool _clearResultsConfirmationArmed;
    private float _clearResultsConfirmationExpiresAt;

    private VisualElement _managed_user_panel;
    private Button _button_close_managed_users;
    private TextField _field_new_managed_user;
    private Button _button_add_managed_user;
    private Label _label_managed_user_count;
    private ScrollView _managed_user_list;
    private bool _managedUserPanelVisible;

    private VisualElement _device_status_panel;
    private VisualElement _device_alert_card;
    private Button _button_close_device_status;
    private Label _label_device_status_detail_summary;
    private ScrollView _device_status_list;
    private bool _deviceStatusPanelVisible;
    private VisualElement _device_detail_empty;
    private VisualElement _device_detail_section;
    private Label _label_device_detail_name;
    private Label _label_device_detail_health;
    private Label _label_device_detail_identity;
    private Label _label_device_detail_user;
    private Label _label_device_detail_timestamps;
    private string _selectedDeviceId;
    private bool _preferAlertDevice;
    private float _nextDeviceStatusRefreshAt;
    private readonly Dictionary<ERTCDeviceConnectionHealth, int>
        _deviceHealthCounts =
            new Dictionary<ERTCDeviceConnectionHealth, int>();

    public int HistoryFilteredCount => _filteredResults.Count;
    public TrainingResultRecord SelectedHistoryResult => _selectedResult;
    public bool IsResultHistoryVisible => _resultHistoryVisible;
    public bool IsResultClearConfirmationArmed =>
        _clearResultsConfirmationArmed;
    public bool IsManagedUserPanelVisible => _managedUserPanelVisible;
    public bool IsDeviceStatusPanelVisible => _deviceStatusPanelVisible;
    public bool IsParticipantsExpanded => _participantsExpanded;
    public bool IsParticipantFocused => _participantFocusVisible;
    public RTCUserPeer FocusedParticipant => _focusedParticipant;
    public int GetDeviceHealthCount(ERTCDeviceConnectionHealth health) =>
        _deviceHealthCounts.TryGetValue(health, out var count) ? count : 0;

    protected override void OnInitElements()
    {
        _label_ip = Root.Q<Label>("label_ip");
        _button_create = Root.Q<Button>("button_create");
        _button_export_results = Root.Q<Button>("button_export_results");
        _button_show_result_history = Root.Q<Button>("button_show_result_history");
        _button_manage_users = Root.Q<Button>("button_manage_users");
        _button_show_device_status =
            Root.Q<Button>("button_show_device_status");
        _label_device_status_summary =
            Root.Q<Label>("label_device_status_summary");
        _label_result_count = Root.Q<Label>("label_result_count");
        _label_connected_user_count =
            Root.Q<Label>("label_connected_user_count");
        _label_active_room_count =
            Root.Q<Label>("label_active_room_count");
        _room_list = Root.Q<ScrollView>("room_list");
        _button_lobby = Root.Q<Button>("button_lobby");
        _label_lobby_user_num = Root.Q<Label>("label_lobby_user_num");
        _user_list = Root.Q<ScrollView>("user_list");
        _label_current_players =
            Root.Q<Label>("label_current_players");
        _selected_room_empty = Root.Q("selected_room_empty");
        _selected_room_section = Root.Q("selected_room_section");
        _selected_room_player_list =
            Root.Q<ScrollView>("selected_room_player_list");
        _participantListParent = _selected_room_player_list.parent;
        _participantListIndex = _participantListParent.IndexOf(_selected_room_player_list);
        _selected_room_player_list.mode = ScrollViewMode.Vertical;
        _selected_room_player_list.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
        _participantsOverlay = Root.Q("participants_overlay");
        _participantsGridHost = Root.Q("participants_grid_host");
        _participantFocusView = Root.Q("participant_focus_view");
        _participantsTitle = Root.Q<Label>("label_participants_title");
        _participantsHint = Root.Q<Label>("label_participants_hint");
        _participantsEmpty = Root.Q<Label>("label_participants_empty");
        _participantVideoWaiting = Root.Q<Label>("label_participant_video_waiting");
        _participantFocusImage = Root.Q<Image>("participant_focus_image");
        _participantFocusImage.scaleMode = ScaleMode.ScaleToFit;
        _participantsBack = Root.Q<Button>("button_participants_back");
        Root.Q<Button>("button_expand_participants").clicked += () => SetParticipantsExpanded(true);
        Root.Q<Button>("button_collapse_participants").clicked += () => SetParticipantsExpanded(false);
        _participantsBack.clicked += ReturnToParticipantList;
        _participantsOverlay.RegisterCallback<KeyDownEvent>(OnParticipantsKeyDown, TrickleDown.TrickleDown);
        _label_assignment_status =
            Root.Q<Label>("label_assignment_status");
        _button_undo_assignment =
            Root.Q<Button>("button_undo_assignment");
        _button_show_assignment_history =
            Root.Q<Button>("button_show_assignment_history");
        _assignment_history_panel = Root.Q("assignment_history_panel");
        _button_close_assignment_history =
            Root.Q<Button>("button_close_assignment_history");
        _assignment_history_list =
            Root.Q<ScrollView>("assignment_history_list");
        _result_history_panel = Root.Q("result_history_panel");
        _button_close_result_history =
            Root.Q<Button>("button_close_result_history");
        _field_result_date = Root.Q<TextField>("field_result_date");
        _field_result_user = Root.Q<TextField>("field_result_user");
        _dropdown_result_training =
            Root.Q<DropdownField>("dropdown_result_training");
        _button_reset_result_filters =
            Root.Q<Button>("button_reset_result_filters");
        _label_filtered_result_count =
            Root.Q<Label>("label_filtered_result_count");
        _result_history_list = Root.Q<ScrollView>("result_history_list");
        _label_result_detail = Root.Q<Label>("label_result_detail");
        _button_export_selected_result =
            Root.Q<Button>("button_export_selected_result");
        _button_export_filtered_results =
            Root.Q<Button>("button_export_filtered_results");
        _button_clear_results = Root.Q<Button>("button_clear_results");
        _managed_user_panel = Root.Q("managed_user_panel");
        _button_close_managed_users =
            Root.Q<Button>("button_close_managed_users");
        _field_new_managed_user =
            Root.Q<TextField>("field_new_managed_user");
        _button_add_managed_user =
            Root.Q<Button>("button_add_managed_user");
        _label_managed_user_count =
            Root.Q<Label>("label_managed_user_count");
        _managed_user_list = Root.Q<ScrollView>("managed_user_list");
        _device_status_panel = Root.Q("device_status_panel");
        _device_alert_card = Root.Q("device_alert_card");
        _button_close_device_status =
            Root.Q<Button>("button_close_device_status");
        _label_device_status_detail_summary =
            Root.Q<Label>("label_device_status_detail_summary");
        _device_status_list = Root.Q<ScrollView>("device_status_list");
        _device_detail_empty = Root.Q("device_detail_empty");
        _device_detail_section = Root.Q("device_detail_section");
        _label_device_detail_name =
            Root.Q<Label>("label_device_detail_name");
        _label_device_detail_health =
            Root.Q<Label>("label_device_detail_health");
        _label_device_detail_identity =
            Root.Q<Label>("label_device_detail_identity");
        _label_device_detail_user =
            Root.Q<Label>("label_device_detail_user");
        _label_device_detail_timestamps =
            Root.Q<Label>("label_device_detail_timestamps");

        _button_create.clicked += () =>
        {
            UIManager.Instance.GetUI<UI_RoomCreate>().ShowScreen();
        };

        _button_lobby.clicked += () =>
        {
            RTCServer.Instance.SelectRoom(null);
        };

        _button_export_results.clicked += () =>
        {
            ExportTrainingResults();
        };

        _button_show_result_history.clicked += ShowTrainingResultHistory;
        _button_manage_users.clicked += ShowManagedUserManagement;
        _button_show_device_status.clicked += () => ShowDeviceStatus(false);
        _device_alert_card.AddManipulator(
            new Clickable(() => ShowDeviceStatus(true)));
        _button_close_result_history.clicked += HideTrainingResultHistory;
        _field_result_date.RegisterValueChangedCallback(
            _ => RefreshTrainingResultHistory());
        _field_result_user.RegisterValueChangedCallback(
            _ => RefreshTrainingResultHistory());
        _dropdown_result_training.choices = new List<string> { "전체" };
        _dropdown_result_training.choices.AddRange(TrainingSetting.Data.TrainingDataList
            .Select(data => data.TrainingType.ToString()));
        _dropdown_result_training.value = "전체";
        _dropdown_result_training.RegisterValueChangedCallback(
            _ => RefreshTrainingResultHistory());
        _button_reset_result_filters.clicked += ResetTrainingResultFilters;
        _button_export_selected_result.clicked += () =>
            ExportSelectedTrainingResultCsv();
        _button_export_filtered_results.clicked += () =>
            ExportFilteredTrainingResultsCsv();
        _button_clear_results.clicked += () => RequestTrainingResultsClear();
        DisplayVisualElement(_result_history_panel, false);
        _button_close_managed_users.clicked += HideManagedUserManagement;
        _button_add_managed_user.clicked += () => AddManagedUserFromField();
        DisplayVisualElement(_managed_user_panel, false);
        _button_close_device_status.clicked += HideDeviceStatus;
        DisplayVisualElement(_device_status_panel, false);
        _button_undo_assignment.clicked += UndoLastAssignment;
        _button_show_assignment_history.clicked += ShowAssignmentHistory;
        _button_close_assignment_history.clicked += HideAssignmentHistory;
        DisplayVisualElement(_assignment_history_panel, false);
        RefreshAssignmentHistory();

        _roomInfo = new Widget_RoomInfo();
        _roomInfo.Init(Root.Q("room_info"));
        DisplayVisualElement(_roomInfo.Root, false);
        DisplayVisualElement(_selected_room_section, false);
        DisplayVisualElement(_selected_room_empty, true);
    }

    protected override void OnInit()
    {
        //RTCServer.Instance.onClientConnected += OnClientConnected;

        _label_ip.text = RTCServer.Instance.GetLocalIP();
        UpdateTrainingResultInfo();
        RefreshManagedUserList();
        RefreshDeviceStatus();
        UpdateDashboardSummary();
    }

    private void Update()
    {
        if (_clearResultsConfirmationArmed &&
            UnityEngine.Time.unscaledTime >=
            _clearResultsConfirmationExpiresAt)
        {
            ResetTrainingResultsClearConfirmation();
        }

        _roomInfo.UpdateRoomInfo();
        RefreshParticipantPresentation();

        var users = RTCServer.Instance.UserList;
        for (var index = 0; index < users.Count; index++)
        {
            users[index].UI?.UpdateInfo();
        }

        if (!_deviceStatusPanelVisible &&
            UnityEngine.Time.unscaledTime >= _nextDeviceStatusRefreshAt)
        {
            _nextDeviceStatusRefreshAt = UnityEngine.Time.unscaledTime + 1f;
            RefreshDeviceStatus();
        }
    }

    public void UpdateRoomList()
    {
        CancelPlayerDrag(_draggedPlayer);
        foreach (var roomItem in _roomItems)
            roomItem.Dispose();
        _roomItems.Clear();
        _room_list.Clear();

        foreach (var room in RTCServer.Instance.RoomList)
        {
            Widget_RoomItem roomItem = new Widget_RoomItem();
            roomItem.Init(widgetRoomItem.Instantiate());
            roomItem.SetRoom(room);
            roomItem.SetSelect(room == RTCServer.Instance.SelectedRoom);
            _roomItems.Add(roomItem);
            _room_list.Add(roomItem.Root);
        }

        DisplayVisualElement(_roomInfo.Root, RTCServer.Instance.SelectedRoom != null);
        UpdateLobbyUser();
        UpdateDashboardSummary();
    }

    public void UpdateUserList()
    {
        CancelPlayerDrag(_draggedPlayer);
        RefreshParticipantPresentation();
        _user_list.Clear();
        _selected_room_player_list.Clear();
        AddPlayerCards(
            _user_list,
            RTCServer.Instance.GetLobbyUsers(),
            true);
        var selectedRoom = RTCServer.Instance.SelectedRoom;
        if (selectedRoom == null)
        {
            _label_current_players.text = "선택한 방";
            DisplayVisualElement(_selected_room_section, false);
            DisplayVisualElement(_selected_room_empty, true);
        }
        else
        {
            _label_current_players.text =
                $"{selectedRoom.RoomName} 참가자";
            AddPlayerCards(
                _selected_room_player_list,
                selectedRoom.UserList,
                false);
            DisplayVisualElement(_selected_room_empty, false);
            DisplayVisualElement(_selected_room_section, true);
        }
        UpdateLobbyUser();
        UpdateDashboardSummary();
    }

    private static void AddPlayerCards(
        ScrollView target,
        IReadOnlyList<RTCUserPeer> users,
        bool lobbyCompact)
    {
        if (users.Count == 0)
            return;

        var group = new VisualElement();
        group.AddToClassList(lobbyCompact ? "lobby-player-list" : "participant-grid-row");
        target.Add(group);
        foreach (var user in users)
        {
            if (user.UI?.Root == null)
                continue;

            user.UI.SetLobbyCompact(lobbyCompact);
            user.UI.Root.EnableInClassList("lobby-player-card", lobbyCompact);
            user.UI.Root.EnableInClassList("participant-tile", !lobbyCompact);
            group.Add(user.UI.Root);
        }
    }

    public void SetParticipantsExpanded(bool expanded)
    {
        var selectedRoom = RTCServer.Instance?.SelectedRoom;
        if (expanded && selectedRoom == null)
            return;
        if (_participantsExpanded == expanded)
            return;

        CancelPlayerDrag(_draggedPlayer);
        ReturnToParticipantList();
        _participantsExpanded = expanded;
        _participantsRoom = expanded ? selectedRoom : null;
        if (expanded)
        {
            _participantsGridHost.Add(_selected_room_player_list);
            _selected_room_player_list.AddToClassList("participants-expanded-list");
            DisplayVisualElement(_participantsOverlay, true);
            _participantsOverlay.BringToFront();
            _participantsOverlay.Focus();
            RefreshParticipantPresentation();
        }
        else
        {
            _selected_room_player_list.RemoveFromClassList("participants-expanded-list");
            _participantListParent.Insert(
                Math.Min(_participantListIndex, _participantListParent.childCount),
                _selected_room_player_list);
            DisplayVisualElement(_participantsOverlay, false);
        }
    }

    public bool FocusParticipant(RTCUserPeer participant)
    {
        var room = RTCServer.Instance?.SelectedRoom;
        if (!_participantsExpanded || participant == null ||
            room == null || !room.UserList.Contains(participant))
            return false;

        _focusedParticipant = participant;
        _participantFocusVisible = true;
        DisplayVisualElement(_participantsGridHost, false);
        DisplayVisualElement(_participantFocusView, true);
        DisplayVisualElement(_participantsBack, true);
        _participantsOverlay.Focus();
        RefreshParticipantPresentation();
        return true;
    }

    public void ReturnToParticipantList()
    {
        _focusedParticipant = null;
        _focusedParticipantTexture = null;
        _participantFocusVisible = false;
        if (_participantFocusImage != null)
            _participantFocusImage.image = null;
        DisplayVisualElement(_participantFocusView, false);
        DisplayVisualElement(_participantsBack, false);
        DisplayVisualElement(_participantsGridHost, true);
        if (_participantsExpanded)
            _participantsOverlay.Focus();
    }

    private void RefreshParticipantPresentation()
    {
        if (!_participantsExpanded)
            return;
        var room = RTCServer.Instance?.SelectedRoom;
        if (room == null || room != _participantsRoom)
        {
            SetParticipantsExpanded(false);
            return;
        }
        if (_participantFocusVisible &&
            (_focusedParticipant == null || !room.UserList.Contains(_focusedParticipant)))
            ReturnToParticipantList();

        DisplayVisualElement(_participantsEmpty, room.UserList.Count == 0);
        if (!_participantFocusVisible)
        {
            _participantsTitle.text = $"{room.RoomName} 참가자 ({room.UserList.Count}명)";
            _participantsHint.text = "화면이나 이름을 누르면 확대됩니다.    Esc: 축소";
            return;
        }

        _participantsTitle.text = $"{_focusedParticipant.UserName} 화면";
        _participantsHint.text =
            $"{room.RoomName}    {Define.GetTrainingStateText(_focusedParticipant.TrainingState)}    " +
            $"점수 {_focusedParticipant.Score}    Esc: 목록으로";
        var texture = _focusedParticipant.VideoTexture;
        if (_focusedParticipantTexture != texture)
        {
            _focusedParticipantTexture = texture;
            _participantFocusImage.image = texture;
        }
        DisplayVisualElement(_participantVideoWaiting, texture == null);
    }

    private void OnParticipantsKeyDown(KeyDownEvent evt)
    {
        if (evt.keyCode != KeyCode.Escape || !_participantsExpanded)
            return;
        if (_participantFocusVisible)
            ReturnToParticipantList();
        else
            SetParticipantsExpanded(false);
        evt.StopPropagation();
    }

    public override void HideScreen()
    {
        CancelPlayerDrag(_draggedPlayer);
        if (_participantsExpanded)
            SetParticipantsExpanded(false);
        base.HideScreen();
    }

    public void BeginPlayerDrag(RTCUserPeer player, Vector2? pressPosition = null)
    {
        CancelPlayerDrag(_draggedPlayer);
        if (_participantsExpanded)
            return;

        _draggedPlayer = player;
        if (player.UI.IsLobbyCompact)
        {
            var bounds = player.UI.Root.Q("screen").worldBound;
            _dragOffset = (pressPosition ?? bounds.center) - bounds.position;
            _dragCard = widgetUserItem.Instantiate();
            _dragCard.name = "drag_card";
            _dragCard.AddToClassList("lobby-player-card");
            _dragCard.AddToClassList("is-dragging");
            _dragCard.style.position = Position.Absolute;
            _dragCard.style.width = bounds.width;
            _dragCard.style.opacity = 0.72f;
            _dragCard.pickingMode = PickingMode.Ignore;
            _dragCard.Q("card").pickingMode = PickingMode.Ignore;
            _dragCard.Q("screen").pickingMode = PickingMode.Ignore;
            DisplayVisualElement(_dragCard.Q("details"), false);
            DisplayVisualElement(_dragCard.Q("preview"), false);
            DisplayVisualElement(_dragCard.Q("preview_status"), false);
            var name = _dragCard.Q<Label>("label_compact_name");
            name.text = player.UserName;
            DisplayVisualElement(name, true);
            Root.Add(_dragCard);
        }
        SetAssignmentStatus(
            $"{player.UserName}님을 배정할 방으로 드래그하세요.",
            true);
    }

    public void UpdatePlayerDrag(
        RTCUserPeer player,
        Vector2 panelPosition)
    {
        if (_draggedPlayer != player)
            return;

        if (_dragCard != null)
        {
            var position = Root.WorldToLocal(panelPosition - _dragOffset);
            _dragCard.style.left = position.x;
            _dragCard.style.top = position.y;
        }

        var roomItem = _roomItems.FirstOrDefault(item =>
            item.Room != null &&
            item.Room.State == ETrainingState.Wait &&
            item.Root.worldBound.Contains(panelPosition));
        if (_highlightedDropRoom == roomItem)
            return;

        _highlightedDropRoom?.SetDropHighlight(false);
        _highlightedDropRoom = roomItem;
        _highlightedDropRoom?.SetDropHighlight(true);
    }

    public void EndPlayerDrag(
        RTCUserPeer player,
        Vector2 panelPosition)
    {
        if (_participantsExpanded)
        {
            CancelPlayerDrag(_draggedPlayer);
            return;
        }
        if (_draggedPlayer != player)
            return;

        CancelPlayerDrag(player);
        var roomItem = _roomItems.FirstOrDefault(item =>
            item.Room != null &&
            item.Root.worldBound.Contains(panelPosition));
        if (roomItem != null)
        {
            MovePlayer(player, roomItem.Room);
        }
        else if (_button_lobby.worldBound.Contains(panelPosition))
        {
            MovePlayer(player, null);
        }
        else
        {
            SetAssignmentStatus("방 또는 대기실 위에 놓아야 합니다.", false);
        }
    }

    public void MovePlayerToLobby(RTCUserPeer player)
    {
        if (player?.Room == null || player.Room != RTCServer.Instance.SelectedRoom)
            return;

        MovePlayer(player, null);
    }

    private void MovePlayer(RTCUserPeer player, TrainingRoom destinationRoom)
    {
        var previousRoom = player.Room;
        string reason;
        bool success = destinationRoom == null
            ? RTCServer.Instance.TryMovePlayerToLobby(player, out reason)
            : RTCServer.Instance.TryAssignPlayerToRoom(player, destinationRoom, out reason);
        if (success && previousRoom != destinationRoom)
            RecordAssignment(player, previousRoom, destinationRoom);
        SetAssignmentStatus(reason, success);
        UpdateRoomList();
        UpdateUserList();
    }

    public void CancelPlayerDrag(RTCUserPeer player)
    {
        if (_draggedPlayer != null && player != null &&
            _draggedPlayer != player)
        {
            return;
        }

        _dragCard?.RemoveFromHierarchy();
        _dragCard = null;
        ClearDropHighlight();
        _draggedPlayer = null;
    }

    private void ClearDropHighlight()
    {
        _highlightedDropRoom?.SetDropHighlight(false);
        _highlightedDropRoom = null;
    }

    private void SetAssignmentStatus(string message, bool success)
    {
        if (_label_assignment_status == null)
            return;
        _label_assignment_status.text = message;
        _label_assignment_status.EnableInClassList(
            "activity-bar-failure",
            !success);
    }

    private void RecordAssignment(
        RTCUserPeer player,
        TrainingRoom fromRoom,
        TrainingRoom toRoom)
    {
        _assignmentHistory.Add(new AssignmentHistoryEntry
        {
            player = player,
            fromRoom = fromRoom,
            toRoom = toRoom,
            playerName = player.UserName,
            occurredAt = DateTime.Now.ToString("HH:mm:ss"),
            undone = false
        });
        if (_assignmentHistory.Count > AssignmentHistoryLimit)
            _assignmentHistory.RemoveAt(0);
        RefreshAssignmentHistory();
    }

    private void UndoLastAssignment()
    {
        var entry = _assignmentHistory.LastOrDefault(item => !item.undone);
        if (entry == null)
        {
            SetAssignmentStatus("실행 취소할 배정이 없습니다.", false);
            return;
        }

        if (entry.player == null || entry.player.Room != entry.toRoom)
        {
            SetAssignmentStatus(
                "플레이어 위치가 변경되어 마지막 배정을 취소할 수 없습니다.",
                false);
            return;
        }

        string reason;
        var success = entry.fromRoom == null
            ? RTCServer.Instance.TryMovePlayerToLobby(entry.player, out reason)
            : RTCServer.Instance.TryAssignPlayerToRoom(
                entry.player,
                entry.fromRoom,
                out reason);
        if (success)
        {
            entry.undone = true;
            reason = $"{entry.playerName}님의 배정을 " +
                     $"{GetRoomDisplayName(entry.fromRoom)}(으)로 되돌렸습니다.";
            UpdateRoomList();
            UpdateUserList();
        }

        SetAssignmentStatus(reason, success);
        RefreshAssignmentHistory();
    }

    private void ShowAssignmentHistory()
    {
        RefreshAssignmentHistory();
        DisplayVisualElement(_assignment_history_panel, true);
        _assignment_history_panel.BringToFront();
    }

    private void HideAssignmentHistory()
    {
        DisplayVisualElement(_assignment_history_panel, false);
    }

    private void RefreshAssignmentHistory()
    {
        if (_assignment_history_list == null ||
            _button_undo_assignment == null)
        {
            return;
        }

        _assignment_history_list.Clear();
        foreach (var entry in _assignmentHistory.AsEnumerable().Reverse())
        {
            var row = new VisualElement();
            row.AddToClassList("assignment-row");
            row.EnableInClassList("assignment-row-undone", entry.undone);
            var title = new Label(
                $"{entry.playerName}    " +
                $"{GetRoomDisplayName(entry.fromRoom)} → " +
                GetRoomDisplayName(entry.toRoom));
            title.AddToClassList("device-row-title");
            var meta = new Label(
                entry.undone
                    ? $"{entry.occurredAt}    실행 취소됨"
                    : $"{entry.occurredAt}    실행 취소 가능");
            meta.AddToClassList("assignment-row-meta");
            row.Add(title);
            row.Add(meta);
            _assignment_history_list.Add(row);
        }

        _button_undo_assignment.SetEnabled(
            _assignmentHistory.Any(item => !item.undone));
        _button_show_assignment_history.text =
            $"배정 이력 {_assignmentHistory.Count}";
    }

    private static string GetRoomDisplayName(TrainingRoom room)
    {
        return room == null ? "대기실" : room.RoomName;
    }

    private void UpdateLobbyUser()
    {
        _label_lobby_user_num.text = RTCServer.Instance.GetLobbyUsers().Count.ToString();
    }

    private void UpdateDashboardSummary()
    {
        if (RTCServer.Instance == null)
            return;

        _label_connected_user_count.text =
            RTCServer.Instance.UserList.Count.ToString();
        _label_lobby_user_num.text =
            RTCServer.Instance.GetLobbyUsers().Count.ToString();
        _label_active_room_count.text = RTCServer.Instance.RoomList.Count(
            room => room.State == ETrainingState.Progress ||
                    room.State == ETrainingState.Paused).ToString();
    }

    public void ShowManagedUserManagement()
    {
        _managedUserPanelVisible = true;
        DisplayVisualElement(_managed_user_panel, true);
        _managed_user_panel.BringToFront();
        RefreshManagedUserList();
    }

    public void HideManagedUserManagement()
    {
        _managedUserPanelVisible = false;
        DisplayVisualElement(_managed_user_panel, false);
    }

    public void ShowDeviceStatus(bool preferAlertDevice = false)
    {
        _preferAlertDevice = preferAlertDevice;
        _deviceStatusPanelVisible = true;
        DisplayVisualElement(_device_status_panel, true);
        _device_status_panel.BringToFront();
        RefreshDeviceStatus();
    }

    public void HideDeviceStatus()
    {
        _deviceStatusPanelVisible = false;
        DisplayVisualElement(_device_status_panel, false);
    }

    public void RefreshDeviceStatus()
    {
        if (_device_status_list == null ||
            _label_device_status_summary == null ||
            RTCServer.Instance == null)
        {
            return;
        }

        _deviceHealthCounts.Clear();
        foreach (ERTCDeviceConnectionHealth health in
                 Enum.GetValues(typeof(ERTCDeviceConnectionHealth)))
        {
            _deviceHealthCounts[health] = 0;
        }

        var registry = RTCServer.Instance.DeviceRegistry;
        var devices = registry.Devices
            .OrderBy(item => registry.GetHealth(item))
            .ThenBy(item => string.IsNullOrWhiteSpace(item.alias)
                ? item.deviceName
                : item.alias)
            .ToArray();
        var selectedExists = devices.Any(item =>
            item.fixedDeviceId == _selectedDeviceId);
        if (!selectedExists || _preferAlertDevice)
        {
            var preferred = _preferAlertDevice
                ? devices.FirstOrDefault(item =>
                    IsDeviceAlert(registry.GetHealth(item)))
                : null;
            _selectedDeviceId = (preferred ?? devices.FirstOrDefault())
                ?.fixedDeviceId;
            _preferAlertDevice = false;
        }
        _device_status_list.Clear();
        foreach (var device in devices)
        {
            var health = registry.GetHealth(device);
            _deviceHealthCounts[health]++;
            var age = RTCDeviceRegistry.GetStatusAgeSeconds(device);
            var assignedUser = RTCServer.Instance.ManagedUsers
                .Get(device.assignedUserId)?.displayName ?? "미배정";
            var displayName = string.IsNullOrWhiteSpace(device.alias)
                ? device.deviceName
                : device.alias;
            var lastEvent = health == ERTCDeviceConnectionHealth.Disconnected
                ? $"종료 {FormatLocalTime(device.lastDisconnectedAtUtc)}"
                : double.IsPositiveInfinity(age)
                    ? "상태 수신 대기"
                    : $"마지막 수신 {age:0.0}초 전";
            var capturedDeviceId = device.fixedDeviceId;
            var row = new VisualElement
            {
                name = $"device_status_{device.fixedDeviceId}"
            };
            row.AddToClassList("device-row");
            row.EnableInClassList(
                "device-row-warning",
                health == ERTCDeviceConnectionHealth.Delayed);
            row.EnableInClassList(
                "device-row-danger",
                health == ERTCDeviceConnectionHealth.NoResponse ||
                health == ERTCDeviceConnectionHealth.Disconnected);
            row.EnableInClassList(
                "device-row-selected",
                device.fixedDeviceId == _selectedDeviceId);
            row.AddManipulator(new Clickable(() =>
                SelectDevice(capturedDeviceId)));
            var statusLabel = new Label(
                $"{displayName}    " +
                RTCDeviceRegistry.GetHealthText(health));
            statusLabel.AddToClassList("device-row-title");
            var metaLabel = new Label(
                $"{assignedUser}    {lastEvent}    " +
                ShortId(device.fixedDeviceId));
            metaLabel.AddToClassList("device-row-meta");
            row.Add(statusLabel);
            row.Add(metaLabel);
            if (health == ERTCDeviceConnectionHealth.Disconnected)
                AddOfflineDeviceControls(row, device);
            _device_status_list.Add(row);
        }

        var delayed = GetDeviceHealthCount(
            ERTCDeviceConnectionHealth.Delayed);
        var noResponse = GetDeviceHealthCount(
            ERTCDeviceConnectionHealth.NoResponse);
        var disconnected = GetDeviceHealthCount(
            ERTCDeviceConnectionHealth.Disconnected);
        var alerts = delayed + noResponse + disconnected;
        _label_device_status_summary.text =
            $"장치 {devices.Length} / 경고 {alerts}";
        _label_device_status_summary.EnableInClassList(
            "summary-alert",
            alerts > 0);
        _label_device_status_summary.EnableInClassList(
            "summary-ok",
            alerts == 0);
        _label_device_status_detail_summary.text =
            $"정상 {GetDeviceHealthCount(ERTCDeviceConnectionHealth.Online)} / " +
            $"연결 중 {GetDeviceHealthCount(ERTCDeviceConnectionHealth.Connecting)} / " +
            $"지연 {delayed} / 무응답 {noResponse} / 종료 {disconnected}";
        RefreshSelectedDeviceDetail();
    }

    private static bool IsDeviceAlert(ERTCDeviceConnectionHealth health)
    {
        return health == ERTCDeviceConnectionHealth.Delayed ||
               health == ERTCDeviceConnectionHealth.NoResponse ||
               health == ERTCDeviceConnectionHealth.Disconnected;
    }

    private void SelectDevice(string fixedDeviceId)
    {
        _selectedDeviceId = fixedDeviceId;
        RefreshDeviceStatus();
    }

    private void RefreshSelectedDeviceDetail()
    {
        var registry = RTCServer.Instance.DeviceRegistry;
        var device = registry.Get(_selectedDeviceId);
        var hasSelection = device != null;
        DisplayVisualElement(_device_detail_empty, !hasSelection);
        DisplayVisualElement(_device_detail_section, hasSelection);
        if (!hasSelection)
            return;

        var health = registry.GetHealth(device);
        var displayName = string.IsNullOrWhiteSpace(device.alias)
            ? device.deviceName
            : device.alias;
        var assignedUser = RTCServer.Instance.ManagedUsers
            .Get(device.assignedUserId)?.displayName ?? "미배정";
        _label_device_detail_name.text = displayName;
        _label_device_detail_health.text =
            RTCDeviceRegistry.GetHealthText(health);
        _label_device_detail_health.EnableInClassList(
            "status-online",
            health == ERTCDeviceConnectionHealth.Online);
        _label_device_detail_health.EnableInClassList(
            "status-warning",
            health == ERTCDeviceConnectionHealth.Connecting ||
            health == ERTCDeviceConnectionHealth.Delayed);
        _label_device_detail_health.EnableInClassList(
            "status-danger",
            health == ERTCDeviceConnectionHealth.NoResponse ||
            health == ERTCDeviceConnectionHealth.Disconnected);
        _label_device_detail_identity.text =
            $"장치명  {device.deviceName}\n고정 ID  {device.fixedDeviceId}";
        _label_device_detail_user.text = $"배정 사용자  {assignedUser}";
        _label_device_detail_timestamps.text =
            $"최근 연결  {FormatLocalTime(device.lastConnectedAtUtc)}\n" +
            $"최근 상태  {FormatLocalTime(device.lastStatusAtUtc)}\n" +
            $"연결 종료  {FormatLocalTime(device.lastDisconnectedAtUtc)}";
    }

    private void AddOfflineDeviceControls(
        VisualElement row,
        RTCDeviceRegistryEntry device)
    {
        var controls = new VisualElement();
        controls.AddToClassList("offline-controls");

        var aliasField = new TextField("별칭")
        {
            name = $"offline_device_alias_{device.fixedDeviceId}",
            value = device.alias
        };
        aliasField.AddToClassList("offline-field");
        var users = RTCServer.Instance.ManagedUsers.Users
            .OrderBy(item => item.displayName)
            .ToArray();
        var choices = new List<string> { "미배정" };
        choices.AddRange(users.Select(item =>
            $"{item.displayName} ({ShortId(item.userId)})"));
        var assignedIndex = Array.FindIndex(
            users,
            item => item.userId == device.assignedUserId);
        var userDropdown = new DropdownField(
            "사용자",
            choices,
            assignedIndex < 0 ? 0 : assignedIndex + 1)
        {
            name = $"offline_device_user_{device.fixedDeviceId}"
        };
        userDropdown.AddToClassList("offline-user");
        var saveButton = new Button(() =>
        {
            RTCServer.Instance.SetDeviceAlias(
                device.fixedDeviceId,
                aliasField.value,
                device.deviceName);
            var index = choices.IndexOf(userDropdown.value);
            RTCServer.Instance.AssignDeviceUser(
                device.fixedDeviceId,
                index <= 0 ? string.Empty : users[index - 1].userId);
            RefreshDeviceStatus();
        })
        {
            name = $"offline_device_save_{device.fixedDeviceId}",
            text = "저장"
        };
        saveButton.AddToClassList("row-button");
        var deleteButton = new Button(() =>
        {
            RTCServer.Instance.DeleteDisconnectedDevice(
                device.fixedDeviceId);
            RefreshDeviceStatus();
        })
        {
            name = $"offline_device_delete_{device.fixedDeviceId}",
            text = "장치 삭제"
        };
        deleteButton.AddToClassList("row-button");
        deleteButton.AddToClassList("row-button-danger");
        controls.Add(aliasField);
        controls.Add(userDropdown);
        controls.Add(saveButton);
        controls.Add(deleteButton);
        row.Add(controls);
    }

    private static string ShortId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "-";

        const int visibleLength = 8;
        return value.Length <= visibleLength
            ? value
            : value.Substring(value.Length - visibleLength);
    }

    public RTCManagedUserEntry AddManagedUserFromField()
    {
        var entry = RTCServer.Instance.AddManagedUser(
            _field_new_managed_user.value);
        if (entry == null)
            return null;

        _field_new_managed_user.SetValueWithoutNotify(string.Empty);
        RefreshManagedUserList();
        return entry;
    }

    public void RefreshManagedUserList()
    {
        if (_managed_user_list == null ||
            _label_managed_user_count == null ||
            RTCServer.Instance == null)
        {
            return;
        }

        _managed_user_list.Clear();
        var users = RTCServer.Instance.ManagedUsers.Users
            .OrderBy(item => item.displayName)
            .ToArray();
        foreach (var user in users)
        {
            var row = new VisualElement
            {
                name = $"managed_user_{user.userId}"
            };
            row.AddToClassList("managed-user-row");
            var nameField = new TextField
            {
                name = $"managed_user_name_{user.userId}",
                value = user.displayName
            };
            nameField.AddToClassList("managed-user-name");
            var idLabel = new Label(user.userId);
            idLabel.AddToClassList("managed-user-id");
            var saveButton = new Button(() =>
                UpdateManagedUser(user.userId, nameField.value))
            {
                name = $"managed_user_save_{user.userId}",
                text = "이름 저장"
            };
            saveButton.AddToClassList("row-button");
            var deleteButton = new Button(() =>
                DeleteManagedUser(user.userId))
            {
                name = $"managed_user_delete_{user.userId}",
                text = "삭제"
            };
            deleteButton.AddToClassList("row-button");
            deleteButton.AddToClassList("row-button-danger");
            row.Add(nameField);
            row.Add(idLabel);
            row.Add(saveButton);
            row.Add(deleteButton);
            _managed_user_list.Add(row);
        }

        _label_managed_user_count.text = $"사용자 {users.Length}명";
    }

    public bool UpdateManagedUser(string userId, string displayName)
    {
        var updated = RTCServer.Instance.UpdateManagedUser(
            userId,
            displayName);
        if (updated)
            RefreshManagedUserList();
        return updated;
    }

    public bool DeleteManagedUser(string userId)
    {
        var deleted = RTCServer.Instance.DeleteManagedUser(userId);
        if (deleted)
        {
            RefreshManagedUserList();
            RefreshDeviceStatus();
        }
        return deleted;
    }

    public void UpdateTrainingResultInfo()
    {
        if (_label_result_count == null ||
            _button_export_results == null ||
            _button_clear_results == null)
            return;

        var count = RTCServer.Instance.TrainingResults.Count;
        _label_result_count.text = $"결과 {count}건";
        _button_export_results.SetEnabled(count > 0);
        _button_show_result_history.SetEnabled(count > 0);
        _button_clear_results.SetEnabled(count > 0);
        if (_resultHistoryVisible)
            RefreshTrainingResultHistory();
    }

    public bool RequestTrainingResultsClear()
    {
        if (RTCServer.Instance.TrainingResults.Count == 0)
        {
            ResetTrainingResultsClearConfirmation();
            return false;
        }

        if (!_clearResultsConfirmationArmed ||
            UnityEngine.Time.unscaledTime >=
            _clearResultsConfirmationExpiresAt)
        {
            _clearResultsConfirmationArmed = true;
            _clearResultsConfirmationExpiresAt =
                UnityEngine.Time.unscaledTime +
                ClearResultsConfirmationSeconds;
            _button_clear_results.text = ConfirmClearResultsButtonText;
            return false;
        }

        ResetTrainingResultsClearConfirmation();
        var cleared = RTCServer.Instance.ClearTrainingResults();
        if (!cleared)
            return false;

        _filteredResults.Clear();
        _selectedResult = null;
        RefreshTrainingResultHistory();
        return true;
    }

    private void ResetTrainingResultsClearConfirmation()
    {
        _clearResultsConfirmationArmed = false;
        _clearResultsConfirmationExpiresAt = 0f;
        if (_button_clear_results != null)
            _button_clear_results.text = ClearResultsButtonText;
    }

    public TrainingResultExportInfo ExportTrainingResults()
    {
        var export = RTCServer.Instance.ExportTrainingResults();
        UpdateTrainingResultInfo();
        return export;
    }

    public void ShowTrainingResultHistory()
    {
        _resultHistoryVisible = true;
        DisplayVisualElement(_result_history_panel, true);
        _result_history_panel.BringToFront();
        RefreshTrainingResultHistory();
    }

    public void HideTrainingResultHistory()
    {
        ResetTrainingResultsClearConfirmation();
        _resultHistoryVisible = false;
        DisplayVisualElement(_result_history_panel, false);
    }

    public void RefreshTrainingResultHistory()
    {
        _filteredResults.Clear();
        _result_history_list.Clear();

        var dateFilter = _field_result_date.value?.Trim();
        var userFilter = _field_result_user.value?.Trim();
        var trainingFilter = _dropdown_result_training.value;

        foreach (var record in RTCServer.Instance.TrainingResults.Records)
        {
            if (!MatchesDate(record, dateFilter) ||
                !MatchesUser(record, userFilter) ||
                (trainingFilter != "전체" &&
                 record.trainingType.ToString() != trainingFilter))
            {
                continue;
            }

            _filteredResults.Add(record);
            var row = new Button
            {
                name = $"result_row_{_filteredResults.Count - 1}",
                text = FormatResultRow(record)
            };
            row.AddToClassList("result-row");
            row.clicked += () => SelectTrainingResult(record);
            _result_history_list.Add(row);
        }

        _label_filtered_result_count.text =
            $"표시 {_filteredResults.Count}건 / 전체 " +
            $"{RTCServer.Instance.TrainingResults.Count}건";
        _button_export_filtered_results.SetEnabled(_filteredResults.Count > 0);

        if (_selectedResult != null &&
            !_filteredResults.Contains(_selectedResult))
        {
            SelectTrainingResult(null);
        }
        else if (_selectedResult == null && _filteredResults.Count > 0)
        {
            SelectTrainingResult(_filteredResults[0]);
        }
    }

    public string ExportSelectedTrainingResultCsv()
    {
        if (_selectedResult == null)
            return string.Empty;

        return RTCServer.Instance.TrainingResults.ExportCsv(
            new[] { _selectedResult },
            "selected");
    }

    public string ExportFilteredTrainingResultsCsv()
    {
        return RTCServer.Instance.TrainingResults.ExportCsv(
            _filteredResults,
            "filtered");
    }

    private void ResetTrainingResultFilters()
    {
        _field_result_date.SetValueWithoutNotify(string.Empty);
        _field_result_user.SetValueWithoutNotify(string.Empty);
        _dropdown_result_training.SetValueWithoutNotify("전체");
        RefreshTrainingResultHistory();
    }

    private void SelectTrainingResult(TrainingResultRecord record)
    {
        _selectedResult = record;
        _button_export_selected_result.SetEnabled(record != null);
        _label_result_detail.text = record == null
            ? "선택된 결과가 없습니다."
            : FormatResultDetail(record);
    }

    private static bool MatchesDate(
        TrainingResultRecord record,
        string dateFilter)
    {
        if (string.IsNullOrWhiteSpace(dateFilter))
            return true;

        return DateTime.TryParse(
                   record.startedAtUtc,
                   CultureInfo.InvariantCulture,
                   DateTimeStyles.RoundtripKind,
                   out var startedAt) &&
               startedAt.ToLocalTime()
                   .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                   .Contains(dateFilter);
    }

    private static bool MatchesUser(
        TrainingResultRecord record,
        string userFilter)
    {
        return string.IsNullOrWhiteSpace(userFilter) ||
               (record.userName?.IndexOf(
                    userFilter,
                    StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
               (record.reportedUserName?.IndexOf(
                    userFilter,
                    StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
               (record.managedUserId?.IndexOf(
                    userFilter,
                    StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
               (record.deviceName?.IndexOf(
                    userFilter,
                    StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
               (record.deviceAlias?.IndexOf(
                    userFilter,
                    StringComparison.OrdinalIgnoreCase) ?? -1) >= 0 ||
               (record.fixedDeviceId?.IndexOf(
                    userFilter,
                    StringComparison.OrdinalIgnoreCase) ?? -1) >= 0;
    }

    private static string FormatResultRow(TrainingResultRecord record)
    {
        var startedAt = FormatLocalTime(record.startedAtUtc);
        return $"{startedAt}  |  {record.userName}  |  " +
               $"{Define.GetTrainingNameText(record.trainingType)}  |  " +
               $"{record.score}점  |  {record.activeElapsedSeconds:0.0}초";
    }

    private static string FormatResultDetail(TrainingResultRecord record)
    {
        return
            $"사용자: {record.userName}\n" +
            $"사용자 ID: {record.managedUserId}\n" +
            $"장치 보고 이름: {record.reportedUserName}\n" +
            $"장치 별칭: {record.deviceAlias}\n" +
            $"장치명: {record.deviceName}\n" +
            $"고정 ID: {record.fixedDeviceId}\n" +
            $"훈련: {Define.GetTrainingNameText(record.trainingType)} / " +
            $"{Define.GetDifficultyText(record.difficulty)}\n" +
            $"시작: {FormatLocalTime(record.startedAtUtc)}\n" +
            $"종료: {FormatLocalTime(record.endedAtUtc)}\n" +
            $"활성 시간: {record.activeElapsedSeconds:0.00}초\n" +
            $"점수: {record.score}점\n" +
            $"진행률: {record.currentTrainingCount}/" +
            $"{record.totalTrainingCount}\n" +
            $"종료 사유: {record.endReason}";
    }

    private static string FormatLocalTime(string utcValue)
    {
        return DateTime.TryParse(
            utcValue,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out var value)
            ? value.ToLocalTime().ToString(
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture)
            : utcValue;
    }

#if UNITY_EDITOR
    public bool UpdateEditorTestOfflineDevice(
        string fixedDeviceId,
        string alias,
        string userId)
    {
        var entry = RTCServer.Instance.DeviceRegistry.Get(fixedDeviceId);
        if (entry == null || entry.isConnected)
            return false;

        return RTCServer.Instance.SetDeviceAlias(
                   fixedDeviceId,
                   alias,
                   entry.deviceName) &&
               RTCServer.Instance.AssignDeviceUser(fixedDeviceId, userId);
    }

    public bool DeleteEditorTestOfflineDevice(string fixedDeviceId)
    {
        return RTCServer.Instance.DeleteDisconnectedDevice(fixedDeviceId);
    }

    public RTCManagedUserEntry AddEditorTestManagedUser(string displayName)
    {
        _field_new_managed_user.SetValueWithoutNotify(displayName);
        return AddManagedUserFromField();
    }

    public void SetEditorTestHistoryFilters(
        string date,
        string user,
        string trainingType)
    {
        _field_result_date.SetValueWithoutNotify(date ?? string.Empty);
        _field_result_user.SetValueWithoutNotify(user ?? string.Empty);
        _dropdown_result_training.SetValueWithoutNotify(
            string.IsNullOrEmpty(trainingType) ? "전체" : trainingType);
        RefreshTrainingResultHistory();
    }

    public bool SelectEditorTestHistoryResult(string participantId)
    {
        var result = _filteredResults.FirstOrDefault(
            item => item.participantId == participantId);
        SelectTrainingResult(result);
        return result != null;
    }
#endif
}

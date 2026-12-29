using Oculus.Platform.Models;
using RemoteLectureSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class Widget_UserItem : UIWidgetBase
{
    private VisualElement _screen;
    private VisualElement _details;
    private Image _preview;
    private Label _preview_status;
    private Label _summary;
    private Label _label_compact_name;
    private Label _label_name;
    private Button _button_lobby;
    private Label _label_age;
    private Label _label_gender;
    private Label _label_score;
    private Label _label_count;
    private Label _label_device;
    private Label _label_device_id;
    private TextField _field_device_alias;
    private Button _button_save_device_alias;
    private Label _label_assigned_user;
    private DropdownField _dropdown_assigned_user;
    private Button _button_assign_user;
    private Label _label_state;
    private Label _label_elapsed;
    private Label _label_last_seen;
    private Label _label_connection_health;
    private Label _label_readiness;

    private RTCUserPeer _user;
    private bool _lobbyCompact;
    private bool _dragging;
    private bool _pointerMoved;
    private int _dragPointerId = -1;
    private Vector2 _dragStartPosition;
    private readonly List<RTCManagedUserEntry> _managedUserChoices =
        new List<RTCManagedUserEntry>();
    protected override void OnInitElements()
    {
        _screen = Root.Q<VisualElement>("screen");
        _details = Root.Q<VisualElement>("details");
        _preview = Root.Q<Image>("preview");
        _preview.scaleMode = ScaleMode.ScaleToFit;
        _preview_status = Root.Q<Label>("preview_status");
        _summary = Root.Q<Label>("participant_summary");
        _label_compact_name = Root.Q<Label>("label_compact_name");
        _label_name = Root.Q<Label>("label_name");
        _button_lobby = Root.Q<Button>("button_return_lobby");
        _button_lobby.clicked += () =>
            UIManager.Instance.GetUI<UI_AdminMain>()?.MovePlayerToLobby(_user);
        _label_age = Root.Q<Label>("label_age");
        _label_gender = Root.Q<Label>("label_gender");
        _label_score = Root.Q<Label>("label_score");
        _label_count = Root.Q<Label>("label_count");
        _label_device = Root.Q<Label>("label_device");
        _label_device_id = Root.Q<Label>("label_device_id");
        _field_device_alias = Root.Q<TextField>("field_device_alias");
        _button_save_device_alias =
            Root.Q<Button>("button_save_device_alias");
        _label_assigned_user = Root.Q<Label>("label_assigned_user");
        _dropdown_assigned_user =
            Root.Q<DropdownField>("dropdown_assigned_user");
        _button_assign_user = Root.Q<Button>("button_assign_user");
        _label_state = Root.Q<Label>("label_state");
        _label_elapsed = Root.Q<Label>("label_elapsed");
        _label_last_seen = Root.Q<Label>("label_last_seen");
        _label_connection_health =
            Root.Q<Label>("label_connection_health");
        _label_readiness = Root.Q<Label>("label_readiness");
        _button_save_device_alias.clicked += () => SaveDeviceAlias();
        _button_assign_user.clicked += () => SaveAssignedUser();
        _screen.RegisterCallback<PointerDownEvent>(OnDragPointerDown);
        _screen.RegisterCallback<PointerMoveEvent>(OnDragPointerMove);
        _screen.RegisterCallback<PointerUpEvent>(OnDragPointerUp);
        _screen.RegisterCallback<PointerCaptureOutEvent>(
            OnDragPointerCaptureOut);
        _label_name.RegisterCallback<ClickEvent>(_ => RequestParticipantFocus());
    }

    public void SetUser(RTCUserPeer user)
    {
        _user = user;

        _label_name.text = user.UserName;
        _label_age.text = user.UserAge.ToString();
        _label_gender.text = Define.GetGenderText(user.UserGender);
        RefreshManagedUserChoices();
        UpdateInfo();
    }

    public void SetLobbyCompact(bool compact)
    {
        _lobbyCompact = compact;
        _label_compact_name.text = _user?.UserName ?? string.Empty;
        _label_compact_name.tooltip = _label_compact_name.text;
        _label_compact_name.style.display = compact
            ? DisplayStyle.Flex
            : DisplayStyle.None;
        _details.style.display = compact
            ? DisplayStyle.None
            : DisplayStyle.Flex;
        SetVideoTexture(_user?.VideoTexture);
    }

    public bool IsLobbyCompact => _lobbyCompact;

#if UNITY_EDITOR
    public bool IsLobbyCompactVisualValid =>
        _lobbyCompact &&
        _label_compact_name.text == _user?.UserName &&
        _label_compact_name.resolvedStyle.display == DisplayStyle.Flex &&
        _details.resolvedStyle.display == DisplayStyle.None;
#endif

    public void SetVideoTexture(Texture tex)
    {
        _preview.image = _lobbyCompact ? null : tex;
        DisplayVisualElement(_preview, _preview.image != null);
        DisplayVisualElement(_preview_status, !_lobbyCompact && _preview.image == null);
    }

    public void UpdateInfo()
    {
        if (_user == null)
            return;

        _label_score.text = _user.Score.ToString();
        _button_lobby.SetEnabled(_user.Room?.State == ETrainingState.Wait);
        _label_count.text = $"{_user.CurTrainingCount}/{_user.TotalTrainingCount}";
        _summary.text = $"{Define.GetTrainingStateText(_user.TrainingState)}    {_user.Score}점    {_label_count.text}";
        _preview_status.text = _user.TrainingState == ETrainingState.Wait
            ? _user.TrainingReadinessText
            : "영상 수신 대기";
        _label_device.text = string.IsNullOrEmpty(_user.DeviceAlias)
            ? "장치: 확인 중"
            : $"장치: {_user.DeviceAlias}";
        _label_device_id.text = string.IsNullOrEmpty(_user.FixedDeviceId)
            ? "ID: 확인 중"
            : $"ID: {ShortDeviceId(_user.FixedDeviceId)}";
        if (_field_device_alias.panel?.focusController?.focusedElement !=
            _field_device_alias)
        {
            _field_device_alias.SetValueWithoutNotify(_user.DeviceAlias);
        }
        _label_assigned_user.text =
            _user.HasSelectedManagedUser
                ? $"선택 사용자: {_user.SelectedUserName}"
                : "선택 사용자: Quest 선택 대기";
        SelectAssignedUserChoice(_user.AssignedUserId);
        _button_assign_user.SetEnabled(
            !string.IsNullOrWhiteSpace(_user.FixedDeviceId));
        _label_state.text = $"상태: {Define.GetTrainingStateText(_user.TrainingState)}";
        _label_elapsed.text =
            $"{System.TimeSpan.FromSeconds(_user.TrainingElapsedSeconds):mm\\:ss}";

        var reportAge = _user.SecondsSinceLastStatusReport;
        _label_last_seen.text = float.IsPositiveInfinity(reportAge)
            ? "대기"
            : $"{reportAge:0.0}초 전";

        var entry = RTCServer.Instance.DeviceRegistry.Get(
            _user.FixedDeviceId);
        var health = string.IsNullOrWhiteSpace(_user.FixedDeviceId)
            ? ERTCDeviceConnectionHealth.Connecting
            : RTCServer.Instance.DeviceRegistry.GetHealth(entry);
        _label_connection_health.text =
            $"연결: {RTCDeviceRegistry.GetHealthText(health)}";
        _label_connection_health.style.color = GetHealthColor(health);
        _label_readiness.text =
            $"준비: {_user.TrainingReadinessText}";
        _label_readiness.style.color =
            _user.IsReadyForTraining ||
            _user.TrainingState == ETrainingState.Progress ||
            _user.TrainingState == ETrainingState.Paused
            ? new Color(0.05f, 0.45f, 0.12f)
            : new Color(0.75f, 0.05f, 0.05f);
    }

    public bool SaveDeviceAlias()
    {
        if (_user == null ||
            string.IsNullOrWhiteSpace(_user.FixedDeviceId))
        {
            return false;
        }

        var saved = RTCServer.Instance.SetDeviceAlias(
            _user.FixedDeviceId,
            _field_device_alias.value,
            _user.DeviceName);
        UpdateInfo();
        return saved;
    }

    public void RefreshManagedUserChoices()
    {
        if (_dropdown_assigned_user == null ||
            RTCServer.Instance == null)
        {
            return;
        }

        _managedUserChoices.Clear();
        _managedUserChoices.AddRange(
            RTCServer.Instance.ManagedUsers.Users.OrderBy(
                item => item.displayName));
        var choices = new List<string> { "미배정" };
        choices.AddRange(_managedUserChoices.Select(
            item => $"{item.displayName} ({ShortId(item.userId)})"));
        _dropdown_assigned_user.choices = choices;
        SelectAssignedUserChoice(_user?.AssignedUserId);
    }

    public bool SaveAssignedUser()
    {
        if (_user == null ||
            string.IsNullOrWhiteSpace(_user.FixedDeviceId))
        {
            return false;
        }

        var selectedIndex = _dropdown_assigned_user.choices.IndexOf(
            _dropdown_assigned_user.value);
        var userId = selectedIndex <= 0
            ? string.Empty
            : _managedUserChoices[selectedIndex - 1].userId;
        var saved = RTCServer.Instance.AssignDeviceUser(
            _user.FixedDeviceId,
            userId);
        UpdateInfo();
        return saved;
    }

    private void OnDragPointerDown(PointerDownEvent evt)
    {
        if (_user == null || evt.button != 0)
            return;

        _dragPointerId = evt.pointerId;
        _dragStartPosition = evt.position;
        _pointerMoved = false;
        _screen.CapturePointer(evt.pointerId);
    }

    private void OnDragPointerMove(PointerMoveEvent evt)
    {
        if (_dragPointerId != evt.pointerId ||
            !_screen.HasPointerCapture(evt.pointerId))
        {
            return;
        }

        if (Vector2.Distance(_dragStartPosition, evt.position) >= 8f)
            _pointerMoved = true;

        if (UIManager.Instance.GetUI<UI_AdminMain>()?.IsParticipantsExpanded == true)
            return;

        if (!_dragging &&
            Vector2.Distance(_dragStartPosition, evt.position) >= 8f)
        {
            _dragging = true;
            Root.EnableInClassList("is-dragging", true);
            UIManager.Instance.GetUI<UI_AdminMain>()?
                .BeginPlayerDrag(_user, _dragStartPosition);
        }

        if (_dragging)
        {
            UIManager.Instance.GetUI<UI_AdminMain>()?
                .UpdatePlayerDrag(_user, evt.position);
            evt.StopPropagation();
        }
    }

    private void OnDragPointerUp(PointerUpEvent evt)
    {
        if (_dragPointerId != evt.pointerId)
            return;

        var clicked = !_dragging && !_pointerMoved && evt.button == 0 &&
            Vector2.Distance(_dragStartPosition, evt.position) < 8f;
        if (_dragging)
        {
            UIManager.Instance.GetUI<UI_AdminMain>()?
                .EndPlayerDrag(_user, evt.position);
            evt.StopPropagation();
        }
        _dragging = false;
        if (_screen.HasPointerCapture(evt.pointerId))
            _screen.ReleasePointer(evt.pointerId);
        ResetDragState();
        if (clicked)
            RequestParticipantFocus();
    }

    private void RequestParticipantFocus()
    {
        if (!_lobbyCompact && _user != null)
            UIManager.Instance.GetUI<UI_AdminMain>()?.FocusParticipant(_user);
    }

    private void OnDragPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (_dragging)
        {
            UIManager.Instance.GetUI<UI_AdminMain>()?
                .CancelPlayerDrag(_user);
        }
        ResetDragState();
    }

    private void ResetDragState()
    {
        _dragging = false;
        _dragPointerId = -1;
        _pointerMoved = false;
        Root.EnableInClassList("is-dragging", false);
    }

    private void SelectAssignedUserChoice(string assignedUserId)
    {
        if (_dropdown_assigned_user?.choices == null ||
            _dropdown_assigned_user.choices.Count == 0)
        {
            return;
        }

        var index = string.IsNullOrWhiteSpace(assignedUserId)
            ? -1
            : _managedUserChoices.FindIndex(
                item => item.userId == assignedUserId);
        _dropdown_assigned_user.SetValueWithoutNotify(
            index < 0
                ? _dropdown_assigned_user.choices[0]
                : _dropdown_assigned_user.choices[index + 1]);
    }

    private static string ShortDeviceId(string fixedDeviceId)
    {
        const int visibleLength = 12;
        return fixedDeviceId.Length <= visibleLength
            ? fixedDeviceId
            : fixedDeviceId.Substring(0, visibleLength);
    }

    private static string ShortId(string id)
    {
        const int visibleLength = 8;
        return string.IsNullOrWhiteSpace(id) || id.Length <= visibleLength
            ? id
            : id.Substring(id.Length - visibleLength);
    }

    private static Color GetHealthColor(
        ERTCDeviceConnectionHealth health)
    {
        switch (health)
        {
            case ERTCDeviceConnectionHealth.Online:
                return new Color(0.05f, 0.45f, 0.12f);
            case ERTCDeviceConnectionHealth.Delayed:
                return new Color(0.8f, 0.45f, 0.02f);
            case ERTCDeviceConnectionHealth.NoResponse:
            case ERTCDeviceConnectionHealth.Disconnected:
                return new Color(0.75f, 0.05f, 0.05f);
            default:
                return new Color(0.25f, 0.25f, 0.25f);
        }
    }

#if UNITY_EDITOR
    public bool SetEditorTestDeviceAlias(string alias)
    {
        _field_device_alias.value = alias;
        return SaveDeviceAlias();
    }

    public bool SetEditorTestAssignedUser(string userId)
    {
        RefreshManagedUserChoices();
        SelectAssignedUserChoice(userId);
        return SaveAssignedUser();
    }
#endif
}

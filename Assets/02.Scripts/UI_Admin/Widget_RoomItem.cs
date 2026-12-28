using UnityEngine;
using UnityEngine.UIElements;

public class Widget_RoomItem : UIWidgetBase
{
    private readonly Color selectedColor = new Color(1f, 1f, 0f);
    private readonly Color unSelectedColor = new Color(0f, 0f, 0f, 0f);

    private Button _button_menu;
    private Label _label_name;
    private Label _label_training;
    private Label _label_state;
    private Label _label_user_num;
    private Label _label_readiness;
    private TrainingRoom _room;
    private bool _selected;
    private bool _dropHighlighted;

    public TrainingRoom Room => _room;

    protected override void OnInitElements()
    {
        _button_menu = Root.Q<Button>("button_menu");
        _label_name = Root.Q<Label>("label_name");
        _label_training = Root.Q<Label>("label_training");
        _label_state = Root.Q<Label>("label_state");
        _label_user_num = Root.Q<Label>("label_user_num");
        _label_readiness = Root.Q<Label>("label_readiness");

        _button_menu.clicked += () =>
        {
            RTCServer.Instance.SelectRoom(_room);
        };
    }

    public void SetRoom(TrainingRoom room)
    {
        _room = room;
        _room.onRoomInfoChanged += UpdateRoomInfo;

        UpdateRoomInfo();
    }

    public void SetSelect(bool select)
    {
        _selected = select;
        ApplyBorderColor();
    }

    public void SetDropHighlight(bool highlighted)
    {
        _dropHighlighted = highlighted;
        ApplyBorderColor();
    }

    public void Dispose()
    {
        if (_room != null)
            _room.onRoomInfoChanged -= UpdateRoomInfo;
    }

    private void ApplyBorderColor()
    {
        var color = _dropHighlighted
            ? new Color(0.1f, 1f, 0.25f)
            : _selected
                ? selectedColor
                : unSelectedColor;
        _button_menu.style.borderTopColor = new StyleColor(color);
        _button_menu.style.borderBottomColor = new StyleColor(color);
        _button_menu.style.borderLeftColor = new StyleColor(color);
        _button_menu.style.borderRightColor = new StyleColor(color);
        var width = _dropHighlighted ? 8f : 5f;
        _button_menu.style.borderTopWidth = width;
        _button_menu.style.borderBottomWidth = width;
        _button_menu.style.borderLeftWidth = width;
        _button_menu.style.borderRightWidth = width;
    }

    private void UpdateRoomInfo()
    {
        if (_room == null)
            return;

        _label_name.text = _room.RoomName;
        _label_training.text = $"[{Define.GetTrainingNameText(_room.TrainingType)}] [{Define.GetDifficultyText(_room.Difficulty)}]";
        _label_state.text = Define.GetTrainingStateText(_room.State);
        _label_user_num.text = _room.UserNum.ToString();
        var waiting = _room.State == ETrainingState.Wait;
        _label_readiness.text = waiting
            ? $"준비 {_room.ReadyUserNum}/{_room.UserNum}"
            : $"참여 {_room.UserNum}명";
        _label_readiness.EnableInClassList(
            "ready",
            !waiting || _room.CanStartTraining);
        _button_menu.EnableInClassList(
            "room-card-progress",
            _room.State == ETrainingState.Progress);
        _button_menu.EnableInClassList(
            "room-card-paused",
            _room.State == ETrainingState.Paused);
    }
}

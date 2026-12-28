using UnityEngine;
using UnityEngine.UIElements;

public class Widget_RoomInfo : UIWidgetBase
{
    private Label _label_name;
    private Label _label_training;
    private Label _label_state;
    private Label _label_user_num;
    private Label _label_readiness;
    private Button _button_training;
    private Button _button_remove;

    protected override void OnInitElements()
    {
        _label_name = Root.Q<Label>("label_name");
        _label_training = Root.Q<Label>("label_training");
        _label_state = Root.Q<Label>("label_state");
        _label_user_num = Root.Q<Label>("label_user_num");
        _label_readiness = Root.Q<Label>("label_readiness");
        _button_training = Root.Q<Button>("button_training");
        _button_remove = Root.Q<Button>("button_remove");

        _button_training.clicked += () =>
        {
            var room = RTCServer.Instance.SelectedRoom;
            if (room == null)
                return;

            switch (room.State)
            {
                case ETrainingState.Wait:
                    room.StartTraining();
                    break;
                case ETrainingState.Progress:
                    room.PauseTraining();
                    break;
                case ETrainingState.Paused:
                    room.ResumeTraining();
                    break;
            }
        };

        _button_remove.clicked += () =>
        {
            var room = RTCServer.Instance.SelectedRoom;
            if (room == null)
                return;

            if (room.State == ETrainingState.Wait)
            {
                RTCServer.Instance.RemoveRoom(room);
            }
            else
            {
                room.EndTraining();
            }
        };
    }

    public void UpdateRoomInfo()
    {
        if (RTCServer.Instance.SelectedRoom == null)
            return;
        var room = RTCServer.Instance.SelectedRoom;

        _label_name.text = room.RoomName;
        _label_training.text = $"[{Define.GetTrainingNameText(room.TrainingType)}] [{Define.GetDifficultyText(room.Difficulty)}]";
        _label_state.text = Define.GetTrainingStateText(room.State);
        _label_user_num.text = $"{room.UserNum}명";
        var waiting = room.State == ETrainingState.Wait;
        _label_readiness.text = waiting
            ? $"준비 {room.ReadyUserNum}/{room.UserNum}"
            : $"참여 {room.UserNum}명";
        _label_readiness.EnableInClassList(
            "ready",
            !waiting || room.CanStartTraining);
        _label_readiness.tooltip = string.IsNullOrWhiteSpace(
            room.LastStartBlockReason)
            ? "고정 ID, 최신 상태 수신, 정상 연결이 모두 필요합니다."
            : room.LastStartBlockReason;

        switch (room.State)
        {
            case ETrainingState.Wait:
                _button_training.text = "시작";
                _button_training.SetEnabled(room.CanStartTraining);
                _button_remove.text = "방 삭제";
                _button_remove.SetEnabled(true);
                break;
            case ETrainingState.Progress:
                _button_training.text = "일시정지";
                _button_training.SetEnabled(true);
                _button_remove.text = "훈련 종료";
                _button_remove.SetEnabled(true);
                break;
            case ETrainingState.Paused:
                _button_training.text = "재개";
                _button_training.SetEnabled(true);
                _button_remove.text = "훈련 종료";
                _button_remove.SetEnabled(true);
                break;
            default:
                _button_training.SetEnabled(false);
                _button_remove.SetEnabled(false);
                break;
        }
    }
}

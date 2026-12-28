using TMPro;
using UnityEngine;
using UnityEngine.UI;
using RemoteLectureSystem;

public class WidgetRoomItem : MonoBehaviour
{
    #region Editor
    public TMP_Text trainingName;
    public TMP_Text trainingType;
    public TMP_Text trainingState;
    public Button buttonEnter;
    public Image imageTraining;
    #endregion

    private RoomInfo _roomInfo;

    private void Start()
    {
        buttonEnter.onClick.AddListener(() =>
        {
            RTCClient.Instance.EnterRoom(_roomInfo.roomID);
        });
    }

    public void Init(RoomInfo roomInfo)
    {
        trainingName.text = roomInfo.roomName;
        trainingType.text = Define.GetTrainingNameText(roomInfo.trainingType);
        trainingState.text = Define.GetTrainingStateText(roomInfo.state);
        _roomInfo = roomInfo;

        var data = TrainingSetting.Data.FindData(roomInfo.trainingType);
        if (data.TrainingImage)
        {
            imageTraining.sprite = data.TrainingImage;
        }
    }
}
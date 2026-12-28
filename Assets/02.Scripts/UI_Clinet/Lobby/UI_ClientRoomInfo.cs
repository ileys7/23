using TMPro;
using UnityEngine.UI;

public class UI_ClientRoomInfo : UIBase
{
    #region Editor
    public TMP_Text textRoomName;
    public TMP_Text textTraining;
    public TMP_Text textDifficulty;
    public Image imageTraining;
    public Button buttonExit;
    #endregion

    private void Start()
    {
        buttonExit.onClick.AddListener(() =>
        {
            RTCClient.Instance.ExitRoom();
        });
    }

    public void OpenRoomInfo(string roomName, ETrainingType trainingType, EDifficulty difficulty)
    {
        UIManagerVR.Instance.OpenOneUI<UI_ClientRoomInfo>();

        textRoomName.text = roomName;
        textTraining.text = Define.GetTrainingNameText(trainingType);
        textDifficulty.text = Define.GetDifficultyText(difficulty);

        imageTraining.sprite = TrainingSetting.Data.FindData(trainingType).TrainingImage;
    }
}
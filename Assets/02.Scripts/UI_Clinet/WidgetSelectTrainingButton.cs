using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WidgetSelectTrainingButton : MonoBehaviour
{
    #region Editor
    public TextMeshProUGUI textName;
    public Button buttonSelect;
    public Image imageTraining;
    #endregion

    private TrainingData _data;

    public void Init(TrainingData data, System.Action<TrainingData> onClick)
    {
        _data = data;

        textName.text = data.TrainingName;
        imageTraining.sprite = data.TrainingImage;

        buttonSelect.onClick.AddListener(() =>
        {
            onClick?.Invoke(_data);
        });
    }
}
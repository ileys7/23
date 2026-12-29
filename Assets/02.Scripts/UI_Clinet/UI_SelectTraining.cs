using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_SelectTraining : UIBase
{
    #region Editor
    public WidgetSelectTrainingButton buttonPrefab;
    public Transform buttonParent;
    public GameObject trainingSelectMenu;
    public GameObject difficultySelectMenu;

    public TextMeshProUGUI textTrainingName;
    public WidgetSelectDifficultyButton[] selectDifficultyButtons;
    public Button buttonEasy;
    public Button buttonNormal;
    public Button buttonHard;
    public Button buttonReturn;
    #endregion

    private TrainingData _selectedData;

    private void Start()
    {
        ClientUIStyle.ConfigureDesktopCanvas(trainingSelectMenu.transform);
        EnableDifficultySelect(false);

        var trainings = TrainingSetting.Data.TrainingDataList;
        var grid = buttonParent.GetComponent<GridLayoutGroup>();
        var group = (RectTransform)buttonParent;
        var title = (RectTransform)group.parent.Find("Image_Title");
        title.anchorMin = title.anchorMax = new Vector2(0.5f, 1f);
        title.anchoredPosition = Vector2.zero;
        group.anchorMin = group.anchorMax = new Vector2(0.5f, 0.5f);
        group.anchoredPosition = new Vector2(0, -70);
        float width = group.rect.width;
        float cellWidth = (width - grid.spacing.x * (trainings.Count - 1)) / trainings.Count;
        grid.cellSize = new Vector2(cellWidth, grid.cellSize.y);
        grid.childAlignment = TextAnchor.MiddleCenter;

        foreach (var data in trainings)
        {
            var inst = Instantiate(buttonPrefab, buttonParent);
            inst.transform.localScale = Vector3.one;
            inst.textName.enableAutoSizing = true;
            inst.textName.fontSizeMin = 26;
            inst.textName.fontSizeMax = 50;
            inst.imageTraining.preserveAspect = true;
            inst.imageTraining.rectTransform.sizeDelta = Vector2.one * (cellWidth - 36);
            inst.Init(data, OnClickTraining);
        }

        buttonEasy.onClick.AddListener(() => OpenTrainingScene((EDifficulty)0));
        buttonNormal.onClick.AddListener(() => OpenTrainingScene((EDifficulty)1));
        buttonHard.onClick.AddListener(() => OpenTrainingScene((EDifficulty)2));
        buttonReturn.onClick.AddListener(() => EnableDifficultySelect(false));
    }

    private void EnableDifficultySelect(bool enable)
    {
        trainingSelectMenu.SetActive(!enable);
        difficultySelectMenu.SetActive(enable);

        if (enable)
        {
            foreach (var button in selectDifficultyButtons)
            {
                button.imageTraining.sprite = _selectedData.TrainingImage;
                button.imageTraining.preserveAspect = true;
            }

            textTrainingName.text = _selectedData.TrainingName;
        }
    }

    private void OnClickTraining(TrainingData data)
    {
        _selectedData = data;
        EnableDifficultySelect(true);
    }

    public void OpenTrainingScene(EDifficulty difficulty)
    {
        if (_selectedData == null)
            return;

        TrainingManager.Instance.StartTraining(_selectedData, difficulty);
    }
}

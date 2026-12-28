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
        EnableDifficultySelect(false);

        foreach (var data in TrainingSetting.Data.TrainingDataList)
        {
            var inst = Instantiate(buttonPrefab, buttonParent);
            inst.transform.localScale = Vector3.one;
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
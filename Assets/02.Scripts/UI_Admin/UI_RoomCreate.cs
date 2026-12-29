using UnityEngine;
using UnityEngine.UIElements;

public class UI_RoomCreate : UIScreenBase
{
    #region Editor
    public Color selectColor;
    #endregion
    private Button[] _buttons_training;
    private Button[] _buttons_difficulty = new Button[3];
    private TextField _textfield_name;
    private Button _button_cancel;
    private Button _button_create;

    private ETrainingType _trainingType;
    private EDifficulty _difficulty;

    public override bool IsModal => true;

    protected override void OnInitElements()
    {
        var trainings = TrainingSetting.Data.TrainingDataList;
        _buttons_training = new Button[trainings.Count];
        var row = Root.Q<VisualElement>("training_choices");
        for (int i = 0; i < trainings.Count; i++)
        {
            int index = i;
            var button = new Button(() => SetTrainingSelect(index))
            {
                name = $"buttons_training_{i}",
                text = Define.GetTrainingNameText(trainings[i].TrainingType)
            };
            button.AddToClassList("training-choice");
            button.style.backgroundImage = new StyleBackground(trainings[i].TrainingImage);
            row.Add(button);
            _buttons_training[i] = button;
        }

        for (int i = 0; i < _buttons_difficulty.Length; i++)
        {
            _buttons_difficulty[i] = Root.Q<Button>($"buttons_difficulty_{i}");
            int index = i;
            _buttons_difficulty[i].clicked += () =>
            {
                SetDifficultySelect(index);
            };
        }

        _textfield_name = Root.Q<TextField>("textfield_name");
        _button_cancel = Root.Q<Button>("button_cancel");
        _button_create = Root.Q<Button>("button_create");

        _button_cancel.clicked += HideScreen;
        _button_create.clicked += () =>
        {
            RTCServer.Instance.CreateRoom(_textfield_name.value, _trainingType, _difficulty);
            HideScreen();
        };
    }

    public override void ShowScreen()
    {
        base.ShowScreen();

        SetTrainingSelect(0);
        SetDifficultySelect(0);
        _textfield_name.value = string.Empty;
    }

    private void SetTrainingSelect(int index)
    {
        _trainingType = TrainingSetting.Data.TrainingDataList[index].TrainingType;

        for (int i = 0; i < _buttons_training.Length; i++)
        {
            if (i == index)
            {
                _buttons_training[i].style.borderTopColor = new StyleColor(selectColor);
                _buttons_training[i].style.borderBottomColor = new StyleColor(selectColor);
                _buttons_training[i].style.borderLeftColor = new StyleColor(selectColor);
                _buttons_training[i].style.borderRightColor = new StyleColor(selectColor);
            }
            else
            {
                _buttons_training[i].style.borderTopColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _buttons_training[i].style.borderBottomColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _buttons_training[i].style.borderLeftColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _buttons_training[i].style.borderRightColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
            }
        }
    }

    private void SetDifficultySelect(int index)
    {
        _difficulty = (EDifficulty)index;

        for (int i = 0; i < _buttons_difficulty.Length; i++)
        {
            if (i == index)
            {
                _buttons_difficulty[i].style.borderTopColor = new StyleColor(selectColor);
                _buttons_difficulty[i].style.borderBottomColor = new StyleColor(selectColor);
                _buttons_difficulty[i].style.borderLeftColor = new StyleColor(selectColor);
                _buttons_difficulty[i].style.borderRightColor = new StyleColor(selectColor);
            }
            else
            {
                _buttons_difficulty[i].style.borderTopColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _buttons_difficulty[i].style.borderBottomColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _buttons_difficulty[i].style.borderLeftColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                _buttons_difficulty[i].style.borderRightColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
            }
        }
    }
}

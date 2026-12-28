using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class Snoezelen_Training : TrainingBase
{
    [System.Serializable]
    public class MoveInfo
    {
        public string name;
        public Transform transform;
        public TrainingType type;
        public Sprite image;
    }

    public enum TrainingType
    {
        Constellation,
        LightPillar,
        OpticalFiber,
        CeilingLight,
        LightButton,
        ImageActivity
    }

    [SerializeField]
    private List<MoveInfo> _moveTransforms;

    private TrainingType _curTrainigType;
    private int _curTrainingIndex;

    private ImageActivity _imageActivity;
    private CeilingLight _ceilingLight;
    private LightButton _lightButton;

    private UI_Snoezelen _uiSnoezelen;
    private UI_SnoezelenMove _uiMove;

    public ImageActivity imageActivity => _imageActivity;
    public UI_Snoezelen UiSnoezelen => _uiSnoezelen;

    public static Snoezelen_Training GetInstance()
    {
        return Instance as Snoezelen_Training;
    }

    protected override void Awake()
    {
        base.Awake();
        _imageActivity = FindObjectOfType<ImageActivity>(true);
        _ceilingLight = FindObjectOfType<CeilingLight>(true);
        _lightButton = FindObjectOfType<LightButton>(true);
        _uiSnoezelen = FindObjectOfType<UI_Snoezelen>(true);
        _uiMove = FindObjectOfType<UI_SnoezelenMove>(true);

        _uiMove.uiMove.button_left.onDown.AddListener(() => MoveNext(1));
        _uiMove.uiMove.button_right.onDown.AddListener(() => MoveNext(-1));
    }

    public void Start()
    {
        ChangeTrainingType(TrainingType.CeilingLight);

        Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            OpenGuideUI();

            Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
            {
                CloseGuideUI();
            }).AddTo(this);

        }).AddTo(this);
    }

    public void ChangeTrainingType(TrainingType type)
    {
        _uiSnoezelen.SetActiveQuestionButton(false);

        switch (_curTrainigType)
        {
            case TrainingType.ImageActivity:
                _imageActivity.EndQuestion();
                _ceilingLight.PlayBgm(true);
                break;
            case TrainingType.LightButton:
                _lightButton.End();
                _ceilingLight.PlayBgm(true);
                break;
        }

        _uiSnoezelen.ResetPage();

        switch (type)
        {
            case TrainingType.ImageActivity:
                _imageActivity.StartTheme(0);
                _uiSnoezelen.SetPage(UI_Snoezelen.Page.ImageActivity);
                _ceilingLight.PlayBgm(false);
                break;
            case TrainingType.CeilingLight:
                _uiSnoezelen.SetPage(UI_Snoezelen.Page.CeilingLight);
                _uiSnoezelen.SetActiveQuestionButton(true);
                break;
            case TrainingType.LightButton:
                _uiSnoezelen.SetActiveQuestionButton(true);
                _ceilingLight.PlayBgm(false);
                break;
        }

        _curTrainigType = type;

        MoveInfo moveInfo = _moveTransforms.Find(item => item.type == type);
        if (moveInfo == null)
        {
            Debug.LogError("MoveInfo is null " + type);
            return;
        }

        MovePosition(moveInfo.transform);
        _uiMove.ChangeTraining(moveInfo.name, moveInfo.transform, moveInfo.image);
        //_uiSnoezelen.GetComponent<RelativePositioner>().SetPlayerTransform(moveInfo.transform);

        //_uiSnoezelen.UpdateUIPos(moveInfo.transform);
    }

    //public void SetCeilingLight(int idx)
    //{
    //    _ceilingLight.SetLight(idx);
    //}

    public void StartDetailQuestion()
    {
        switch (_curTrainigType)
        {
            case TrainingType.CeilingLight:
                _ceilingLight.StartQuestion();
                break;
            case TrainingType.LightButton:
                _lightButton.StartQuestion();
                break;
        }
    }

    private void MoveNext(int offset)
    {
        int num = (int)_curTrainigType + offset;
        if (num < 0)
        {
            num = 5;
        }
        num = num % 6;

        TrainingType type = (TrainingType)num;
        ChangeTrainingType(type);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

/// <summary>
/// TrainingManager.Instance.SettingParam == 0 : 조작 훈련
/// TrainingManager.Instance.SettingParam == 1 : 조작 평가
/// </summary>
public class DrivingControl_Training : TrainingBase
{
    [System.Serializable]
    public class DrivingControlQuestion
    {
        public PartType partType;
        public GameObject partObject;
        public string question;
    }

    public enum EMode
    {
        Practice,   // 조작 훈련
        Evaluation  // 조작 평가
    }

    public enum PartType
    {
        Klaxon,
        LeftDirection,
        RightDirection,
        Wiper,
        WindowUp,
        WindowDown,
        GearR,
        GearN,
        GearD,
        SideBreak,
        Emergency,
        Aircon,
        SideMirror,
        StartEngine,
        Radio,
        InnerLight
    }

    public List<DrivingControlQuestion> questionList = new List<DrivingControlQuestion>();
    public UI_DrivingControl ui_drivingControl;
    public GameObject arrow;

    private List<DrivingControlPart> _partList = new List<DrivingControlPart>();
    private List<DrivingControlQuestion> _curQuestion = new List<DrivingControlQuestion>();
    private int _curQuestionIdx;
    private bool _doQuestionPart;
    private StepScore _stepScore = new StepScore();
    private EMode _mode;

    public static DrivingControl_Training GetInstance()
    {
        return Instance as DrivingControl_Training;
    }

    protected override void Awake()
    {
        base.Awake();

        arrow.gameObject.SetActive(false);

        _partList = new List<DrivingControlPart>(GetComponentsInChildren<DrivingControlPart>());

        for (int i = 0; i < _partList.Count; i++)
        {
            _partList[i].eventComplete += OnCompletePart;
        }

        // 모드
        if (TrainingManager_old.Instance.SettingParam == 0)
        {
            _mode = EMode.Practice;
        }
        else if (TrainingManager_old.Instance.SettingParam == 1)
        {
            _mode = EMode.Evaluation;
        }
    }

    private void Start()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
        {
            StartTraining();
        }).AddTo(this);
    }

    protected override void StartQuestion()
    {
        base.StartQuestion();

        UiGuide.SetActivePanel(false);

        int questionCnt = 0;

        if (_mode == EMode.Practice)
        {
            questionCnt = questionList.Count;
        }
        else if (_mode == EMode.Evaluation)
        {
            questionCnt = 5;
        }

        _curQuestionIdx = 0;
        _curQuestion.Clear();

        List<DrivingControlQuestion> allList = new List<DrivingControlQuestion>(questionList);
        for (int i = 0; i < questionCnt; i++)
        {
            DrivingControlQuestion rndQuestion = Util.GetRandomListItemAndRemove(allList);
            _curQuestion.Add(rndQuestion);
        }

        DoQuestionPart();
    }

    public override void EndQuestion()
    {
        base.EndQuestion();

        if (TrainingManager_old.Instance.SettingParam == 1)
        {
            UiGuide.SetActivePanel(true);
            UiGuide.SetMessage(string.Format("결과 점수 : {0}점", _stepScore.GetTotalScore()));
        }
    }

    private void DoQuestionPart()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        {
            _doQuestionPart = true;
            UI_TextPopup.Instance.Open(_curQuestion[_curQuestionIdx].question, new Vector3(0f, 0.3f, 0.4f));

            if (_mode == EMode.Practice)
            {
                var question = _curQuestion.Find((item) => item.partType == _curQuestion[_curQuestionIdx].partType);
                arrow.gameObject.SetActive(true);
                arrow.transform.position = question.partObject.transform.position + (Vector3.up * 0.05f);
                arrow.transform.rotation = Quaternion.identity;
            }

        }).AddTo(this);
    }

    private void OnCompletePart(PartType partType)
    {
        if (!_doQuestionPart)
            return;

        if (_curQuestionIdx >= _curQuestion.Count)
            return;

        if (_mode == EMode.Practice)
        {
            arrow.gameObject.SetActive(false);
        }

        if (_curQuestion[_curQuestionIdx].partType == partType)
        {
            UI_TextPopup.Instance.Close();
            UiGuide.SetResult(true);
            _stepScore.SetScore(_curQuestionIdx, GetPartScore());
            _curQuestionIdx++;
            _doQuestionPart = false;

            if (_curQuestionIdx >= _curQuestion.Count)
            {
                EndQuestion();
            }
            else
            {
                DoQuestionPart();
            }
        }
        else
        {
            _stepScore.SetScore(_curQuestionIdx, 0);
            UiGuide.SetResult(false);
        }
    }

    private int GetPartScore()
    {
        return 2;

        // 난이도 삭제
        //switch (TrainingManager.Instance.TrainingDifficulty)
        //{
        //    case TrainingDifficulty.Easy:
        //        if (_curQuestionIdx == 2)
        //            return 4;
        //        else
        //            return 3;
        //    case TrainingDifficulty.Normal:
        //        if (_curQuestionIdx == 0 || _curQuestionIdx == 1)
        //            return 2;
        //        else
        //            return 3;
        //    case TrainingDifficulty.Hard:
        //        return 2;
        //}

        //return 0;
    }
}

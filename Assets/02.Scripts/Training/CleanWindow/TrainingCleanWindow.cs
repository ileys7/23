using System;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.Serialization;

public class TrainingCleanWindow : TrainingSceneBase
{
    [System.Serializable]
    public struct DifficultyData
    {
        [LabelText("시간제한")]
        public float limitTime;
        [LabelText("스폰지강도")]
        public float brushStrength;
    }

    [System.Serializable]
    public struct ScoreData
    {
        [LabelText("점수")]
        public int score;
        [LabelText("퍼센티지(이상)")]
        public float percent;
    }

    #region Editor
    public List<DifficultyData> difficultyList = new List<DifficultyData>();
    public List<ScoreData> scoreList = new List<ScoreData>();
    public CleanWindowObject windowObject;
    public CleaningSponge spongeObject;
    public WaterSpray waterSpray;
    #endregion

    private SerialDisposable scoreDisposable = new SerialDisposable();

    public override ETrainingType TrainingType => ETrainingType.CleanWindow;

    protected override void OnInit()
    {
        spongeObject.SetGrabEnable(false);
        spongeObject.strength = GetDifficultyData().brushStrength;

        waterSpray.SetGrabEnable(false);
    }

    protected override void OnStartTraining()
    {
        scoreDisposable.Disposable = Observable.Interval(TimeSpan.FromSeconds(1f))
            .Subscribe(_ =>
            {
                if (!IsProgressQuestion)
                    return;

                Score.Value = GetScore();
                if (Score.Value == 10)
                {
                    EndQuestion();
                }
            })
            .AddTo(this);
    }

    protected override void OnEndTraining()
    {
    }

    protected override void OnStartQuestion()
    {
        SetTimer(GetDifficultyData().limitTime, false);

        spongeObject.SetGrabEnable(true);
        waterSpray.SetGrabEnable(true);
    }

    protected override void OnEndQuestion()
    {
        Score.Value = GetScore();
    }

    private DifficultyData GetDifficultyData()
    {
        return difficultyList[(int)TrainingManager.Instance.Difficulty];
    }

    private int GetScore()
    {
        float percent = windowObject.GetCleanPercent();
        var list = scoreList.FindAll(item => item.percent < percent);

        if (list.Count == 0)
            return 0;

        list.Sort((item1, item2) => item1.score.CompareTo(item1.score));

        return list[0].score;
    }
}
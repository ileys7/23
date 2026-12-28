using Sirenix.OdinInspector;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
public class TrainingPicturePuzzle : TrainingSceneBase
{
    [System.Serializable]
    public struct DifficultyData
    {
        [LabelText("보드")]
        public PicturePuzzleBoardObject boardObject;
        [LabelText("시간제한")]
        public float limitTime;
    }

    #region Editor
    public List<DifficultyData> difficultyList = new List<DifficultyData>();
    public List<Texture2D> puzzleImageList = new List<Texture2D>();
    public PicturePuzzleQuestionObject picturePuzzleQuestionObject;
    #endregion

    private PicturePuzzleBoardObject _board;
    private List<Texture2D> _curImageList = new List<Texture2D>();

    public override ETrainingType TrainingType => ETrainingType.PicturePuzzle;

    protected override void OnInit()
    {
        // 랜덤 시드
        Random.InitState((int)System.DateTime.Now.Ticks);

        _board = GetDifficultyData().boardObject;
        foreach (var data in difficultyList)
        {
            if (data.boardObject != _board)
            {
                data.boardObject.gameObject.SetActive(false);
            }
        }
        
        _board.Init();
        _board.SetActivePieces(false);
        _board.onComplete += OnComplete;

        _curImageList.AddRange(puzzleImageList);

        picturePuzzleQuestionObject.SetEnableImage(false);
    }

    protected override void OnStartTraining()
    {
    }

    protected override void OnStartQuestion()
    {
        SetTimer(GetDifficultyData().limitTime);

        if (puzzleImageList.Count == 0)
        {
            puzzleImageList.AddRange(puzzleImageList);
        }
        var rndImage = Util.GetRandomListItemAndRemove(_curImageList);

        _board.SetGrabEnable(false);
        _board.SetImage(rndImage);
        _board.Shuffle();
        _board.SetActivePieces(true);
        picturePuzzleQuestionObject.SetImage(rndImage);
        picturePuzzleQuestionObject.SetEnableImage(true);

        UIManagerVR.Instance.GetUI<UI_Timer>().Open();

        Observable.Timer(System.TimeSpan.FromSeconds(0.5f))
            .Subscribe(_ => _board.SetGrabEnable(true))
            .AddTo(this);
    }

    protected override void OnEndQuestion()
    {
        //UIManagerVR.Instance.GetUI<UI_Timer>().Close();
    }

    protected override void OnEndTraining()
    {
    }

    //private void Update()
    //{
    //    if (IsProgressQuestion)
    //    {
    //        _curTime -= Time.deltaTime;
    //        UIManagerVR.Instance.GetUI<UI_Timer>().SetTime(_curTime);

    //        if (_curTime <= 0f)
    //        {
    //            SetQuestionResult(false);
    //        }
    //    }
    //}

    private DifficultyData GetDifficultyData()
    {
        return difficultyList[(int)TrainingManager.Instance.Difficulty];
    }

    private void OnComplete()
    {
        if (!IsProgressQuestion)
            return;
        
        SetQuestionResult(true);
    }
}
using DG.Tweening;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class TrainingCupsAndBalls : TrainingSceneBase
{
    public enum ECurveType
    {
        Up,
        Down
    }

    public enum EState
    {
        None,
        BallSet,
        CupSet,
        ShuffleReady,
        Shuffle,
        Select,
    }

    [System.Serializable]
    public struct DifficultyData
    {
        [LabelText("컵 개수")]
        public int cupCount;
        [LabelText("섞는 횟수")]
        public int shuffleCount;
        [LabelText("섞는 속도")]
        public float shuffleSpeed;
        [LabelText("섞는 간격시간")]
        public float shuffleInterval;
    }

    public struct CurveInfo
    {
        public CupObject cup;
        public int startIndex;
        public int endIndex;
        public ECurveType curveType;
    }

    #region Editor
    public CupsAndBallsNPC npc;
    public GrabBallObject ballObject;
    public List<CupObject> cupObjectList = new List<CupObject>();
    public List<DifficultyData> difficultyList = new List<DifficultyData>();
    public AudioClip shuffleAudio;
    #endregion

    private readonly Vector3 BallOffset = new Vector3(0f, 0.035f, 0f);

    private List<Vector3> _startPointList = new List<Vector3>();
    private List<CupObject> _cupSlotList = new List<CupObject>();       // 해당 위치에 있는컵
    private CurveInfo[] _curveInfos = new CurveInfo[2];
    private EState _curState;
    private CupObject _answerCup;   // 정답
    private bool _answerSelected;

    public override ETrainingType TrainingType => ETrainingType.CupsAndBalls;

    protected override void OnInit()
    {
        // 랜덤 시드
        Random.InitState((int)System.DateTime.Now.Ticks);

        _startPointList.Clear();
        foreach (var cup in cupObjectList)
        {
            _startPointList.Add(cup.transform.position);
            cup.gameObject.SetActive(false);

            // 컵이벤트
            cup.onSelect += OnSelectCup;
        }

        // 컵개수 세팅
        int cupCount = GetDifficultyData().cupCount;
        for (int i = 0; i < cupCount; i++)
        {
            _cupSlotList.Add(cupObjectList[i]);
        }

        ballObject.gameObject.SetActive(false);
    }

    protected override void OnStartTraining()
    {

    }

    protected override void OnEndTraining()
    {
    }

    protected override void OnStartQuestion()
    {
        _answerSelected = false;
        SetState(EState.BallSet);
    }

    protected override void OnEndQuestion()
    {

    }

    protected override void OnUpdate()
    {
        switch (_curState)
        {
            case EState.CupSet:
                int endCount = 0;
                // 컵을 위에서 아래로 이동
                for (int i = 0; i < _cupSlotList.Count; i++)
                {
                    var cup = _cupSlotList[i];
                    cup.transform.position =
                        Vector3.MoveTowards(cup.transform.position, _startPointList[i], Time.deltaTime * 0.2f);

                    if (cup.transform.position == _startPointList[i])
                    {
                        endCount++;
                    }
                }

                if (endCount >= _cupSlotList.Count)
                {
                    SetState(EState.ShuffleReady);
                }
                break;
        }
    }

    private void SetState(EState state)
    {
        switch (state)
        {
            case EState.BallSet:
                // 컵을 안보이게
                SetVisibleCup(false);
                SetEnableGrab(false);
                SetCupStartPosition();

                // 정답 세팅
                int answerIndex = Random.Range(0, _cupSlotList.Count);
                // 구슬 위치 세팅
                ballObject.SetKinematic(true);
                ballObject.transform.position = _startPointList[answerIndex] + BallOffset;
                ballObject.gameObject.SetActive(true);

                _answerCup = _cupSlotList[answerIndex];

                UIManagerVR.Instance.GetUI<UI_SimpleMessage>().Open("구슬의 위치를 확인하세요.", 3f);

                // 일정시간 기다리고 컵세팅
                Observable.Timer(System.TimeSpan.FromSeconds(5f))
                    .Subscribe(_ => SetState(EState.CupSet))
                    .AddTo(this);
                break;
            case EState.CupSet:
                // 컵을 보이게
                SetVisibleCup(true);
                // 컵위치 위로
                foreach (var cup in _cupSlotList)
                {
                    cup.transform.position += new Vector3(0f, 0.2f, 0f);
                }
                break;
            case EState.ShuffleReady:
                // 컵위치 정위치로
                SetCupStartPosition();
                // 일정시간 기다리고 셔플
                Observable.Timer(System.TimeSpan.FromSeconds(1f))
                    .Subscribe(_ => SetState(EState.Shuffle))
                    .AddTo(this);
                break;
            case EState.Shuffle:
                // 구슬 안보이게
                ballObject.gameObject.SetActive(false);

                // 셔플 시작
                var difficultyData = GetDifficultyData();
                StartCoroutine(ShuffleCoroutine(difficultyData.shuffleCount, difficultyData.shuffleSpeed, difficultyData.shuffleInterval));
                break;
            case EState.Select:
                UIManagerVR.Instance.GetUI<UI_SimpleMessage>().Open("구슬이 들어있는 컵을 손으로 잡아 주세요.", 3f);
                // 그랩 동작
                npc.SetIdle();
                SetEnableGrab(true);
                break;
            //case EState.Result:
            //    Observable.Timer(System.TimeSpan.FromSeconds(5f))
            //        .Subscribe(_ => EndQuestion())
            //        .AddTo(this);
            //    break;
        }
        _curState = state;
    }

    private IEnumerator ShuffleCoroutine(int count, float speed, float interval)
    {
        for (int i = 0; i < count; i++)
        {
            // 랜덤 2개 뽑기
            var list = GetRandomList();

            int index1 = Util.GetRandomListItemAndRemove(list);
            int index2 = Util.GetRandomListItemAndRemove(list);
            SetCurveInfo(index1, index2);
            
            npc.PlayShuffle(_curveInfos[0].cup.gameObject, _curveInfos[1].cup.gameObject);
            PlaySound(shuffleAudio);

            float factor = 0f;

            while (factor <= 1f)
            {
                _curveInfos[0].cup.transform.position = GetCurvePoint(
                    _startPointList[_curveInfos[0].startIndex],
                    _startPointList[_curveInfos[0].endIndex],
                    _curveInfos[0].curveType,
                    factor);

                _curveInfos[1].cup.transform.position = GetCurvePoint(
                    _startPointList[_curveInfos[1].startIndex],
                    _startPointList[_curveInfos[1].endIndex],
                    _curveInfos[1].curveType,
                    factor);

                yield return null;

                factor += Time.deltaTime * speed;
            }

            // 위치이동 완료
            _curveInfos[0].cup.transform.position = _startPointList[_curveInfos[0].endIndex];
            _curveInfos[1].cup.transform.position = _startPointList[_curveInfos[1].endIndex];
            _cupSlotList[_curveInfos[0].endIndex] = _curveInfos[0].cup;
            _cupSlotList[_curveInfos[1].endIndex] = _curveInfos[1].cup;

            npc.StopShuffle();
            yield return new WaitForSeconds(interval);
        }

        // 셔플 종료
        SetState(EState.Select);
    }

    private void SetCurveInfo(int index1, int index2)
    {
        _curveInfos[0].cup = _cupSlotList[index1];
        _curveInfos[0].startIndex = index1;
        _curveInfos[0].endIndex = index2;
        _curveInfos[0].curveType = ECurveType.Up;

        _curveInfos[1].cup = _cupSlotList[index2];
        _curveInfos[1].startIndex = index2;
        _curveInfos[1].endIndex = index1;
        _curveInfos[1].curveType = ECurveType.Down;
    }

    private List<int> GetRandomList()
    {
        // 난이도에 따른 컵 인덱스 리스트
        var list = new List<int>();
        for (int i = 0; i < GetDifficultyData().cupCount; i++)
        {
            list.Add(i);
        }

        return list;
    }

    private Vector3 GetCurvePoint(Vector3 start, Vector3 end, ECurveType curveType, float factor)
    {
        Vector3 dir = end - start;
        float offset = 0.1f + dir.magnitude * 0.1f; // 셔플시 컵앞뒤 간격으로 사용
        if (curveType == ECurveType.Down)
        {
            offset = -offset;
        }

        Vector3 cotrol1 = start + (dir * 0.33f) + new Vector3(offset, 0f, 0f);
        Vector3 cotrol2 = start + (dir * 0.66f) + new Vector3(offset, 0f, 0f);
        return DOCurve.CubicBezier.GetPointOnSegment(start, cotrol1, end, cotrol2, factor);
    }

    private DifficultyData GetDifficultyData()
    {
        return difficultyList[(int)TrainingManager.Instance.Difficulty];
    }

    private void SetVisibleCup(bool visible)
    {
        foreach (var cup in _cupSlotList)
        {
            cup.gameObject.SetActive(visible);
        }
    }

    private void SetEnableGrab(bool enable)
    {
        foreach (var cup in cupObjectList)
        {
            cup.SetGrabEnable(enable);
        }
    }

    private void SetCupStartPosition()
    {
        for (int i = 0; i < _cupSlotList.Count; i++)
        {
            _cupSlotList[i].transform.SetPositionAndRotation(_startPointList[i], Quaternion.identity);
        }
    }

    private void OnSelectCup(GrabObjectBase grabObject)
    {
        if (_curState != EState.Select)
            return;

        CupObject cup = grabObject as CupObject;

        if (cup == null)
            return;

        if (_answerSelected)
            return;

        // 구슬 위치 이동, 보이게
        ballObject.transform.position = _answerCup.transform.position + BallOffset;
        ballObject.SetKinematic(false);
        ballObject.gameObject.SetActive(true);

        // 정답확인
        if (_answerCup == cup)
        {
            SetQuestionResult(true, 5f);
        }
        else
        {
            SetQuestionResult(false, 5f);
        }

        _answerSelected = true;
    }
}
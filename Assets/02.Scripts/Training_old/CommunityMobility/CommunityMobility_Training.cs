using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class CommunityMobility_Training : TrainingBase
{
    public enum EState
    {
        WaitBus,
        InBus
    }

    [SerializeField]
    private List<BusInfoData> _busInfoData = new List<BusInfoData>();
    [SerializeField]
    private float _startWaitDelay;
    [SerializeField]
    private Bus _busObject;
    [SerializeField]
    private BusStation _busStation;
    [SerializeField]
    private UI_TakeBus _uiTakeBus;
    [SerializeField]
    private Transform _busSpawnPos;
    [SerializeField]
    private Transform _busStopPos;
    [SerializeField]
    private Transform _busEndPos;
    [SerializeField]
    private AudioClip _outBusBGM;
    [SerializeField]
    private AudioClip _inBusBGM;

    //FSM
    private FSM<CommunityMobility_Training> _fsm;

    private BusInfoData _answerBusInfo;
    private int _answerStationIndex;
    private List<BusInfoData> _questionBusInfoList = new List<BusInfoData>();
    private Bus _curBus;
    private StepScore _stepScore = new StepScore();

    public Bus BusObject => _busObject;
    public int AnswerStationIndex => _answerStationIndex;
    public UI_TakeBus UiTakeBus => _uiTakeBus;
    public Transform BusSpawnPos => _busSpawnPos;
    public Transform BusStopPos => _busStopPos;
    public Transform BusEndPos => _busEndPos;
    public BusInfoData AnswerBusInfo => _answerBusInfo;
    public List<BusInfoData> QuestionBusInfoList => _questionBusInfoList;
    public Bus CurBus => _curBus;
    public StepScore stepScore => _stepScore;
    public AudioClip OutBusBGM => _outBusBGM;
    public AudioClip InBusBGM => _inBusBGM;

    public static CommunityMobility_Training GetInstance()
    {
        return Instance as CommunityMobility_Training;
    }

    protected override void Awake()
    {
        base.Awake();

        _fsm = new FSM<CommunityMobility_Training>(this);
        _fsm.AddState(EState.WaitBus, new CommunityMobility_WaitBus());
        _fsm.AddState(EState.InBus, new CommunityMobility_InBus());
    }

    private void Start()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
        {
            StartTraining();
        }).AddTo(this);

        Observable.Timer(System.TimeSpan.FromSeconds(10f)).Subscribe(_ =>
        {
            CloseGuideUI();
        }).AddTo(this);

        _curBus = _busObject;
        _curBus.gameObject.SetActive(false);
    }

    protected override void StartQuestion()
    {
        _stepScore.Clear();
        _questionBusInfoList.Clear();

        List<BusInfoData> busList = new List<BusInfoData>(_busInfoData);

        // 난이도별 설정
        int busInfoCnt = 0;
        switch (TrainingManager_old.Instance.TrainingDifficulty)
        {
            case TrainingDifficulty.Easy:
                busInfoCnt = 2;
                break;
            case TrainingDifficulty.Normal:
                busInfoCnt = 3;
                break;
            case TrainingDifficulty.Hard:
                busInfoCnt = 4;
                break;
        }

        for (int i = 0; i < busInfoCnt; i++)
        {
            if (busList.Count == 0)
                Debug.LogError("버스정보 숫자부족!");

            int rnd = Random.Range(0, busList.Count);
            _questionBusInfoList.Add(busList[rnd]);
            busList.RemoveAt(rnd);
        }

        // 정답 선택
        int answerIdx = Random.Range(0, _questionBusInfoList.Count);
        _answerBusInfo = _questionBusInfoList[answerIdx];
        _answerStationIndex = Random.Range(0, _answerBusInfo.stationInfoList.Count);

        _busStation.SetRouteMap(_questionBusInfoList);
        
        string message = string.Format("<color=red>{0}</color>로 이동하는 버스를 타세요.", _answerBusInfo.stationInfoList[_answerStationIndex].stationName);
        UI_TextPopup.Instance.Open(message, new Vector3(0f, 0.45f, 0.55f));

        //_uiTakeBus.SetQuestionText(_answerBusInfo.stationInfoList[_answerStationIndex].stationName);
        Util.ShuffleList(_questionBusInfoList);

        // 일정시간후 버스 오기 시작
        Observable.Timer(System.TimeSpan.FromSeconds(_startWaitDelay)).Subscribe(_ => ChangeState(EState.WaitBus)).AddTo(this);
    }

    public void InitBus(BusInfoData data)
    {
        //if (_curBus != null)
        //{
        //    Destroy(_curBus.gameObject);
        //}

        //_curBus = GameObject.Instantiate(BusPrefab, BusSpawnPos.position, BusSpawnPos.rotation);
        _curBus.gameObject.SetActive(true);
        _curBus.transform.SetPositionAndRotation(BusSpawnPos.position, BusSpawnPos.rotation);
        _curBus.SetBusData(data);
        //_curBus.SetBusData(data);
    }

    public void ChangeState(EState state)
    {
        _fsm.ChangeState(state);
    }
}


using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UniRx;
using DG.Tweening;

public class FinancialManagement_Training : TrainingBase
{
    public enum TrainingState
    {
        Start,
        InsertObject,
        SelectType,
        Password,
        Withdrawal,
        ReturnObject,
        TakeMoney,
        SelectBank,
        AccountNum,
        Transfer,
        TransferEnd,
    }

    public enum QuestionType
    {
        Withdraw,   // 출금
        Transfer    // 이체
    }

    public enum TransactionType
    {
        [Description("카드")]
        Card,
        [Description("통장")]
        Passbook
    }

    public enum BankType
    {
        [Description("농협")]
        NH,
        [Description("KB국민은행")]
        KB,
        [Description("신한은행")]
        SH,
        [Description("기업은행")]
        IBK,
        [Description("우리은행")]
        WOORI,
        [Description("DHC은행")]
        DHC
    }

    [SerializeField]
    private float _rememberTime;
    [SerializeField]
    private ATMControlUI _atmControlUI;
    [SerializeField]
    private TrainingObject _cardObject;
    [SerializeField]
    private TrainingObject _passbookObject;
    [SerializeField]
    private TrainingObject _recieptObject;
    [SerializeField]
    private TrainingObject _moneyObject;
    [SerializeField]
    private FinancialTrigger _cardTrigger;
    [SerializeField]
    private FinancialTrigger _passbookTrigger;
    [SerializeField]
    private ATM_Led _atmLed;
    [SerializeField]
    private DOTweenPath _cardTween;
    [SerializeField]
    private DOTweenPath _passbookTween;
    [SerializeField]
    private DOTweenPath _moneyCoverTween;
    [SerializeField]
    private DOTweenPath _recieptTween;

    // 사운드
    public AudioClip audio_insertEffect;
    public AudioClip audio_insertCardVoice;
    public AudioClip audio_insertPassbookVoice;
    public AudioClip audio_reciept;
    public AudioClip audio_cashOut;
    public AudioClip audio_warninig;

    //FSM
    private FSM<FinancialManagement_Training> _fsm;

    private bool _issueReciept;
    private Dictionary<int, int> _scoreDic = new Dictionary<int, int>();    // Step, Score;

    // 문제
    private QuestionType _questionType;
    private TransactionType _transactionType;
    private string _password;
    private int _money;
    private BankType _bank;
    private string _accountNum;

    // Object
    private AudioSource _warningAudioSource;
    private UI_FinancialTutorial _uiTutorial;

    public float RememberTime => _rememberTime;
    public ATMControlUI AtmControlUI => _atmControlUI;
    public FSM<FinancialManagement_Training> Fsm => _fsm;
    public TrainingObject CardObject => _cardObject;
    public TrainingObject PassbookObject => _passbookObject;
    public TrainingObject RecieptObject => _recieptObject;
    public TrainingObject MoneyObject => _moneyObject;
    public FinancialTrigger CardTrigger => _cardTrigger;
    public FinancialTrigger PassbookTrigger => _passbookTrigger;
    public ATM_Led AtmLed => _atmLed;
    public QuestionType questionType => _questionType;
    public TransactionType transactionType => _transactionType;
    public BankType bank => _bank;
    public string AccountNum => _accountNum;
    public string Password => _password;
    public int Money => _money;
    public UI_FinancialTutorial UiTutorial => _uiTutorial;

    public bool IsIssueReciept
    {
        get => _issueReciept;
        set => _issueReciept = value;
    }

    public static FinancialManagement_Training GetInstance()
    {
        return Instance as FinancialManagement_Training;
    }

    protected override void Awake()
    {
        base.Awake();

        _fsm = new FSM<FinancialManagement_Training>(this);

        _fsm.AddState(TrainingState.Start, new FinancialManagement_Start());
        _fsm.AddState(TrainingState.InsertObject, new FinancialManagement_InsertObject());
        _fsm.AddState(TrainingState.SelectType, new FinancialManagement_SelectType());
        _fsm.AddState(TrainingState.Password, new FinancialManagement_Password());
        _fsm.AddState(TrainingState.Withdrawal, new FinancialManagement_Withdrawal());
        _fsm.AddState(TrainingState.ReturnObject, new FinancialManagement_ReturnObject());
        _fsm.AddState(TrainingState.TakeMoney, new FinancialManagement_TakeMoney());
        _fsm.AddState(TrainingState.SelectBank, new FinancialManagement_SelectBank());
        _fsm.AddState(TrainingState.AccountNum, new FinancialManagement_AccountNum());
        _fsm.AddState(TrainingState.Transfer, new FinancialManagement_Transfer());
        _fsm.AddState(TrainingState.TransferEnd, new FinancialManagement_TransferEnd());

        _uiTutorial = FindObjectOfType<UI_FinancialTutorial>(true);

        // TEST
        //TrainingManager.Instance.TrainingDifficulty = TrainingDifficulty.Hard;
    }

    private void Start()
    {
        SetInactiveObject();

        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
        {
            StartTraining();
        }).AddTo(this);
    }

    private void Update()
    {
        _fsm.Update();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Fsm.ChangeState(TrainingState.ReturnObject);
            //PlayReturnObject(null);
            //PlayInsertObject(() => Debug.Log("!DSD@"));
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            PlayInsertObject(null);
            //PlayInsertObject(() => Debug.Log("!DSD@"));
        }
    }

    protected override void StartQuestion()
    {
        base.StartQuestion();

        _issueReciept = false;
        _scoreDic.Clear();

        // 문제 설정
        _questionType = Util.RandomEnum<QuestionType>();
        _transactionType = Util.RandomEnum<TransactionType>();
        _password = CreateQuestionPassword();
        _money = CreateQuestionMoeny();

        if (_questionType == QuestionType.Transfer)
        {
            _bank = Util.RandomEnum<BankType>();
            _accountNum = string.Empty;
            for (int i = 0; i < 8; i++)
            {
                _accountNum += Random.Range(0, 10).ToString();
            }
        }

        _fsm.ChangeState(TrainingState.Start);
       
        SetQuestionMessage();

        _atmControlUI.ChangePage(ATMControlUI.Page.Start);
    }

    public void SetQuestionMessage()
    {
        SetGuideText(_questionType, string.Format("{0:N0}", _money), _password, true);
    }

    public void SetDifficultyMessage(bool visiblePassword, bool visibleMoney)
    {
        string password = string.Empty;

        if (visiblePassword)
            password = _password;
        else
            password = "□□□□";

        string money = string.Empty;
        if (visibleMoney)
            money = _money.ToString();
        else
            money = "□□□□";

        SetGuideText(_questionType, money, password);
    }

    public void ChangeState(TrainingState state)
    {
        _fsm.ChangeState(state);
    }

    private string CreateQuestionPassword()
    {
        string password = string.Empty;
        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Easy)
        {
            List<int> passwordList = new List<int>();
            passwordList.Add(Random.Range(0, 10));
            passwordList.Add(Random.Range(0, 10));
            passwordList.Add(Random.Range(0, 10));

            // 4444가 나올확률을 배제한다
            passwordList.Remove(4);
            if (passwordList.Count == 0)
            {
                passwordList.Add(2);
                passwordList.Add(5);
            }

            for (int i = 0; i < 4; i++)
            {
                password += Util.GetRandomListItem(passwordList);
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                password += Random.Range(0, 10).ToString();
            }
        }

        return password;
    }

    private int CreateQuestionMoeny()
    {
        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Easy)
        {
            List<int> moneyList = new List<int>();
            moneyList.Add(10000);
            moneyList.Add(50000);
            moneyList.Add(100000);
            moneyList.Add(300000);
            moneyList.Add(500000);
            moneyList.Add(1000000);

            return Util.GetRandomListItem(moneyList);
        }
        else
        {
            return Random.Range(1, 101) * 10000;
        }
    }

    private void SetGuideText(QuestionType type, string money, string password, bool first = false)
    {
        string postposition = string.Empty;
        if (_transactionType == TransactionType.Card)
            postposition = "를";
        else
            postposition = "을";

        string message = string.Empty;
        string transactionStr = string.Format("<color=red>{0}</color>", Util.GetEnumDescription(_transactionType));
        transactionStr += postposition;
        string moneyStr = string.Format("<color=red>{0}</color>", money);
        string passwordStr = string.Format("<color=red>{0}</color>", password);

        if (type == QuestionType.Withdraw)
        {
            message = string.Format("{0} 이용해 인출해 보세요.\n비밀번호 : {1}\n인출금액 : {2}원",
                transactionStr, passwordStr, moneyStr);
        }
        else
        {
            string bankStr = string.Format("<color=red>{0}</color>", Util.GetEnumDescription(_bank));
            string accountNumStr = string.Format("<color=red>{0}</color>", GetAccountNumString());

            message = string.Format("{0} 이용해 송금해 보세요.\n비밀번호 : {1}\n계좌번호 : {2} {3}\n송금금액 : {4}원",
                transactionStr, passwordStr, bankStr, accountNumStr, moneyStr);
        }

        if (first && TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Hard)
        {
            message += "\n<size=25><color=blue>어려움 난이도에서는 잠시후 비밀번호와 금액이 안보이게 됩니다.</color></size>"; 
        }

        UI_Guide uiGuide = FindObjectOfType<UI_Guide>(true);
        uiGuide.SetMessage(message);
    }

    public string GetAccountNumString()
    {
        string acc0 = _accountNum.Substring(0, 3);
        string acc1 = _accountNum.Substring(3, 4);
        string acc2 = _accountNum.Substring(7, 1);

        return acc0 + "-" + acc1 + "-" + acc2;
    }

    private void SetInactiveObject()
    {
        _cardTween.gameObject.SetActive(false);
        _passbookTween.gameObject.SetActive(false);
        _moneyObject.gameObject.SetActive(false);
        _cardObject.gameObject.SetActive(false);
        _recieptObject.gameObject.SetActive(false);
        _passbookObject.gameObject.SetActive(false);
        _recieptTween.gameObject.SetActive(false);
    }

    public void SetVisibleFinancialObject(bool visible)
    {
        _cardObject.gameObject.SetActive(visible);
        _passbookObject.gameObject.SetActive(visible);

        if (!visible)
        {
            _cardObject.GrabEnd(Vector3.zero, Vector3.zero);
            _passbookObject.GrabEnd(Vector3.zero, Vector3.zero);
        }
    }

    public void SetInvisibleTweenObject()
    {
        _cardTween.gameObject.SetActive(false);
        _passbookTween.gameObject.SetActive(false);
    }
    
    public void SetStartInsertObject()
    {
        SetVisibleFinancialObject(true);

        _cardObject.ResetTransform();
        _passbookObject.ResetTransform();

        if (_transactionType == TransactionType.Card)
            PlaySound(audio_insertCardVoice);
        else
            PlaySound(audio_insertPassbookVoice);
    }

    public TrainingResult CheckTriggerFinancialObject(FinancialTrigger trigger, Collider collider)
    {
        if (trigger == _cardTrigger)
        {
            if (collider == _cardObject.Collider)
            {
                if (_transactionType == TransactionType.Card)
                    return TrainingResult.Success;
                else
                    return TrainingResult.Fail;
            }
            else if (collider == _passbookObject.Collider)
                return TrainingResult.Fail;
        }
        else if (trigger == _passbookTrigger)
        {
            if (collider == _passbookObject.Collider)
            {
                if (_transactionType == TransactionType.Passbook)
                    return TrainingResult.Success;
                else
                    return TrainingResult.Fail; 
            }
            else if (collider == _cardObject.Collider)
                return TrainingResult.Fail;
        }

        return TrainingResult.None;
    }

    public void PlayInsertObject(UnityEngine.Events.UnityAction onComplete)
    {
        DOTweenPath tween = null;
        if (_transactionType == TransactionType.Card)
        {
            tween = _cardTween;
        }
        else if (_transactionType == TransactionType.Passbook)
        {
            tween = _passbookTween;
        }

        if (tween == null)
            return;

        tween.gameObject.SetActive(true);
        tween.onComplete.RemoveAllListeners();
        if (onComplete != null)
            tween.onComplete.AddListener(onComplete);
        tween.onComplete.AddListener(() => SetInvisibleTweenObject());
        tween.DORestart();
        PlaySound(audio_insertEffect);
    }

    public void PlayReturnObject(UnityEngine.Events.UnityAction onComplete)
    {
        DOTweenPath tween = null;
        if (_transactionType == TransactionType.Card)
        {
            tween = _cardTween;
        }
        else if (_transactionType == TransactionType.Passbook)
        {
            tween = _passbookTween;
        }

        if (tween == null)
            return;

        tween.gameObject.SetActive(true);
        tween.onComplete.RemoveAllListeners();
        tween.onRewind.RemoveAllListeners();

        if (onComplete != null)
            tween.onRewind.AddListener(onComplete);
        tween.onRewind.AddListener(() => 
        {
            SetInvisibleTweenObject();
            if (_transactionType == TransactionType.Card)
            {
                _cardObject.transform.position = _cardTween.transform.GetChild(0).transform.position;
                _cardObject.transform.rotation = _cardTween.transform.GetChild(0).transform.rotation;
                _cardObject.gameObject.SetActive(true);
            }
            else if (_transactionType == TransactionType.Passbook)
            {
                _passbookObject.transform.position = _passbookTween.transform.GetChild(0).transform.position;
                _passbookObject.transform.rotation = _passbookTween.transform.GetChild(0).transform.rotation;
                _passbookObject.gameObject.SetActive(true);
            }
        });

        tween.DOPlayBackwards();
        PlaySound(audio_insertEffect);

        // 영수증
        if (_issueReciept)
        {
            _recieptTween.gameObject.SetActive(true);
            _recieptTween.onComplete.RemoveAllListeners();
            if (onComplete != null)
                _recieptTween.onComplete.AddListener(onComplete);
            _recieptTween.onComplete.AddListener(() => 
            {
                _recieptTween.gameObject.SetActive(false);
                _recieptObject.transform.position = _recieptTween.transform.GetChild(0).transform.position;
                _recieptObject.transform.rotation = _recieptTween.transform.GetChild(0).transform.rotation;
                _recieptObject.gameObject.SetActive(true);
            });
            _recieptTween.DORestart();
            PlaySound(audio_reciept);
        }
    }

    public void PlayMoneyCover(bool forward)
    {
        if (forward)
            _moneyCoverTween.DORestart();
        else
            _moneyCoverTween.DOPlayBackwards();
    }

    public void SetStepResult(int step, int score)
    {
        if (score == 0)
        {
            UiGuide.SetResult(false);
        }
        else
        {
            UiGuide.SetResult(true);
        }

        // 이미 해당스텝 점수가 입력되었다면 변경안한다
        if (_scoreDic.ContainsKey(step))
        {
            return;
        }
        
        _scoreDic.Add(step, score);
    }

    public override void EndQuestion()
    {
        base.EndQuestion();

        SetInactiveObject();
        UiGuide.SetMessage(string.Format("결과 점수 : {0}점", GetScore()));
        _fsm.SetStateNone();
    }

    private int GetScore()
    {
        int score = 0;
        foreach(var item in _scoreDic)
        {
            score += item.Value;
        }

        return score;
    }

    public void PlayWarningSound()
    {
        _warningAudioSource = SoundManager.Instance.PlaySoundLoop(audio_warninig, transform.position);
    }

    public void StopWarnigSound()
    {
        if (_warningAudioSource != null)
            Destroy(_warningAudioSource);
    }
}

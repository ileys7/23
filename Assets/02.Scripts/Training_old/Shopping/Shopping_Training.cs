using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using UniRx;

public class Shopping_Training : TrainingBase
{
    public enum TrainingState
    {
        Start,
        Shopping,
        CheckOut
    }

    [System.Serializable]
    public struct PriceData
    {
        [HorizontalGroup, LabelText("최소"), LabelWidth(30), SuffixLabel("천원")]
        public int min;
        [HorizontalGroup, LabelText("최대"), LabelWidth(30), SuffixLabel("천원")]
        public int max;
    }

    [SerializeField, LabelText("난이도 설정")]
    private List<PriceData> _difficultyPriceList = new List<PriceData>();

    public Canvas suggestionCanvas;
    public Text suggestionText;
    public UI_MarketMove uiMarketMove;   
    public Transform checkOutTransform;
    public TrainingObjectBlockCollider checkOutCollider;
    public TrainingObjectBlockCollider floorCollider;
    public AudioClip audio_barcodeSound;
    public AudioClip audio_moveVoice;
    public AudioClip audio_bgm;
    public UI_CheckOut uiCheckOut;
    public Cashier cashier;

    private int _answerPrice;
    private int _curPrice;
    private List<TrainingObjectPrice> _checkOutList = new List<TrainingObjectPrice>();
    private ShoppingBasket _basketObject;

    //FSM
    private FSM<Shopping_Training> _fsm;

    public FSM<Shopping_Training> Fsm => _fsm;
    public int AnswerPrice => _answerPrice;
    public int CurPrice => _curPrice;
    public ShoppingBasket BasketObject => _basketObject;

    public static Shopping_Training GetInstance()
    {
        return Instance as Shopping_Training;
    }

    protected override void Awake()
    {
        base.Awake();

        _fsm = new FSM<Shopping_Training>(this);

        _fsm.AddState(TrainingState.Start, new Shopping_Start());
        _fsm.AddState(TrainingState.Shopping, new Shopping_Shopping());
        _fsm.AddState(TrainingState.CheckOut, new Shopping_CheckOut());

        _basketObject = FindObjectOfType<ShoppingBasket>(true);

        floorCollider.EventCollisionEnterTrainingObject += OnCollisionFloor;
        checkOutCollider.EventCollisionEnterTrainingObject += OnCollisionCheckOut;
    }

    private void Start()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
        {
            StartTraining();
        }).AddTo(this);

        suggestionCanvas.gameObject.SetActive(false);
        uiMarketMove.gameObject.SetActive(false);

        UpdateObjectPosition(PlayerController.transform);
        VisibleUI(false);
        ActiveBasketObject(false);

        // 모든상품 이벤트 추가
        TrainingObjectPrice[] objects = FindObjectsOfType<TrainingObjectPrice>();
        for (int i = 0; i < objects.Length; i++)
        {
            objects[i].EventEndGrab += OnEndGrabObject;
            objects[i].gameObject.layer = LayerMask.NameToLayer("TrainingObj_NoColl");
        }

        // BGM
        if (audio_bgm != null)
        {
            AudioSource bgmAudio = SoundManager.Instance.PlaySoundLoop(audio_bgm, PlayerController.transform.position);
            bgmAudio.transform.SetParent(PlayerController.transform);
        }
    }

    private void Update()
    {
        if (!IsProgressQuestion)
            return;

        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Easy)
        {
            int totalPrice = 0;
            for (int i = 0; i < _basketObject.ObjectList.Count; i++)
            {
                totalPrice += _basketObject.ObjectList[i].Price;
            }

            suggestionText.text = string.Format("<color=red>{0:N0}</color>원치 물건을 담아보세요. 현재{1:N0}원", _answerPrice, totalPrice);
        }
    }

    protected override void StartQuestion()
    {
        base.StartQuestion();
        _checkOutList.Clear();
        _answerPrice = 0;
        _curPrice = 0;

        TrainingDifficulty diff = TrainingManager_old.Instance.TrainingDifficulty;
        _answerPrice = Random.Range(_difficultyPriceList[(int)diff].min, _difficultyPriceList[(int)diff].max + 1) * 1000;

        suggestionText.text = string.Format("<color=red>{0:N0}</color>원치 물건을 담아보세요.", _answerPrice);

        Fsm.ChangeState(TrainingState.Start);
    }

    public void UpdateObjectPosition(Transform trans)
    {
        Vector3 position = trans.position + trans.forward * 1f;
        position.y = DefaultPlayerPosition.y + 0.7f;
        suggestionCanvas.transform.position = position;

        position = trans.position + trans.forward * 0.44f;
        position.y = DefaultPlayerPosition.y - 0.1f;
        uiMarketMove.transform.position = position;

        position = trans.position + trans.forward * 0.7f;
        position.y = DefaultPlayerPosition.y - 0.55f;
        _basketObject.transform.position = position;

        Vector3 dir = trans.position - suggestionCanvas.transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        euler.y += 180f;

        suggestionCanvas.transform.eulerAngles = euler;
        uiMarketMove.transform.eulerAngles = euler;
        _basketObject.transform.eulerAngles = new Vector3(0f, trans.eulerAngles.y, 0f);
    }

    public void VisibleUI(bool visible)
    {
        suggestionCanvas.gameObject.SetActive(visible);
        uiMarketMove.gameObject.SetActive(visible);
    }

    public void ActiveBasketObject(bool active)
    {
        _basketObject.gameObject.SetActive(active);
    }

    public void MoveCheckOut()
    {
        MovePosition(checkOutTransform, true);
        UpdateObjectPosition(checkOutTransform);

        // 가이드 UI위치
        SetUIToLookAt(UiGuide.transform, checkOutTransform, new Vector3(-0.2f, 0.4f, 1f));
        UiGuide.SetMessage("모든 물건을 계산대에 올려 주세요.");
        UiGuide.Open();
    }

    private void OnEndGrabObject(TrainingObject obj)
    {
        if (_checkOutList.Contains(obj as TrainingObjectPrice))
            return;

        obj.SetUseGravity(true);
        obj.gameObject.layer = LayerMask.NameToLayer("TrainingObj");
    }

    private void OnCollisionFloor(TrainingObject obj)
    {
        if (obj == null)
            return;

        if ((TrainingState)Fsm.CusStateID == TrainingState.Shopping)
        {
            obj.ResetTransform();
            obj.SetUseGravity(false);
            obj.gameObject.layer = LayerMask.NameToLayer("TrainingObj_NoColl");
        }
        else if ((TrainingState)Fsm.CusStateID == TrainingState.CheckOut)
        {
            obj.transform.position = _basketObject.transform.position + new Vector3(0f, 0.5f, 0f);
            obj.ResetVelocity();
        }
    }

    private void OnCollisionCheckOut(TrainingObject obj)
    {
        TrainingObjectPrice priceObj = obj as TrainingObjectPrice;
        if (priceObj == null)
        {
            Debug.LogError("TrainingObjectPrice가 아닙니다.");
            return;
        }

        // 계산시작
        if (!_checkOutList.Contains(priceObj))
        {
            cashier.SetCalc();

            PlaySound(audio_barcodeSound, priceObj.transform.position);
            _curPrice += priceObj.Price;
            _checkOutList.Add(priceObj);
            uiCheckOut.SetObjectPrice(priceObj.Name, priceObj.Price);

            if (BasketObject.ObjectList.Count == 0)
            {
                Observable.Timer(System.TimeSpan.FromSeconds(2f)).Subscribe(_ =>
                {
                    ExcuteTrainingResult();
                }).AddTo(this);
            }
        }

        Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            priceObj.ResetTransform();
            priceObj.SetUseGravity(false);
        }).AddTo(this);
    }

    public void ExcuteTrainingResult()
    {
        cashier.SetBye();

        int score = 0;
        int offsetTen = _answerPrice / 10;

        if (_answerPrice == _curPrice)
        {
            score = 10;
        }
        else if (_answerPrice + offsetTen >= _curPrice && _answerPrice - offsetTen <= _curPrice)
        {
            score = 8;
        }
        else if (_answerPrice + offsetTen * 2 >= _curPrice && _answerPrice - offsetTen * 2<= _curPrice)
        {
            score = 6;
        }
        else if (_answerPrice + offsetTen * 3 >= _curPrice && _answerPrice - offsetTen * 3 <= _curPrice)
        {
            score = 4;
        }
        else if (_answerPrice + offsetTen * 4 >= _curPrice && _answerPrice - offsetTen * 4 <= _curPrice)
        {
            score = 2;
        }
        else
        {
            score = 0;
        }

        UiGuide.SetMessage(string.Format("최종점수 : {0}점", score));
        EndQuestion();
    }
}

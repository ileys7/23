using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UniRx;
using DG.Tweening;
using Sirenix.OdinInspector;

public class MealPreparation_Training : TrainingBase
{
    public enum TrainingState
    {
        Start,
        ContainIngredients,
    }

    public enum CookingType
    {
        [InspectorName("굽기")]
        Bake,
        [InspectorName("샐러드")]
        Salad,
        [InspectorName("끓이기")]
        Boil
    }

    public enum CookwareType
    {
        [InspectorName("프라이팬")]
        FryingPan,
        [InspectorName("보울")]
        Bowl,
        [InspectorName("냄비")]
        Pot
    }

    public enum IngredientType
    {
        [Description("감자")]
        [InspectorName("감자")]
        Potato,
        [Description("마늘")]
        [InspectorName("마늘")]
        Garlic,
        [Description("당근")]
        [InspectorName("당근")]
        Carrot,
        [Description("고추")]
        [InspectorName("고추")]
        Pepper,
        [Description("양파")]
        [InspectorName("양파")]
        Onion,
        [Description("두부")]
        [InspectorName("두부")]
        Tofu,
        [Description("소고기")]
        [InspectorName("소고기")]
        Beef,
        [Description("돼지고기")]
        [InspectorName("돼지고기")]
        Pork,
        [Description("닭고기")]
        [InspectorName("닭고기")]
        Chicken,
        [Description("계란")]
        [InspectorName("계란")]
        Egg,
        [Description("소시지")]
        [InspectorName("소시지")]
        Sausage,
        [Description("된장")]
        [InspectorName("된장")]
        Miso,
        [Description("고추장")]
        [InspectorName("고추장")]
        Kochujang,
        [Description("소금")]
        [InspectorName("소금")]
        Salt,
        [Description("간장")]
        [InspectorName("간장")]
        SoySauce,
        [Description("물")]
        [InspectorName("물")]
        Water,
        [Description("식용유")]
        [InspectorName("식용유")]
        CookingOil,
        [Description("참기름")]
        [InspectorName("참기름")]
        SesameOil,
    }

    [System.Serializable]
    public struct Ingredient
    {
        [SerializeField]
        private IngredientType _type;
        [SerializeField]
        private TrainingObject _trainingObject;

        public IngredientType Type => _type;
        public TrainingObject TrainingObject => _trainingObject;
    }
    
    [System.Serializable]
    public struct Receipe
    {
        [SerializeField]
        private string _receipeName;
        [SerializeField]
        private CookingType _cookingType;
        [SerializeField]
        private IngredientType[] _ingredients;

        public string ReceipeName => _receipeName;
        public CookingType CookingType => _cookingType;
        public IngredientType[] Ingredients => _ingredients;
    }

    [SerializeField]
    private FinancialTrigger _fryingPanTrigger;
    [SerializeField]
    private FinancialTrigger _bowlTrigger;
    [SerializeField]
    private FinancialTrigger _potTrigger;

    [SerializeField]
    private GrabTrigger _refrigeratorDoor;
    [SerializeField]
    private DOTweenAnimation _refrigeratorDoorTween;

    [SerializeField]
    private AudioClip _audio_DoorOpenVoice;
    [SerializeField]
    private AudioClip _audio_refrigeratorDoor;
    [SerializeField]
    private AudioClip _audio_bake;
    [SerializeField]
    private AudioClip _audio_salad;
    [SerializeField]
    private AudioClip _audio_boil;

    [SerializeField]
    [ListDrawerSettings(NumberOfItemsPerPage = 3)]
    private List<Ingredient> _ingredientList = new List<Ingredient>();
    [SerializeField]
    [ListDrawerSettings(NumberOfItemsPerPage = 1)]
    private List<Receipe> _receipePropertyList = new List<Receipe>();

    private Receipe _questionReceipe;
    private CookwareType _questionCookwearType;
    private List<Ingredient> _questionIngredientList = new List<Ingredient>();

    private AudioSource _cookingAudioSource;

    //FSM
    private FSM<MealPreparation_Training> _fsm;

    private Dictionary<int, int> _scoreDic = new Dictionary<int, int>();    // Step, Score;

    public FSM<MealPreparation_Training> Fsm => _fsm;

    public FinancialTrigger FryingPanTrigger => _fryingPanTrigger;
    public FinancialTrigger BowlTrigger => _bowlTrigger;
    public FinancialTrigger PotTrigger => _potTrigger;
    public GrabTrigger RefrigeratorDoor => _refrigeratorDoor;


    public CookwareType QuestionCookwearType => _questionCookwearType;
    public List<Ingredient> QuestionIngredientList => _questionIngredientList;

    protected override void Awake()
    {
        base.Awake();

        _fsm = new FSM<MealPreparation_Training>(this);

        _fsm.AddState(TrainingState.Start, new MealPreparation_Start());
        _fsm.AddState(TrainingState.ContainIngredients, new MealPreparation_ContainIngredients());
        //Debug.Log(Util.GetEnumDescription(IngredientType.SesameOil));
        //Debug.Log(System.Enum.Format(typeof(IngredientType), IngredientType.SesameOil, "재료이름 : {0}"));
    }

    private void Start()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
        {
            StartTraining();
        }).AddTo(this);
    }

    private void Update()
    {
        _fsm.Update();
    }

    //private void OnGUI()
    //{
    //    if (GUILayout.Button("재시작"))
    //    {
    //        StartTraining();
    //    }
    //}

    public override void StartTraining()
    {
        StopCookingSound();
        SetInactiveObject();
        _refrigeratorDoor.Collider.enabled = true;
        _refrigeratorDoorTween.DORewind();
        _refrigeratorDoor.ResetTransform();

        base.StartTraining();
    }

    protected override void StartQuestion()
    {
        base.StartQuestion();

        _scoreDic.Clear();

        SetIngredientObjectCollider(false);

        _refrigeratorDoor.EventBeginGrab -= OperateRefrigeratorDoor;
        _refrigeratorDoor.EventBeginGrab += OperateRefrigeratorDoor;

        // 문제 설정
        Receipe tempReceipe = Util.GetRandomListItem<Receipe>(_receipePropertyList);
        _questionReceipe = tempReceipe;
        SetRandomIngredient(tempReceipe, TrainingManager_old.Instance.TrainingDifficulty);
        switch (_questionReceipe.CookingType)
        {
            case CookingType.Bake:
                _questionCookwearType = CookwareType.FryingPan;
                break;
            case CookingType.Salad:
                _questionCookwearType = CookwareType.Bowl;
                break;
            case CookingType.Boil:
                _questionCookwearType = CookwareType.Pot;
                break;
        }

        // 사용 오브젝트 켜고 끄기
        FryingPanTrigger.transform.parent.gameObject.SetActive(false);
        BowlTrigger.transform.parent.gameObject.SetActive(false);
        PotTrigger.transform.parent.gameObject.SetActive(false);

        switch (_questionCookwearType)
        {
            case CookwareType.FryingPan:
                FryingPanTrigger.transform.parent.gameObject.SetActive(true);
                break;
            case CookwareType.Bowl:
                BowlTrigger.transform.parent.gameObject.SetActive(true);
                break;
            case CookwareType.Pot:
                PotTrigger.transform.parent.gameObject.SetActive(true);
                break;
        }

        _fsm.ChangeState(TrainingState.Start);

        SetQuestionMessage();
    }

    public override void EndTraining()
    {
        base.EndTraining();
        StopCookingSound();
    }

    public void SetQuestionMessage()
    {
        string message = string.Empty;
        System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
        for (int i = 0; i < _questionIngredientList.Count; i++)
        {
            stringBuilder.AppendFormat("<color=red>[{0}]</color>", Util.GetEnumDescription(_questionIngredientList[i].Type));
        }
        stringBuilder.AppendFormat("을(를) 이용해 {0}을(를) 만들어 보세요.", _questionReceipe.ReceipeName);
        message = stringBuilder.ToString();

        UiGuide.Open(_questionReceipe.ReceipeName, message);
    }

    private void SetInactiveObject()
    {
        for (int i = 0; i < _ingredientList.Count; i++)
        {
            _ingredientList[i].TrainingObject.ResetTransform();
            _ingredientList[i].TrainingObject.gameObject.SetActive(true);

            _ingredientList[i].TrainingObject.EventEndGrab -= OnEndGrab;
            _ingredientList[i].TrainingObject.EventEndGrab += OnEndGrab;
        }
    }

    public void SetIngredientObjectCollider(bool enabled)
    {
        for (int i = 0; i < _ingredientList.Count; i++)
        {
            _ingredientList[i].TrainingObject.Collider.enabled = enabled;
        }
    }

    private void OnEndGrab(TrainingObject trainingObject)
    {
        Rigidbody rigidbody = trainingObject.GetComponent<Rigidbody>();
        rigidbody.isKinematic = false;

        Observable.Timer(System.TimeSpan.FromSeconds(2f)).Subscribe(_ =>
        {
            ResetTrainingObject(trainingObject);
        }).AddTo(this);
    }

    private void ResetTrainingObject(TrainingObject trainingObject)
    {
        Rigidbody rigidbody = trainingObject.GetComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        trainingObject.ResetTransform();
    }

    private void SetRandomIngredient(Receipe receipe, TrainingDifficulty difficulty)
    {
        _questionIngredientList.Clear();

        int range = 0;
        switch (difficulty)
        {
            case TrainingDifficulty.Easy:
                range = 2;
                break;
            case TrainingDifficulty.Normal:
                range = 3;
                break;
            case TrainingDifficulty.Hard:
                range = 4;
                break;
        }

        List<IngredientType> randomTypes = new List<IngredientType>();

        for (int i = 0; i < range;)
        {
            int index = Random.Range(0, receipe.Ingredients.Length);
            if (randomTypes.Contains(receipe.Ingredients[index]))
                continue;

            randomTypes.Add(receipe.Ingredients[index]);

            Ingredient ingredient = new Ingredient();
            ingredient = _ingredientList.Find(rhs => rhs.Type == randomTypes[i]);
            _questionIngredientList.Add(ingredient);

            i++;
        }
    }

    public TrainingResult CheckTriggerIngredientObject(FinancialTrigger trigger, TrainingObject trainingObject)
    {
        if (_questionCookwearType == CookwareType.FryingPan && trigger != _fryingPanTrigger)
            return TrainingResult.Fail;
        if (_questionCookwearType == CookwareType.Bowl && trigger != _bowlTrigger)
            return TrainingResult.Fail;
        if (_questionCookwearType == CookwareType.Pot && trigger != _potTrigger)
            return TrainingResult.Fail;

        Ingredient ingredient = _questionIngredientList.Find(rhs => rhs.TrainingObject == trainingObject);

        if (ingredient.TrainingObject == null)
            return TrainingResult.Fail;
        else
        {
            _questionIngredientList.Remove(ingredient);
            return TrainingResult.Success;
        }
    }

    private void OperateRefrigeratorDoor(TrainingObject trigger)
    {
        Vector3 grabPosition = trigger.transform.position;
        SerialDisposable disposable = new SerialDisposable();
        disposable.Disposable = trigger.ObserveEveryValueChanged(x => x.transform.position)
            .Subscribe(position =>
            {
                float distance = Vector3.Distance(grabPosition, position);
                Debug.Log(distance);
                if (distance >= 0.05f)
                {
                    _refrigeratorDoor.Collider.enabled = false;
                    _refrigeratorDoorTween.DOPlay();
                    PlaySound(_audio_refrigeratorDoor);
                    SetIngredientObjectCollider(true);
                    disposable.Dispose();
                }
            }).AddTo(trigger);
        trigger.EventBeginGrab -= OperateRefrigeratorDoor;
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

    public void PlayCookingSound()
    {
        if (_cookingAudioSource != null)
            return;

        switch (_questionReceipe.CookingType)
        {
            case CookingType.Bake:
                _cookingAudioSource = SoundManager.Instance.PlaySoundLoop(_audio_bake, transform.position);
                break;
            case CookingType.Salad:
                _cookingAudioSource = SoundManager.Instance.PlaySoundLoop(_audio_salad, transform.position);
                break;
            case CookingType.Boil:
                _cookingAudioSource = SoundManager.Instance.PlaySoundLoop(_audio_boil, transform.position);
                break;
        }
    }

    public void PlayDoorOpenVoice()
    {
        PlaySound(_audio_DoorOpenVoice);
    }

    public void StopCookingSound()
    {
        if (_cookingAudioSource != null)
            Destroy(_cookingAudioSource);
    }

    public override void EndQuestion()
    {
        base.EndQuestion();

        UiGuide.SetMessage(string.Format("결과 점수 : {0}점", GetScore()));
        _fsm.SetStateNone();
    }

    public int GetIngredientScore()
    {
        int score = 0;
        switch (TrainingManager_old.Instance.TrainingDifficulty)
        {
            case TrainingDifficulty.Easy:
                score = 5;
                break;
            case TrainingDifficulty.Normal:
                if (_questionIngredientList.Count > 1)
                    score = 3;
                else
                    score = 4;
                break;
            case TrainingDifficulty.Hard:
                if (_questionIngredientList.Count > 2)
                    score = 2;
                else
                    score = 3;
                break;
        }
        return score;
    }

    private int GetScore()
    {
        int score = 0;
        foreach (var item in _scoreDic)
        {
            score += item.Value;
        }

        return score;
    }
}

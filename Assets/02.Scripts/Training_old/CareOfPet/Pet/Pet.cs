using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UniRx;

public class Pet : MonoBehaviour
{
    public struct PetStatePriority
    {
        public EState state;
        public int priority;
    }

    public enum EMoveState
    {
        None,
        Body,
        Mouth
    }

    public enum EState
    {
        Idle,
        Roaming,
        Eat,
        Ball,
        Rattle,
        Gum,
        Interaction
    }

    public enum EAnimState
    {
        Idle,
        Walk,
        Run,
        Eat,
        Stretching,
        Tail,
        Bark1,
        Bark2,
        Bite,
        BiteRun,
        Put,
        Sit,
        SitIdle,
        Crawl,
        CrawlBite,
        StandUp,
        Shake,
        FootL,
        FootR,
    }

    public enum EMoveType
    {
        Walk,
        Run,
        BiteRun,
    }

    public Transform mouthTrans;
    public AudioClip audio_bark;
    public AudioClip audio_eat;
    public AudioClip audio_eatGum;
    public AudioClip audio_moveToBall;
    public ObjectTrigger _headTrigger;
    public ObjectTrigger _mouthTrigger;
    public ObjectTrigger _leftLegTrigger;
    public ObjectTrigger _rightLegTrigger;

    // 설정
    public float walkSpeed;
    public float runSpeed;
    public float eatDistance;

    private EState _curState;
    private Animator _animator;
    private Rigidbody _rigidbody;
    private FSM<Pet> _fsm;
    private TrainingObject _biteObject;
    private SerialDisposable _moveDisposable = new SerialDisposable();
    private FeedItem _targetFeed;
    private string _curAnimStateName;

    private bool _interactionHead;
    private bool _interactionMouth;
    private bool _interactionLeftLeg;
    private bool _interactionRightLeg;

    private NavMeshAgent _navMeshAgent;
    private EMoveState _moveState;
    private Vector3 _moveTarget;
    private System.Action<bool> _delegateMoveEnd;

    private PetObject _ballPetObj;

    public FSM<Pet> Fsm => _fsm;
    public new Rigidbody rigidbody => _rigidbody;
    public NavMeshAgent navMeshAgent => _navMeshAgent;
    public bool InteractionHead => _interactionHead;
    public bool InteractionMouth => _interactionMouth;
    public bool InteractionLeftLeg => _interactionLeftLeg;
    public bool InteractionRightLeg => _interactionRightLeg;

    public FeedItem TargetFeed
    {
        get => _targetFeed;
        set => _targetFeed = value;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _ballPetObj = CareOfPet_Training.GetInstance().Ball.GetComponent<PetObject>();

        _fsm = new FSM<Pet>(this);
        _fsm.AddState(EState.Idle, new Pet_Idle(), true);
        _fsm.AddState(EState.Roaming, new Pet_Roaming());
        _fsm.AddState(EState.Eat, new Pet_Eat());
        _fsm.AddState(EState.Ball, new Pet_Ball(), true);
        _fsm.AddState(EState.Rattle, new Pet_Rattle());
        _fsm.AddState(EState.Gum, new Pet_Gum());
        _fsm.AddState(EState.Interaction, new Pet_Interaction());

        _headTrigger.EventTriggerEnter += OnInteractionEnter;
        _headTrigger.EventTriggerExit += OnInteractionExit;
        _mouthTrigger.EventTriggerEnter += OnInteractionEnter;
        _mouthTrigger.EventTriggerExit += OnInteractionExit;
        _leftLegTrigger.EventTriggerEnter += OnInteractionEnter;
        _leftLegTrigger.EventTriggerExit += OnInteractionExit;
        _rightLegTrigger.EventTriggerEnter += OnInteractionEnter;
        _rightLegTrigger.EventTriggerExit += OnInteractionExit;
}

    private void Start()
    {
        ChangeState(EState.Idle);
    }

    private void Update()
    {
        _fsm.Update();

        if (_moveState == EMoveState.Body)
        {
            if (IsEndMoveCheck())
            {
                _delegateMoveEnd?.Invoke(true);
                _moveState = EMoveState.None;
            }
        }
        else if (_moveState == EMoveState.Mouth)
        {
            if (IsEndMoveCheck())
            {
                // 회전체크
                Vector3 dir = _moveTarget - transform.position;
                Vector3 rotateDir = Vector3.RotateTowards(transform.forward, dir, Time.deltaTime * 6f, 0f);
                rotateDir.y = 0;
                Quaternion rot = Quaternion.LookRotation(rotateDir);

                if (Quaternion.Angle(transform.rotation, rot) <= 0.1f)
                {
                    _delegateMoveEnd?.Invoke(true);
                    _moveState = EMoveState.None;
                }
                else
                {
                    transform.rotation = rot;
                }
            }
        }

        //Debug.Log("V " + _navMeshAgent.velocity+ " On " + _navMeshAgent.isOnNavMesh);
    }

    private void FixedUpdate()
    {
        _fsm.FixedUpdate();
    }

    private void OnDrawGizmos()
    {
        if (_fsm != null)
            _fsm.OnDrawGizmos();
    }

    public void ChangeState(EState state)
    {
        _fsm.ChangeState(state);
    }

    public void ChangeRandomState()
    {
        List<PetStatePriority> list = GetNextAbleState();
        int priorityTotal = 0;
        EState state = EState.Idle;
        for (int i = 0; i < list.Count; i++)
        {
            priorityTotal += list[i].priority;
        }

        int rnd = Random.Range(0, priorityTotal);
        int _curPrioity = 0;
        for (int i = 0; i < list.Count; i++)
        {
            _curPrioity += list[i].priority;
            if (rnd < _curPrioity)
            {
                state = list[i].state;
                break;
            }
        }

        ChangeState(state);
    }

    public void ChangeAnimation(EAnimState state)
    {
        switch (state)
        {
            case EAnimState.Idle:
                ChangeAnimation("Idle");
                break;
            case EAnimState.Walk:
                ChangeAnimation("Walk");
                break;
            case EAnimState.Run:
                ChangeAnimation("Run");
                break;
            case EAnimState.Eat:
                ChangeAnimation("Eat");
                break;
            case EAnimState.Stretching:
                ChangeAnimation("Stretching");
                break;
            case EAnimState.Tail:
                ChangeAnimation("Tail");
                break;
            case EAnimState.Bark1:
                ChangeAnimation("Bark");
                break;
            case EAnimState.Bark2:
                ChangeAnimation("Bark02");
                break;
            case EAnimState.Bite:
                ChangeAnimation("Bite");
                break;
            case EAnimState.BiteRun:
                ChangeAnimation("Bite_Run");
                break;
            case EAnimState.Put:
                ChangeAnimation("Bite_Put");
                break;
            case EAnimState.Sit:
                ChangeAnimation("Sit");
                break;
            case EAnimState.SitIdle:
                ChangeAnimation("Sit_Idle");
                break;
            case EAnimState.Crawl:
                ChangeAnimation("Crawl");
                break;
            case EAnimState.CrawlBite:
                ChangeAnimation("Crawl_Bite");
                break;
            case EAnimState.StandUp:
                ChangeAnimation("StandUp");
                break;
            case EAnimState.Shake:
                ChangeAnimation("Shake");
                break;
            case EAnimState.FootL:
                ChangeAnimation("Foot_L");
                break;
            case EAnimState.FootR:
                ChangeAnimation("Foot_R");
                break;
        }
    }
    private void ChangeAnimation(string animName)
    {
        _curAnimStateName = animName;
        _animator.CrossFade(animName, 0.2f, 0);
    }

    public bool IsEndAnimation()
    {
        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName(_curAnimStateName) && !_animator.IsInTransition(0))
        {
            if (stateInfo.normalizedTime >= 1f)
                return true;
        }

        return false;
    }

    public void LookTarget(Vector3 pos)
    {
        Vector3 dir = pos - transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        euler.z = 0f;

        rigidbody.rotation = Quaternion.Euler(euler);
    }

    public void LookPlayer()
    {
        LookTarget(CareOfPet_Training.Instance.PlayerController.transform.position);
    }

    public bool MoveToPosition(EMoveState state, Vector3 position, float speed, System.Action<bool> OnMoveEnd)
    {
        if (state == EMoveState.None)
            return false;

        _navMeshAgent.isStopped = false;
        _moveState = state;
        _moveTarget = position; // 원래위치 저장

        if (state == EMoveState.Mouth)
        {
            // 입위치 까지로 계산
            position = position + (transform.position - position).normalized * 0.3f;
        }

        _navMeshAgent.speed = speed;
        _delegateMoveEnd = OnMoveEnd;
        return _navMeshAgent.SetDestination(position);
    }

    public void MoveStop()
    {
        _navMeshAgent.isStopped = true;
    }

    public bool IsClosedTarget(Vector3 target, float distance)
    {
        if (Vector3.Distance(target, transform.position) < distance)
            return true;

        return false;
    }

    public void SetBiteObject(TrainingObject obj)
    {
        _biteObject = obj;

        //Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ => SnapBiteObject()).AddTo(this);
    }

    public void BiteTargetObject()
    {
        if (_biteObject == null)
            return;

        _biteObject.SetKinematic(true);
        _biteObject.transform.SetParent(mouthTrans);
        _biteObject.transform.localPosition = Vector3.zero;
        _biteObject.rigidbody.detectCollisions = false;
    }

    public void PutBiteObject()
    {
        if (_biteObject == null)
            return;

        _biteObject.ResetDefaultKinematic();
        _biteObject.ResetTransform();
        _biteObject.rigidbody.detectCollisions = true;

        _biteObject = null;
    }

    public bool RaycastFront(out RaycastHit hitInfo)
    {
        return Physics.Raycast(transform.position + new Vector3(0f, 0.1f, 0f), transform.forward, out hitInfo, 0.2f, LayerMask.GetMask("Default"));
    }

    public void FindTargetFeedItem()
    {
        FeedItem[] items = FindObjectsOfType<FeedItem>();

        _targetFeed = null;
        float minDistance = float.MaxValue;
        for (int i = 0; i < items.Length; i++)
        {
            float distance = (items[i].transform.position - transform.position).sqrMagnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
                _targetFeed = items[i];
            }
        }
    }

    public void EatTargetFeed()
    {
        if (TargetFeed == null)
            return;

        PlaySound(audio_eat);

        Destroy(TargetFeed.gameObject);
        TargetFeed = null;
    }

    public bool SetResponseObject()
    {
        RattleObject rattle = CareOfPet_Training.GetInstance().Rattle.GetComponent<RattleObject>();
        if (rattle.IsShaked)
        {
            ChangeState(EState.Rattle);
            return true;
        }

        if (CareOfPet_Training.GetInstance().Ball.isGrabbed && !_ballPetObj.IsInsideBasket)
        {
            ChangeState(EState.Ball);
            return true;
        }

        return false;
    }

    public bool SetInteraction()
    {
        if (_interactionHead || _interactionMouth || _interactionLeftLeg || _interactionRightLeg)
        {
            ChangeState(EState.Interaction);
            return true;
        }
        return false;
    }

    public void ResetInteraction()
    {
        _interactionHead = false;
        _interactionMouth = false;
        _interactionLeftLeg = false;
        _interactionRightLeg = false;
    }

    public void PlaySound(AudioClip audio)
    {
        if (audio == null)
            return;

        AudioSource.PlayClipAtPoint(audio, mouthTrans.position);
    }

    public void PlayBarkSound()
    {
        PlaySound(audio_bark);
    }

    private bool IsEndMoveCheck()
    {
        if (!_navMeshAgent.pathPending && _navMeshAgent.remainingDistance <= _navMeshAgent.stoppingDistance)
            return true;

        return false;
    }

    /// <summary>
    /// 다음행동 가능한 스테이트 찾기
    /// </summary>
    /// <returns></returns>
    private List<PetStatePriority> GetNextAbleState()
    {
        List<PetStatePriority> stateList = new List<PetStatePriority>();
        // 기본
        PetStatePriority statePriority = new PetStatePriority();
        statePriority.state = EState.Idle;
        statePriority.priority = 4;
        stateList.Add(statePriority);
        // 돌아다니기
        statePriority.state = EState.Roaming;
        statePriority.priority = 1;
        stateList.Add(statePriority);
        // 밥먹기
        FindTargetFeedItem();
        if (TargetFeed != null)
        {
            statePriority.state = EState.Eat;
            statePriority.priority = 3;
            stateList.Add(statePriority);
        }
        // 공던지기
        if (!_ballPetObj.IsInsideBasket)
        {
            statePriority.state = EState.Ball;
            statePriority.priority = 6;
            stateList.Add(statePriority);
        }
        // 딸랑이
        if (CareOfPet_Training.GetInstance().Rattle.isGrabbed)
        {
            statePriority.state = EState.Rattle;
            statePriority.priority = 10;
            stateList.Add(statePriority);
        }
        // 개껌
        PetObject gum = CareOfPet_Training.GetInstance().Gum.GetComponent<PetObject>();
        if (!gum.IsInsideBasket && !CareOfPet_Training.GetInstance().Gum.isGrabbed)
        {
            statePriority.state = EState.Gum;
            statePriority.priority = 3;
            stateList.Add(statePriority);
        }

        return stateList;
    }

    private void OnInteractionEnter(ObjectTrigger trigger, Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Hand") && other.gameObject.layer != LayerMask.NameToLayer("Finger"))
            return;

        if (trigger == _headTrigger)
            _interactionHead = true;
        else if (trigger == _mouthTrigger)
            _interactionMouth = true;
        else if (trigger == _leftLegTrigger)
            _interactionLeftLeg = true;
        else if (trigger == _rightLegTrigger)
            _interactionRightLeg = true;
    }

    private void OnInteractionExit(ObjectTrigger trigger, Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Hand") && other.gameObject.layer != LayerMask.NameToLayer("Finger"))
            return;

        if (trigger == _headTrigger)
            _interactionHead = false;
        else if (trigger == _mouthTrigger)
            _interactionMouth = false;
        else if (trigger == _leftLegTrigger)
            _interactionLeftLeg = false;
        else if (trigger == _rightLegTrigger)
            _interactionRightLeg = false;
    }
}

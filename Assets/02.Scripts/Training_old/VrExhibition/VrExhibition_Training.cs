using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UniRx;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VrExhibition_Training : TrainingBase
{
    // 심장상태
    public enum EHeartState
    {
        Normal,
        Medium,
        Fast
    }

    public AudioClip audio_bgm;     // 배경음악
    public float maxPickUpTime;     // 총줍는시간 (심장상태달라지는 시간)
    public float maxGameTime;       // 총게임시간
    //[ColorUsageAttribute(true, true, 0f, 8f, 0.125f, 3f)]
    public Color[] stateColor = new Color[3];   // 심장상태에 따른 포스트프로세싱 컬러
    public int[] stateCount = new int[3];       // 다음상태로 가기위한 줍는 카운트
    public ShoppingBasket basketObject;         // 바구니 오브젝트
    public ExhibitionHeart heart;               // 심장 오브젝트
    public UI_VrExhibitionMove uiMove;          // 이동 UI
    public TrainingObjectBlockCollider floorCollider;   // 바닥 컬라이더

    private bool _play;                         // 게임 진행중인가
    private EHeartState _heartState;            // 심장 상태
    private float _curPickUpTime;               // 현재 진행된 줍는시간
    private float _curGameTime;                 // 현재 진행된 게임시간
    private int _pickUpCount;                   // 주운 횟수

    public float RemainTime => maxGameTime - _curGameTime;  // 남은시간

    public static VrExhibition_Training GetInstance()
    {
        return Instance as VrExhibition_Training;
    }


    private void Start()
    {
        // 모든상품 이벤트 추가
        TrainingObjectPrice[] objects = FindObjectsOfType<TrainingObjectPrice>();
        for (int i = 0; i < objects.Length; i++)
        {
            objects[i].EventEndGrab += OnEndGrabObject;
            objects[i].gameObject.layer = LayerMask.NameToLayer("TrainingObj_NoColl");
        }

        // BGM 출력
        if (audio_bgm != null)
        {
            AudioSource bgmAudio = SoundManager.Instance.PlaySoundLoop(audio_bgm, PlayerController.transform.position);
            bgmAudio.transform.SetParent(PlayerController.transform);
        }

        // 시작 설정
        _heartState = EHeartState.Normal;
        _play = true;

        // 이벤트 연결
        floorCollider.EventCollisionEnterTrainingObject += OnCollisionFloor;
        basketObject.trainingObjectTrigger.EventTriggerEnter += OnObjectTriggerEnter;
    }

    private void Update()
    {
        if (!_play)
            return;

        _curPickUpTime += Time.deltaTime;
        if (_curPickUpTime >= maxPickUpTime)
        {
            _curPickUpTime = 0f;
            ChangeStatDown();
        }

        _curGameTime += Time.deltaTime;
        if (_curGameTime >= maxGameTime)
        {
            TrainingManager_old.Instance.RestartScene();
        }
    }

    /// <summary>
    /// 필요요소들의 위치를 함께 이동시킨다
    /// </summary>
    /// <param name="trans"></param>
    public void UpdateObjectPosition(Transform trans)
    {
        Vector3 position = trans.position + trans.forward * 1f;
        position.y = DefaultPlayerPosition.y + 0.7f;

        position = trans.position + trans.forward * 0.44f;
        position.y = DefaultPlayerPosition.y - 0.1f;
        uiMove.transform.position = position;

        position = trans.position + trans.forward * 0.7f;
        position.y = DefaultPlayerPosition.y - 0.55f;
        basketObject.transform.position = position;

        Vector3 dir = trans.position - basketObject.transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        euler.y += 180f;

        uiMove.transform.eulerAngles = euler;
        basketObject.transform.eulerAngles = new Vector3(0f, trans.eulerAngles.y, 0f);
    }

    /// <summary>
    /// 심장단계 한단계위로
    /// </summary>
    private void ChangeStateUp()
    {
        Debug.Log("UP");
        _pickUpCount = 0;

        if (_heartState == EHeartState.Normal)
            return;

        _heartState--;
        SetColor();
        heart.SetState(_heartState);
    }

    /// <summary>
    /// 심장단계 한단계아래로
    /// </summary>
    private void ChangeStatDown()
    {
        Debug.Log("DOWN");
        _pickUpCount = 0;

        if (_heartState == EHeartState.Fast)
            return;

        _heartState++;
        SetColor();
        heart.SetState(_heartState);
    }

    /// <summary>
    /// 포스트프로세싱 컬러 변경
    /// </summary>
    private void SetColor()
    {
        ColorAdjustments colorAdjustments;
        if (FindObjectOfType<Volume>().profile.TryGet<ColorAdjustments>(out colorAdjustments))
        {
            colorAdjustments.colorFilter.value = stateColor[(int)_heartState];
        }
    }

    /// <summary>
    /// 바구니에 오브젝트가 들어갔을시
    /// </summary>
    /// <param name="obj"></param>
    private void OnObjectTriggerEnter(TrainingObject obj)
    {
        // 1초후 수행
        Observable.Timer(System.TimeSpan.FromSeconds(1f))
            .Subscribe(_ =>
            {
                obj.ResetTransform();
                obj.SetUseGravity(false);
                obj.gameObject.layer = LayerMask.NameToLayer("TrainingObj_NoColl");
            })
            .AddTo(this);

        _curPickUpTime = 0f;
        _pickUpCount++;

        Debug.Log("PickUpCount " + _pickUpCount);

        if (_heartState != EHeartState.Normal)
        {
            if (_pickUpCount >= stateCount[(int)_heartState - 1])
            {
                ChangeStateUp();
            }
        }
    }

    /// <summary>
    /// 물건 잡고 놓았을때
    /// </summary>
    /// <param name="obj"></param>
    private void OnEndGrabObject(TrainingObject obj)
    {
        obj.SetUseGravity(true);
        obj.gameObject.layer = LayerMask.NameToLayer("TrainingObj");
    }

    /// <summary>
    /// 바닥 컬라이더에 물건 충돌시
    /// </summary>
    /// <param name="obj"></param>
    private void OnCollisionFloor(TrainingObject obj)
    {
        if (obj == null)
            return;

        obj.ResetTransform();
        obj.SetUseGravity(false);
        obj.gameObject.layer = LayerMask.NameToLayer("TrainingObj_NoColl");
    }
}

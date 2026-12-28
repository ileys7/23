using System.Collections;
using UnityEngine;
using UniRx;
using Sirenix.OdinInspector;
public abstract class TrainingBase : ObjectSingleton<TrainingBase>
{
    public const float HEIGHT_SETTING_OFFSET = 0.05f;

    [SerializeField, BoxGroup("Base Data")]
    private string _trainingName;
    [SerializeField, BoxGroup("Base Data")]
    private string _trainingMessage;
    [SerializeField, BoxGroup("Base Data")]
    private int _trainingCount;
    [SerializeField, BoxGroup("Base Data")]
    private AudioClip _trainingVoice;

    private OVRPlayerController _playerController;
    private OVRCameraRig _cameraRig;
    private UI_Guide _uiGuide;
    private UI_Popup _uiPopup;
    private int _curTrainingCount;
    private bool _progressQuestion;
    private Vector3 _defaultPlayerPosition;
    private Vector3 _curPosition;
    private Quaternion _curRotation;
    private float _offsetHeight;

    private AudioClip _endVoice;

    public string TrainingName => _trainingName;
    public OVRPlayerController PlayerController => _playerController;
    public OVRCameraRig CameraRig => _cameraRig;
    public UI_Guide UiGuide => _uiGuide;
    public UI_Popup UiPopup => _uiPopup;
    public bool IsProgressQuestion => _progressQuestion;
    public Vector3 DefaultPlayerPosition => _defaultPlayerPosition;
    public Vector3 CurPosition => _curPosition;
    public Quaternion CurRotation => _curRotation;
    public int HeightLevel => (int)Mathf.Ceil(_offsetHeight / HEIGHT_SETTING_OFFSET);

    protected virtual void Awake()
    {
        _uiGuide = FindObjectOfType<UI_Guide>(true);
        _uiPopup = FindObjectOfType<UI_Popup>(true);
        _playerController = FindObjectOfType<OVRPlayerController>(true);
        _cameraRig = FindObjectOfType<OVRCameraRig>(true);

        _defaultPlayerPosition = _playerController.transform.position;
        _curPosition = _playerController.transform.position;
        _curRotation = _playerController.transform.rotation;

        // 옵션 메뉴
        Observable.EveryUpdate().Subscribe(_ => 
        {
            if (OVRInput.GetDown(OVRInput.Button.Start))
            {               
                UI_Config.Instance.Open();
            }
        }).AddTo(this);

        _endVoice = Resources.Load("Sound/sound_common_finish") as AudioClip;
    }

    public virtual void StartTraining()
    {
        OpenGuideUI();

        float timer = _trainingVoice == null ? 5f : _trainingVoice.length + 1f;
        Observable.Timer(System.TimeSpan.FromSeconds(timer)).Subscribe(_ =>
        {
            StartQuestion();
        }).AddTo(gameObject);
    }

    public virtual void EndTraining()
    {
        if (_uiGuide != null)
            _uiGuide.SetMessage("훈련을 종료 합니다.");

        PlaySound(_endVoice);

        Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            TrainingManager_old.Instance.LoadMainScene();
        }).AddTo(gameObject);
    }

    protected virtual void StartQuestion()
    {
        _progressQuestion = true;
    }

    public virtual void EndQuestion()
    {
        _progressQuestion = false;
        _curTrainingCount++;

        Observable.Timer(System.TimeSpan.FromSeconds(8f)).Subscribe(_ =>
        {
            // 반복하지 않도록 변경됨
            EndTraining();

            //if (_curTrainingCount >= _trainingCount)
            //{
            //    EndTraining();
            //}
            //else
            //{
            //    StartQuestion();
            //}
        }).AddTo(this);
    }

    public void OpenGuideUI()
    {
        OpenGuideUI(_trainingMessage);
    }

    public void OpenGuideUI(string message)
    {
        if (_uiGuide != null)
            _uiGuide.Open(_trainingName, _trainingMessage);

        PlaySound(_trainingVoice);
    }

    public void CloseGuideUI()
    {
        _uiGuide.Close();
    }

    public void PlaySound(AudioClip clip)
    {
        PlaySound(clip, PlayerController.transform.position);
    }

    public void PlaySound(AudioClip clip, Vector3 position)
    {
        if (clip == null)
            return;

        AudioSource.PlayClipAtPoint(clip, position);
    }

    /// <summary>
    /// 플레이어 컨트롤러 이동
    /// </summary>
    /// <param name="trans">이동할 트랜스폼</param>
    /// <param name="useDefaultYPos">시작 Y위치 사용</param>
    public void MovePosition(Transform trans, bool useDefaultYPos = false)
    {
        MovePosition(trans.position, trans.rotation, useDefaultYPos);
    }

    /// <summary>
    /// 플레이어 컨트롤러 이동
    /// </summary>
    /// <param name="position">이동할 위치</param>
    /// <param name="rotation">이동할 회전</param>
    /// <param name="useDefaultYPos">시작 Y위치 사용</param>
    public void MovePosition(Vector3 position, Quaternion rotation, bool useDefaultYPos = false)
    {
        bool enabled = PlayerController.enabled;

        if (useDefaultYPos)
        {
            position.y = _defaultPlayerPosition.y;
        }

        PlayerController.enabled = false;
        PlayerController.transform.position = position;
        PlayerController.transform.rotation = rotation;
        PlayerController.Teleported = true;

        OVRScreenFade.instance.FadeIn();

        // 잠시후에 enabled 해야 문제가 없다
        Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            PlayerController.enabled = enabled;
        }).AddTo(this);

        _curPosition = position;
        _curRotation = rotation;
    }

    /// <summary>
    /// 해당 UI오브젝트를 지정트랜스폼으로 위치 시키고 바라보게 만든다, Y위치는 플레잉어 위치 기반
    /// </summary>
    /// <param name="trans">이동 대상</param>
    /// <param name="target">바라보는 대상</param>
    /// <param name="offset"></param>
    public void SetUIToLookAt(Transform trans, Transform target, Vector3 offset)
    {
        Vector3 position = target.position + target.forward * offset.z;
        position += target.right * offset.x;
        position.y = DefaultPlayerPosition.y + offset.y;
        trans.transform.position = position;

        Vector3 dir = target.position - trans.transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        euler.y += 180f;

        trans.transform.eulerAngles = euler;
    }

    public void SetUIToLookAtCamera(Transform trans, Vector3 offset)
    {
        Transform target = _cameraRig.centerEyeAnchor.transform;
        Vector3 forward = target.forward;
        forward.y = 0f;
        forward = forward.normalized;
        Vector3 right = target.right;
        right.y = 0f;
        right = right.normalized;

        Vector3 position = target.position + forward * offset.z;
        position += right * offset.x;
        position += Vector3.up * offset.y;
        trans.transform.position = position;

        Vector3 dir = target.position - trans.transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        euler.y += 180f;

        trans.transform.eulerAngles = euler;
    }

    public void PlayerHeightUp()
    {
        _offsetHeight += HEIGHT_SETTING_OFFSET;
        MovePosition(PlayerController.transform.position + new Vector3(0f, HEIGHT_SETTING_OFFSET, 0f), PlayerController.transform.rotation);
    }

    public void PlayerHeightDown()
    {
        _offsetHeight -= HEIGHT_SETTING_OFFSET;
        MovePosition(PlayerController.transform.position - new Vector3(0f, HEIGHT_SETTING_OFFSET, 0f), PlayerController.transform.rotation);
    }
}

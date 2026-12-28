using System.Collections;
using UnityEngine;
using UniRx;

public class DrivingControl_Wiper : DrivingControlPart
{
    public VRSwipeButton button_rightCtrl;
    public GameObject obj_rightCtrl;
    public Animator anim_wiper;
    public AudioClip audio_wiper;

    private Vector3 _rightCtrlRotation;
    private AudioSource _wiperAudio;

    private SerialDisposable _wiperDisposable = new SerialDisposable();

    private void Awake()
    {
        _rightCtrlRotation = obj_rightCtrl.transform.localEulerAngles;

        button_rightCtrl.onSwipe.AddListener((value) =>
        {
            if (value < 0)
            {
                ExecuteWiper();
            }
        });
    }

    private void ExecuteWiper()
    {
        anim_wiper.SetTrigger("Move");
        if (_wiperAudio != null)
            Destroy(_wiperAudio.gameObject);
        _wiperAudio = SoundManager.Instance.PlaySoundLoop(audio_wiper, DrivingControl_Training.Instance.PlayerController.transform.position);
        SetRightCtrlRotationOffset(new Vector3(0f, 0f, -15f));
        InvokeCompete(DrivingControl_Training.PartType.Wiper);

        _wiperDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            anim_wiper.SetTrigger("Idle");
            Destroy(_wiperAudio.gameObject);
            SetRightCtrlRotationOffset(Vector3.zero);
        }).AddTo(this);
    }

    private void SetRightCtrlRotationOffset(Vector3 offset)
    {
        obj_rightCtrl.transform.localEulerAngles = _rightCtrlRotation + offset;
    }
}

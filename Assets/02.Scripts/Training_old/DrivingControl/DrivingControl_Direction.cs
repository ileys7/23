using System.Collections;
using UnityEngine;
using UniRx;

public class DrivingControl_Direction : DrivingControlPart
{
    private enum EDirectionSignal
    {
        Left,
        Right
    }

    public VRSwipeButton button_leftCtrl;
    public GameObject obj_leftCtrl;
    public AudioClip audio_direction;

    private Vector3 _leftCtrlRotation;
    private AudioSource _directionAudio;
    private UI_DrivingControl _ui;

    private SerialDisposable _directionDisposable = new SerialDisposable();

    private void Awake()
    {
        _ui = FindObjectOfType<UI_DrivingControl>();

        _leftCtrlRotation = obj_leftCtrl.transform.localEulerAngles;

        button_leftCtrl.onSwipe.AddListener((value) =>
        {
            if (value > 0)
            {
                ExecuteDirectionSignal(EDirectionSignal.Right);
            }
            else
            {
                ExecuteDirectionSignal(EDirectionSignal.Left);
            }
        });
    }

    private void ExecuteDirectionSignal(EDirectionSignal direction)
    {
        if (_directionAudio != null)
            Destroy(_directionAudio.gameObject);
        _directionAudio = SoundManager.Instance.PlaySoundLoop(audio_direction, DrivingControl_Training.Instance.PlayerController.transform.position);

        if (direction == EDirectionSignal.Left)
        {
            InvokeCompete(DrivingControl_Training.PartType.LeftDirection);
            SetLeftCtrlRotationOffset(new Vector3(0f, 0f, 15f));
            _ui.SetDirection(UI_DrivingControl.EDirectionState.Left);
        }
        else
        {
            InvokeCompete(DrivingControl_Training.PartType.RightDirection);
            SetLeftCtrlRotationOffset(new Vector3(0f, 0f, -15f));
            _ui.SetDirection(UI_DrivingControl.EDirectionState.Right);
        }

        _directionDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
        {
            Destroy(_directionAudio.gameObject);
            SetLeftCtrlRotationOffset(Vector3.zero);
            _ui.SetDirection(UI_DrivingControl.EDirectionState.None);
        }).AddTo(this);
    }

    private void SetLeftCtrlRotationOffset(Vector3 offset)
    {
        obj_leftCtrl.transform.localEulerAngles = _leftCtrlRotation + offset;
    }

}

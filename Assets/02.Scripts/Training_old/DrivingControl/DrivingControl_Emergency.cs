using System.Collections;
using UnityEngine;
using DG.Tweening;
using UniRx;

public class DrivingControl_Emergency : DrivingControlPart
{
    public VRButton button_emergency;
    public GameObject obj_button;
    public AudioClip audio_direction;

    private Vector3 _defaultPos;
    private AudioSource _directionAudio;

    private void Awake()
    {
        _defaultPos = obj_button.transform.position;

        button_emergency.onDown.AddListener(() => 
        {
            InvokeCompete(DrivingControl_Training.PartType.Emergency);

            if (_directionAudio != null)
                Destroy(_directionAudio.gameObject);
            _directionAudio = SoundManager.Instance.PlaySoundLoop(audio_direction, DrivingControl_Training.Instance.PlayerController.transform.position);

            obj_button.transform.DOMove(_defaultPos + new Vector3(0f, 0f, 0.01f), 0.3f, false).OnComplete(() =>
            {
                obj_button.transform.DOMove(_defaultPos, 0.3f, false);
            });

            FindObjectOfType<UI_DrivingControl>().SetDirection(UI_DrivingControl.EDirectionState.Both);

            Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
            {
                Destroy(_directionAudio.gameObject);
                FindObjectOfType<UI_DrivingControl>().SetDirection(UI_DrivingControl.EDirectionState.None);
            }).AddTo(this);
        });
    }
}

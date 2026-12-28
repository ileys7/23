using System.Collections;
using UnityEngine;
using DG.Tweening;
using UniRx;

public class DrivingControl_SideBreak : DrivingControlPart
{
    public GameObject obj_side;
    public GrabTrigger grabTrigger;
    public AudioClip audio_side;

    private Vector3 _defaultPos;
    private Vector3 _defaultSideRotation;
    private bool _sideOn;

    private void Awake()
    {
        _defaultPos = grabTrigger.transform.position;
        _defaultSideRotation = obj_side.transform.eulerAngles;
    }

    private void Update()
    {
        if (grabTrigger.isGrabbed && !_sideOn)
        {
            if (grabTrigger.transform.position.y > _defaultPos.y + 0.1f)
            {
                _sideOn = true;
                obj_side.transform.DORotate(new Vector3(-30f, _defaultSideRotation.y, _defaultSideRotation.z), 0.5f);
                InvokeCompete(DrivingControl_Training.PartType.SideBreak);
                DrivingControl_Training.Instance.PlaySound(audio_side);

                Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
                {
                    obj_side.transform.DORotate(_defaultSideRotation, 0.5f);
                    _sideOn = false;
                }).AddTo(this);
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class DrivingControl_Gear : DrivingControlPart
{
    public enum EGearState
    {
        P,
        R,
        N,
        D
    }

    public GameObject obj_gear;
    public GrabTrigger grabTrigger;
    public AudioClip audio_gear;

    private EGearState _curGearState = EGearState.P;
    private Vector3 _defaultPos;
    private List<Vector3> _posList = new List<Vector3>();
    private SerialDisposable _sideDisposable = new SerialDisposable();

    public EGearState CurGearState => _curGearState;

    private void Awake()
    {
        for (int i = 0; i < 4; i++)
        {
            _posList.Add(obj_gear.transform.position + new Vector3(0f, 0f, i * -0.045f));
        }

        _defaultPos = grabTrigger.transform.position;
        grabTrigger.transform.position = new Vector3(grabTrigger.transform.position.x, grabTrigger.transform.position.y, _posList[0].z);

        grabTrigger.EventEndGrab += (obj) =>
        {
            grabTrigger.transform.position = new Vector3(_defaultPos.x, _defaultPos.y, _posList[(int)_curGearState].z);

            _sideDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
            {
                switch (_curGearState)
                {
                    case EGearState.R:
                        InvokeCompete(DrivingControl_Training.PartType.GearR);
                        break;
                    case EGearState.N:
                        InvokeCompete(DrivingControl_Training.PartType.GearN);
                        break;
                    case EGearState.D:
                        InvokeCompete(DrivingControl_Training.PartType.GearD);
                        break;
                }
                
            }).AddTo(this);
        };
    }

    private void Update()
    {
        if (grabTrigger.isGrabbed)
        {
            for (int i = 3; i >= 0; i--)
            {
                if (grabTrigger.transform.position.z < _posList[i].z)
                {
                    SetGear((EGearState)i);
                    return;
                }
            }
        }
    }

    private void SetGear(EGearState state)
    {
        if (_curGearState == state)
            return;

        _curGearState = state;
        obj_gear.transform.position = _posList[(int)state];
        DrivingControl_Training.Instance.PlaySound(audio_gear);

        DrivingControl_Training.GetInstance().ui_drivingControl.SetGear(state);
    }
}

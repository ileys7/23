using System.Collections;
using UnityEngine;
using DG.Tweening;

public class DrivingControl_Button : DrivingControlPart
{
    public enum EAxis
    {
        X,
        Y,
        Z
    }

    public DrivingControl_Training.PartType partType;
    public VRButton button;
    public GameObject buttonObject;
    public EAxis buttonObjectAxis = EAxis.Z;
    public AudioClip buttonDownAudio;

    private Vector3 _defaultPos;
    private AudioSource _audio;

    protected virtual void OnButtonDown()
    {

    }

    protected virtual void Awake()
    {
        _defaultPos = buttonObject.transform.position;

        button.onDown.AddListener(() =>
        {
            OnButtonDown();

            InvokeCompete(partType);
            if (_audio != null)
                Destroy(_audio);

            _audio = SoundManager.Instance.PlaySound(buttonDownAudio, DrivingControl_Training.Instance.CurPosition);

            Vector3 dir = Vector3.zero;
            switch (buttonObjectAxis)
            {
                case EAxis.X:
                    dir = new Vector3(0.01f, 0f, 0f);
                    break;
                case EAxis.Y:
                    dir = new Vector3(0f, 0.01f, 0f);
                    break;
                case EAxis.Z:
                    dir = new Vector3(0f, 0f, 0.01f);
                    break;
            }

            buttonObject.transform.DOMove(_defaultPos + dir, 0.3f, false).OnComplete(() =>
            {
                buttonObject.transform.DOMove(_defaultPos, 0.3f, false);
            });
        });
    }
}

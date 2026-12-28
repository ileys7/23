using System.Collections;
using UnityEngine;
using DG.Tweening;

public class DrivingControl_Klaxon : DrivingControlPart
{
    public VRButton button_klaxon;
    public GameObject obj_klaxon;
    public AudioClip audio_klaxon;

    private Vector3 _defaultPos;

    private void Awake()
    {
        _defaultPos = obj_klaxon.transform.localPosition;

        button_klaxon.onDown.AddListener(() => 
        {
            InvokeCompete(DrivingControl_Training.PartType.Klaxon);
            DrivingControl_Training.GetInstance().PlaySound(audio_klaxon);
            obj_klaxon.transform.DOMove(_defaultPos + new Vector3(0f, 0f, 0.01f), 0.3f, false).OnComplete(() =>
            {
                obj_klaxon.transform.DOMove(_defaultPos, 0.3f, false);
            });
        });
    }
}

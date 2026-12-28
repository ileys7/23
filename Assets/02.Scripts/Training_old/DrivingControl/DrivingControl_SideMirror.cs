using System.Collections;
using UnityEngine;

public class DrivingControl_SideMirror : DrivingControlPart
{
    public Animator anim_side;
    public VRButton button_side;
    public AudioClip audio_side;

    private void Awake()
    {
        button_side.onDown.AddListener(() => OnSideMirror());
    }

    private void OnSideMirror()
    {
        anim_side.SetTrigger("Fold");
        InvokeCompete(DrivingControl_Training.PartType.SideMirror);
        DrivingControl_Training.Instance.PlaySound(audio_side);
    }
}

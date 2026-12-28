using System.Collections;
using UnityEngine;

public class DrivingControl_Window : DrivingControlPart
{
    private enum EDirection
    {
        Up,
        Down
    }

    public Animator anim_window;
    public VRButton button_up;
    public VRButton button_down;
    public AudioClip audio_window;

    private void Awake()
    {
        button_up.onDown.AddListener(() => ExecuteWindow(EDirection.Up));
        button_down.onDown.AddListener(() => ExecuteWindow(EDirection.Down));
    }

    private void ExecuteWindow(EDirection direction)
    {
        DrivingControl_Training.Instance.PlaySound(audio_window);

        if (direction == EDirection.Up)
        {
            InvokeCompete(DrivingControl_Training.PartType.WindowUp);
            anim_window.ResetTrigger("Down");
            anim_window.SetTrigger("Up");
        }
        else
        {
            InvokeCompete(DrivingControl_Training.PartType.WindowDown);
            anim_window.ResetTrigger("Up");
            anim_window.SetTrigger("Down");
        }
    }
}

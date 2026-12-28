using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class UI_DrivingControl : MonoBehaviour
{
    public enum EDirectionState
    {
        None,
        Left,
        Right,
        Both
    }

    public Sprite[] sprite_gears;
    public Image image_gear;
    public Image image_left;
    public Image image_right;

    private SerialDisposable _directionDisposable = new SerialDisposable();

    private void Awake()
    {
        SetDirection(EDirectionState.None);
    }

    public void SetGear(DrivingControl_Gear.EGearState state)
    {
        image_gear.sprite = sprite_gears[(int)state];
    }

    public void SetDirection(EDirectionState state)
    {
        image_left.color = Color.black;
        image_right.color = Color.black;

        bool on = false;
        _directionDisposable.Disposable = Observable.Interval(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ => 
        {
            if (on)
            {
                if (state == EDirectionState.Left || state == EDirectionState.Both)
                    image_left.color = Color.white;
                if (state == EDirectionState.Right || state == EDirectionState.Both)
                    image_right.color = Color.white;
            }
            else
            {
                if (state == EDirectionState.Left || state == EDirectionState.Both)
                    image_left.color = Color.black;
                if (state == EDirectionState.Right || state == EDirectionState.Both)
                    image_right.color = Color.black;
            }
            on = !on;
        }).AddTo(this);
    }

}

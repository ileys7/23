using System.Collections;
using UnityEngine;

public class DrivingControl_Light : DrivingControl_Button
{
    public Light innerLight;
    private bool _active;

    protected override void Awake()
    {
        base.Awake();
        innerLight.gameObject.SetActive(false);
    }

    protected override void OnButtonDown()
    {
        _active = !_active;
        innerLight.gameObject.SetActive(_active);
    }
}

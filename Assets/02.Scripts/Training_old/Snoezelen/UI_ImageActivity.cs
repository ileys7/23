using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_ImageActivity: MonoBehaviour
{
    public VRButton button_next;

    private void Start()
    {
        button_next.onDown.AddListener(() => Snoezelen_Training.GetInstance().imageActivity.SetNextTheme());
    }
}

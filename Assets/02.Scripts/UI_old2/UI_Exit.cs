using System.Collections;
using UnityEngine;

public class UI_Exit : MonoBehaviour
{
    public VRButton button;

    private void Awake()
    {
        button.onDown.AddListener(() => TrainingManager_old.Instance.LoadMainScene());
    }
}

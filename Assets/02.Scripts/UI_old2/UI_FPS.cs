using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_FPS: MonoBehaviour
{
    public Text text_fps;

    private FPSCounter _fpsCounter;

    private void Awake()
    {
        _fpsCounter = GetComponent<FPSCounter>();
    }

    private void Update()
    {
        text_fps.text = "FPS: " + _fpsCounter.FPS.ToString("f2");
    }
}

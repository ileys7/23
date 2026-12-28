using UnityEngine;
using System.Collections;

public class FPSCounter : MonoBehaviour
{
    #region Editor
    public bool disableOnGUI;
    #endregion

    private const int FONT_SIZE = 40;

    private float _updateTime = 1f;

    private float _frames;
    private float _time;
    private float _fps;

    private GUIStyle guiStyle = new GUIStyle();

    public float FPS => _fps;

    void Start()
    {
        guiStyle.fontSize = FONT_SIZE;
        guiStyle.normal.textColor = Color.white;
    }

    void Update()
    {
        _time += Time.deltaTime;
        if (_time >= _updateTime)
        {
            _fps = _frames / _time;
            //fps = "FPS: " + (frames / time).ToString("f2");
            _time = 0f;
            _frames = 0f;
        }
        _frames++;
    }

    //void OnGUI()
    //{
    //    if (disableOnGUI)
    //        return;

    //    GUI.Label(new Rect(Screen.width - 200, 10, 200, 20), FPS.ToString(), guiStyle);
    //}
}
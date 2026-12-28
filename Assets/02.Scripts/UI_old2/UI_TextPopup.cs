using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class UI_TextPopup : MonoBehaviour
{
    private static UI_TextPopup _instance = null;

    public static UI_TextPopup Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<UI_TextPopup>();
                if (_instance == null)
                {
                    GameObject obj = Instantiate(Resources.Load("UI/UI_TextPopup") as GameObject);
                    _instance = obj.GetComponent<UI_TextPopup>();
                }
            }

            return _instance;
        }
    }

    public Text text_message;

    private Vector3 _offset;

    private void Update()
    {
        // 플레이어가 이동하더라도 위치가 고정되게 한다.
        transform.position = TrainingBase.Instance.PlayerController.transform.position + (TrainingBase.Instance.CurRotation * _offset);
    }

    public void Open(string message, Vector3 offset)
    {
        gameObject.SetActive(true);
        _offset = offset;

        transform.position = TrainingBase.Instance.CurPosition + (TrainingBase.Instance.CurRotation * offset);
        transform.rotation = TrainingBase.Instance.CurRotation;

        text_message.text = message;
    }

    public void Open(string message, float time, Vector3 offset)
    {
        Open(message, offset);
        Observable.Timer(System.TimeSpan.FromSeconds(time)).Subscribe(_ => Close());
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}

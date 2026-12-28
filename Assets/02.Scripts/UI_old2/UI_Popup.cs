using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UI_Popup: MonoBehaviour
{
    private static UI_Popup _instance = null;

    public static UI_Popup Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<UI_Popup>();
                if (_instance == null)
                {
                    GameObject obj = Instantiate(Resources.Load("UI/UI_Popup") as GameObject);
                    _instance = obj.GetComponent<UI_Popup>();
                }
            }

            return _instance;
        }
    }

    public Text text_title;
    public Text text_message;
    public VRButton[] buttons;
    public Vector3[] buttonPositions;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Open(string title, string message, KeyValuePair<string, UnityAction>[] buttonInfos)
    {
        OVRCameraRig camera = FindObjectOfType<OVRCameraRig>();
        if (camera != null)
        {
            transform.position = camera.centerEyeAnchor.transform.position + camera.centerEyeAnchor.transform.forward * 0.4f;

            Vector3 dir = transform.position - camera.centerEyeAnchor.transform.position;
            Quaternion rot = Quaternion.LookRotation(dir);
            Vector3 euler = rot.eulerAngles;
            euler.x = 0f;
            transform.eulerAngles = euler;
        }

        gameObject.SetActive(true);
        text_title.text = title;
        text_message.text = message;

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < buttonInfos.Length; i++)
        {
            buttons[i].GetComponentInChildren<Text>().text = buttonInfos[i].Key;
            buttons[i].onDown.RemoveAllListeners();
            buttons[i].onDown.AddListener(buttonInfos[i].Value);
            buttons[i].gameObject.SetActive(true);
        }

        switch (buttonInfos.Length)
        {
            case 1:
                buttons[0].transform.localPosition = buttonPositions[1];
                break;
            case 2:
                buttons[0].transform.localPosition = new Vector3(buttonPositions[0].x + (buttonPositions[1].x - buttonPositions[0].x) * 0.5f, buttonPositions[0].y, buttonPositions[0].z);
                buttons[1].transform.localPosition = new Vector3(buttonPositions[1].x + (buttonPositions[2].x - buttonPositions[1].x) * 0.5f, buttonPositions[1].y, buttonPositions[1].z);
                break;
            case 3:
                buttons[0].transform.localPosition = buttonPositions[0];
                buttons[1].transform.localPosition = buttonPositions[1];
                buttons[2].transform.localPosition = buttonPositions[2];
                break;
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}

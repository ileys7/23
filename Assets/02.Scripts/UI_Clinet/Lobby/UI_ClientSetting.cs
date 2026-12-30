using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ClientSetting : UIBase
{
    #region Editor
    public TMP_Text serverIP;
    public TMP_InputField inputIP;
    public Button buttonCancel;
    public Button buttonConfirm;
    #endregion

    private void Start()
    {
        buttonCancel.onClick.AddListener(() =>
        {
            UIManagerVR.Instance.OpenOneUI<UI_ClientUserInfo>();
        });

        buttonConfirm.onClick.AddListener(() =>
        {
            if (!string.IsNullOrEmpty(inputIP.text))
            {
                RTCClient.Instance.SetServerIP(inputIP.text);
            }

            UIManagerVR.Instance.OpenOneUI<UI_ClientUserInfo>();
        });
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current?.spaceKey.wasPressedThisFrame == true)
        {
            inputIP.text = "192.168.1.214";
        }
    }
#endif

    protected override void OnOpen()
    {
        ClientUIStyle.ConfigureDesktopCanvas(transform);
        serverIP.text = RTCClient.Instance.GetServerIP();
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ClientPopupMessage : UIBase
{
    #region Editor
    public TMP_Text textMessage;
    #endregion

    public void OpenPopup(string message)
    {
        UIManagerVR.Instance.OpenOneUI<UI_ClientPopupMessage>();
        textMessage.text = message;
    }
}
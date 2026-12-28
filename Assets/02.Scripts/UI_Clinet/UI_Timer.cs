using TMPro;
using UnityEngine;

public class UI_Timer : UIBase
{
    #region Editor
    public TextMeshProUGUI textTime;
    #endregion

    public void SetTime(float time)
    {
        textTime.text = $"남은시간 : {Mathf.Ceil(time),3}";
    }
}
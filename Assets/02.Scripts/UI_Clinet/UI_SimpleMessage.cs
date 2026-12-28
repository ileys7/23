using TMPro;
using UniRx;
using UnityEngine.UI;

public class UI_SimpleMessage : UIBase
{
    #region Editor
    public TextMeshProUGUI textMessage;
    #endregion

    public override bool UseFade => true;

    public void Open(string message, float time)
    {
        textMessage.text = message;
        Open();

        Observable.Timer(System.TimeSpan.FromSeconds(time))
            .Subscribe(_ => Close())
            .AddTo(this);
    }
}
using System;
using TMPro;
using UniRx;
using UnityEngine.UI;

public class UI_CheckAnswer : UIBase
{
    #region Editor
    public Image imageCorrect;
    public Image imageIncorrect;
    #endregion

    private void Awake()
    {
        imageCorrect.gameObject.SetActive(false);
        imageIncorrect.gameObject.SetActive(false);
    }

    public void Open(bool correct)
    {
        if (correct)
        {
            imageCorrect.gameObject.SetActive(true);
        }
        else
        {
            imageIncorrect.gameObject.SetActive(true);
        }

        Open();

        Observable.Timer(System.TimeSpan.FromSeconds(3f))
            .Subscribe(_ => Close())
            .AddTo(this);
    }

    protected override void OnClose()
    {
        imageCorrect.gameObject.SetActive(false);
        imageIncorrect.gameObject.SetActive(false);
    }
}
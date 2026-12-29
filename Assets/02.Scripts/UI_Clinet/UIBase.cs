using System;
using System.Collections;
using UniRx;
using UnityEngine;

public abstract class UIBase : MonoBehaviour
{
    private CanvasGroup _canvasGroup;
    private readonly SerialDisposable _openDisposable = new SerialDisposable();

    public virtual bool UseFade => false;

    /// <summary>
    /// UIManager Start에서 호출
    /// UI가 active false시에 자신의 Start가 호출되지않으므로 delegate등록등이 필요한 시점이 생길경우 사용
    /// </summary>
    public virtual void OnInit() {}
    protected virtual void OnOpen() {}
    protected virtual void OnClose() {}

    public void Init()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        OnInit();
    }

    private void OnDestroy()
    {
        _openDisposable.Dispose();
    }

    public void Open(bool immediately = false)
    {
        OnOpen();

        if (UseFade && immediately)
        {
            _openDisposable.Disposable = null;
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            gameObject.SetActive(true);
        }
        else if (UseFade)
        {
            gameObject.SetActive(true);
            FadeIn(1f);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    public void Close()
    {
        OnClose();

        if (UseFade && gameObject.activeSelf)
        {
            FadeOut(1f);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void FadeIn(float time)
    {
        _canvasGroup.alpha = 0f;

        _openDisposable.Disposable = Observable.EveryUpdate()
            .Subscribe(_ =>
            {
                if (_canvasGroup.alpha < 1f)
                {
                    _canvasGroup.alpha += (Time.deltaTime / time);
                }
                else
                {
                    _openDisposable.Disposable = null;
                    _canvasGroup.interactable = true;
                }
            });
    }

    private void FadeOut(float time)
    {
        _canvasGroup.alpha = 1f;
        _canvasGroup.interactable = false;

        _openDisposable.Disposable = Observable.EveryUpdate()
            .Subscribe(_ =>
            {
                if (_canvasGroup.alpha > 0f)
                {
                    _canvasGroup.alpha -= (Time.deltaTime / time);
                }
                else
                {
                    _openDisposable.Disposable = null;
                    gameObject.SetActive(false);
                }
            });
    }
}

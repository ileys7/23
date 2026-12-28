using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class ATMControlUI_TransferReciept : ATMControlUIPage
{
    public Image[] images;
    public AudioClip audio_transferReciept;

    private int _progressNum;
    private SerialDisposable _animDisposable = new SerialDisposable();

    public System.Action EventEndReciept;

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_transferReciept, transform.position);

        _progressNum = 0;

        images[0].color = Color.green;
        _animDisposable.Disposable = Observable.Interval(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
        {
            _progressNum++;

            if (_progressNum >= 3)
            {
                _animDisposable.Disposable = null;
                EventEndReciept?.Invoke();
                return;
            }

            for (int i = 0; i < 3; i++)
            {
                if (i == _progressNum)
                    images[i].color = Color.green;
                else
                    images[i].color = Color.white;
            }
        });
    } 
}

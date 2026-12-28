using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class UI_SimpleResult : MonoBehaviour
{
    public Image image_correct;
    public Image image_incorrect;
    public AudioClip audio_correct;
    public AudioClip audio_incorrect;

    private void Awake()
    {
        image_correct.gameObject.SetActive(false);
        image_incorrect.gameObject.SetActive(false);
    }

    public void SetResult(bool result)
    {
        if (result)
        {
            image_correct.gameObject.SetActive(true);
            AudioSource.PlayClipAtPoint(audio_correct, transform.position);
        }
        else
        {
            image_incorrect.gameObject.SetActive(true);
            AudioSource.PlayClipAtPoint(audio_incorrect, transform.position);
        }

        Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        {
            image_correct.gameObject.SetActive(false);
            image_incorrect.gameObject.SetActive(false);
        }).AddTo(this);
    }
}

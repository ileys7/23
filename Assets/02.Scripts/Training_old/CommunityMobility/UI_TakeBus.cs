using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class UI_TakeBus : MonoBehaviour
{
    public Text text_question;
    public VRButton button_take;
    public VRButton button_pass;
    public Image image_correct;
    public Image image_incorrect;
    public AudioClip audio_correct;
    public AudioClip audio_incorrect;

    private void Awake()
    {
        text_question.transform.parent.gameObject.SetActive(false);
        button_take.gameObject.SetActive(false);
        button_pass.gameObject.SetActive(false);
        image_correct.gameObject.SetActive(false);
        image_incorrect.gameObject.SetActive(false);
    }

    public void Open(System.Action onTake, System.Action onPass)
    {
        button_take.gameObject.SetActive(true);
        button_pass.gameObject.SetActive(true);

        button_take.onDown.RemoveAllListeners();
        button_take.onDown.AddListener(() =>
        {
            onTake?.Invoke();
            button_take.gameObject.SetActive(false);
            button_pass.gameObject.SetActive(false);
        });

        button_pass.onDown.RemoveAllListeners();
        button_pass.onDown.AddListener(() =>
        {
            onPass?.Invoke();
            button_take.gameObject.SetActive(false);
            button_pass.gameObject.SetActive(false);
        });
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

    public void SetQuestionText(string station)
    {
        text_question.transform.parent.gameObject.SetActive(true);
        text_question.text = string.Format("<color=red>{0}</color>로 이동하는 버스를 타세요.", station);
    }
}

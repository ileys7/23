using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UniRx;

public class UI_Guide : MonoBehaviour
{
    public GameObject panel;
    public Text text_name;
    public Text text_message;
    public Image image_correct;
    public Image image_incorrect;
    public AudioClip audio_correct;
    public AudioClip audio_incorrect;
    public VRButton button_exit;

    private SerialDisposable _textDisposable = new SerialDisposable();

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void Start()
    {
        image_correct.gameObject.SetActive(false);
        image_incorrect.gameObject.SetActive(false);

        button_exit.onDown.AddListener(() =>
        {
            KeyValuePair<string, UnityAction>[] info =
            {
                new KeyValuePair<string, UnityAction>("예", () => SceneManager.LoadScene(TrainingDefine.GetSceneName(SceneType.Main))),
                new KeyValuePair<string, UnityAction>("아니오", () => UI_Popup.Instance.Close()),
            };
            UI_Popup.Instance.Open("종료", "종료 하시겠습니까?", info);
        });
    }

    //private void Update()
    //{
    //    text_fps.text = "FPS: " + _fpsCounter.FPS.ToString("f2");
    //}

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Open(string name, string message)
    {
        text_name.text = name;
        text_message.text = message;
        Open();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void SetMessage(string message)
    {
        text_message.CrossFadeAlpha(0f, 0.5f, true);

        _textDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            text_message.text = message;
            text_message.CrossFadeAlpha(1f, 0.5f, true);
        }).AddTo(this);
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

    public void SetActivePanel(bool active)
    {
        panel.SetActive(active);
    }
}

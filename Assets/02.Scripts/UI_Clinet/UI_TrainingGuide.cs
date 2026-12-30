using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UniRx;
using UnityEngine.Serialization;

public class UI_TrainingGuide : UIBase
{
    #region Editor
    [FormerlySerializedAs("text_title")]
    public TextMeshProUGUI textTitle;
    [FormerlySerializedAs("text_message")]
    public TextMeshProUGUI textMessage;
    public Button buttonGuide;
    #endregion

    private SerialDisposable _textDisposable = new SerialDisposable();
    private CanvasGroup _canvasCroup;
    private AudioSource _auido;
    private TextMeshProUGUI _textButton;
    private TMP_Text _participant;
    private TMP_Text _stage;

    public override bool UseFade => true;

    private void Awake()
    {
        var font = textTitle != null ? textTitle.font : TMP_Settings.defaultFontAsset;
        var view = ClientUIStyle.BuildRoot(transform, font, "03  훈련 준비");
        var card = ClientUIStyle.Panel(view, "TrainingGuideCard", 0, -15, 1080, 480, Color.white).transform;
        _stage = ClientUIStyle.Text(card, font, "훈련 안내", 19, ClientUIStyle.Blue, 0, 190, 960, 40);
        textTitle = ClientUIStyle.Text(card, font, "", 42, ClientUIStyle.Ink, 0, 130, 970, 75);
        _participant = ClientUIStyle.Text(card, font, "", 24, ClientUIStyle.Muted, 0, 63, 970, 45);
        textMessage = ClientUIStyle.Text(card, font, "", 25, ClientUIStyle.Ink, 0, -25, 970, 110);
        buttonGuide = ClientUIStyle.Button(card, font, "TrainingGuideAction", "시작", 0, -160, 560, 64, true);
        _textButton = buttonGuide.GetComponentInChildren<TextMeshProUGUI>();
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current?.spaceKey.wasPressedThisFrame == true && buttonGuide.interactable)
        {
            buttonGuide.onClick.Invoke();
        }
    }
#endif

    public void OpenGuide(TrainingData data, System.Action onClosed)
    {
        _stage.text = "훈련 안내";
        _stage.color = ClientUIStyle.Blue;
        _participant.text = "";
        textTitle.text = data.TrainingName;
        textMessage.text = data.StartMessage;

        _textButton.text = "시 작";
        buttonGuide.interactable = true;
        buttonGuide.onClick.RemoveAllListeners();
        buttonGuide.onClick.AddListener(() =>
        {
            Close();
            onClosed?.Invoke();
        });

        if (data.StartVoice != null)
        {
            _auido = SoundManager.Instance.PlaySound(data.StartVoice, transform.position);
        }

        Open();
    }

    public void OpenWaitingForAdministrator(TrainingData data, string roomName)
    {
        _stage.text = "관리자 시작 대기";
        _stage.color = ClientUIStyle.Amber;
        var client = RTCClient.Instance;
        _participant.text = client != null && !string.IsNullOrWhiteSpace(client.UserName)
            ? $"{client.UserName} 님"
            : "";
        textTitle.text = data.TrainingName;
        textMessage.text = "훈련 준비가 되었습니다.\n관리자가 시작하면 함께 훈련을 진행합니다.";
        _textButton.text = "관리자가 훈련을 시작합니다";
        buttonGuide.onClick.RemoveAllListeners();
        buttonGuide.interactable = false;
        Open(immediately: true);
    }

    public void OpenEndTraining(int score, System.Action onClosed)
    {
        _stage.text = "훈련 완료";
        _stage.color = ClientUIStyle.Green;
        _participant.text = RTCClient.Instance != null ? RTCClient.Instance.UserName : "";
        buttonGuide.interactable = true;
        _textButton.text = "종 료";
        textTitle.text = "훈련 종료";
        textMessage.text = $"점수 : {score}";

        buttonGuide.onClick.RemoveAllListeners();
        buttonGuide.onClick.AddListener(() =>
        {
            Close();
            onClosed?.Invoke();
        });

        Open();
    }

    protected override void OnClose()
    {
        base.OnClose();

        if (_auido != null)
        {
            Destroy(_auido.gameObject);
        }
    }

    //public void SetMessage(string message)
    //{
    //    text_message.CrossFadeAlpha(0f, 0.5f, true);

    //    _textDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
    //    {
    //        text_message.text = message;
    //        text_message.CrossFadeAlpha(1f, 0.5f, true);
    //    }).AddTo(this);
    //}

    //public void SetResult(bool result)
    //{
    //    if (result)
    //    {
    //        image_correct.gameObject.SetActive(true);
    //        AudioSource.PlayClipAtPoint(audio_correct, transform.position);
    //    }
    //    else
    //    {
    //        image_incorrect.gameObject.SetActive(true);
    //        AudioSource.PlayClipAtPoint(audio_incorrect, transform.position);
    //    }

    //    Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
    //    {
    //        image_correct.gameObject.SetActive(false);
    //        image_incorrect.gameObject.SetActive(false);
    //    }).AddTo(this);
    //}

    //public void SetActivePanel(bool active)
    //{
    //    panel.SetActive(active);
    //}
}

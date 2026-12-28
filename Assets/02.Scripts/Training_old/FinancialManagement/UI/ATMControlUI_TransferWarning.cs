using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_TransferWarning : ATMControlUIPage
{
    public VRButton button_yes;
    public VRButton button_no;
    public AudioClip audio_warning;

    public System.Action<bool> EventWarningClickButton;

    private AudioSource _warningAudio;

    private void Start()
    {
        button_yes.onDown.AddListener(() =>
        {
            EventWarningClickButton?.Invoke(true);
        });

        button_no.onDown.AddListener(() =>
        {
            EventWarningClickButton?.Invoke(false);
        });
    }

    public override void Enter()
    {
        _warningAudio = SoundManager.Instance.PlaySound(audio_warning, transform.position);
        //AudioSource.PlayClipAtPoint(audio_warning, transform.position);
    }

    public override void Exit()
    {
        if (_warningAudio != null)
            Destroy(_warningAudio);
    }
}

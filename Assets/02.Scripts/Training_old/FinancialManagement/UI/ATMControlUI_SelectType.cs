using System.Collections;
using UnityEngine;

public class ATMControlUI_SelectType : ATMControlUIPage
{
    public VRButton button_withdraw;
    public VRButton button_transfer;

    public AudioClip audio_Transaction;

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_Transaction, ParentUI.transform.position);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_End : ATMControlUIPage
{
    public AudioClip end;

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(end, ParentUI.transform.position);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_AccountNum : ATMControlUIPage
{
    public VRButton[] button_nums;
    public VRButton button_back;
    public VRButton button_clear;
    public VRButton button_confirm;
    public Text text_accountNum;
    public AudioClip audio_account;

    public System.Action<string> EventInputAccountNum;

    private void Start()
    {
        for (int i = 0; i < button_nums.Length; i++)
        {
            int num = i;

            button_nums[num].onDown.AddListener(() =>
            {
                if (text_accountNum.text.Length >= 13)
                    return;

                text_accountNum.text += num.ToString();
            });
        }

        button_back.onDown.AddListener(() =>
        {
            if (text_accountNum.text.Length == 0)
                return;

            text_accountNum.text = text_accountNum.text.Remove(text_accountNum.text.Length - 1);
        });

        button_clear.onDown.AddListener(() =>
        {
            text_accountNum.text = string.Empty;
        });

        button_confirm.onDown.AddListener(() =>
        {
            EventInputAccountNum?.Invoke(text_accountNum.text);
        });
    }

    public override void Enter()
    {
        text_accountNum.text = "";
        AudioSource.PlayClipAtPoint(audio_account, transform.position);
    }

    public void Reset()
    {
        text_accountNum.text = "";
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_WithdrawalValue : ATMControlUIPage
{
    public VRButton[] button_nums;
    public VRButton button_back;
    public VRButton button_confirm;
    public VRButton button_clear;
    public Text text_value;
    public AudioClip audio_withdrawalValue;

    public System.Action<int> EventWithdrawAmount;

    private void Start()
    {
        for (int i = 0; i < button_nums.Length; i++)
        {
            int num = i;

            button_nums[num].onDown.AddListener(() =>
            {
                if (text_value.text.Length >= 3)
                    return;

                text_value.text += num.ToString();
            });
        }

        button_back.onDown.AddListener(() =>
        {
            if (text_value.text.Length == 0)
                return;

            text_value.text = text_value.text.Remove(text_value.text.Length - 1);

        });

        button_clear.onDown.AddListener(() =>
        {
            text_value.text = string.Empty;
        });

        button_confirm.onDown.AddListener(() =>
        {
            if (text_value.text.Length == 0)
                return;

            EventWithdrawAmount?.Invoke(System.Convert.ToInt32(text_value.text) * 10000);
        });
    }

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_withdrawalValue, transform.position);
    }

    public void OnEnable()
    {
        text_value.text = string.Empty;
    }

    public void ResetValue()
    {
        text_value.text = string.Empty;
    }
}

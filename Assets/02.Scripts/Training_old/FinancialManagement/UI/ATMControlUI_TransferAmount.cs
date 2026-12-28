using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_TransferAmount : ATMControlUIPage
{
    public VRButton[] button_nums;
    public VRButton button_back;
    public VRButton button_confirm;
    public VRButton button_clear;
    public VRButton button_thousand;
    public VRButton button_tenThousand;
    public Text text_value;
    public Text text_accountNum;
    public AudioClip audio_transfer;

    public System.Action<int> EventTransferAmount;

    private int _amount;

    private void Start()
    {
        for (int i = 0; i < button_nums.Length; i++)
        {
            int num = i;

            button_nums[num].onDown.AddListener(() =>
            {
                if (_amount >= 1000000)
                    return;

                _amount = _amount * 10 + num;
                UpdateText();
            });
        }

        button_back.onDown.AddListener(() =>
        {
            if (text_value.text.Length == 0)
                return;

            _amount = _amount / 10;
            //text_value.text = text_value.text.Remove(text_value.text.Length - 1);
            UpdateText();

        });

        button_clear.onDown.AddListener(() =>
        {
            Reset();
            //text_value.text = string.Empty;
        });

        button_thousand.onDown.AddListener(() =>
        {
            if (text_value.text.Length >= 7)
                return;

            _amount *= 1000;
            UpdateText();
            //text_value.text += "000";
        });

        button_tenThousand.onDown.AddListener(() =>
        {
            if (text_value.text.Length >= 7)
                return;

            _amount *= 10000;
            UpdateText();
            //text_value.text += "0000";
        });

        button_confirm.onDown.AddListener(() =>
        {
            if (text_value.text.Length == 0)
                return;

            EventTransferAmount?.Invoke(_amount);
        });
    }

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_transfer, transform.position);
        text_accountNum.text = FinancialManagement_Training.GetInstance().GetAccountNumString();
    }

    public void OnEnable()
    {
        Reset();
        //text_value.text = string.Empty;
    }

    public void Reset()
    {
        _amount = 0;
        UpdateText();
    }

    private void UpdateText()
    {
        text_value.text = string.Format("{0:N0}", _amount);
    }
}

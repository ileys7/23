using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_SelectBank : ATMControlUIPage
{
    public VRButton[] button_banks;
    public AudioClip audio_selectBank;

    public System.Action<FinancialManagement_Training.BankType> EventSelectedBank;

    public void Start()
    {
        for (int i = 0; i < button_banks.Length; i++)
        {
            FinancialManagement_Training.BankType type = (FinancialManagement_Training.BankType)i;
            button_banks[i].onDown.AddListener(() => EventSelectedBank?.Invoke(type));
        }
    }

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_selectBank, transform.position);
    }
}

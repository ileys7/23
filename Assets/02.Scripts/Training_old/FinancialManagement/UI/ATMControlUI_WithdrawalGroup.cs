using System.Collections;
using UnityEngine;

public class ATMControlUI_WithdrawalGroup : ATMControlUIPage
{
    public VRButton[] button_groups;
    public VRButton button_etc;
    public AudioClip audio_withdrawalGroup;

    public System.Action<int> EventWithdrawAmount;

    private void Start()
    {
        for (int i = 0; i < button_groups.Length; i++)
        {
            int idx = i;
            int value = GroupIndexToValue(idx);
            button_groups[i].onDown.AddListener(() => EventWithdrawAmount?.Invoke(value));
        }

        button_etc.onDown.AddListener(() =>
        {
            ParentUI.ChangePage(ATMControlUI.Page.WithdrawalValue);
        });
    }

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_withdrawalGroup, transform.position);
    }

    private int GroupIndexToValue(int idx)
    {
        switch (idx)
        {
            case 0:
                return 10000;
            case 1:
                return 50000;
            case 2:
                return 100000;
            case 3:
                return 300000;
            case 4:
                return 500000;
            case 5:
                return 1000000;
        }

        return 0;
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_WithdrawalCheck : ATMControlUIPage
{
    public VRButton button_confirm;
    public Text text_value;

    private void Start()
    {
        button_confirm.onDown.AddListener(() => 
        {
            ParentUI.ChangePage(ATMControlUI.Page.IssueReciept);
        });
    }

    public override void Enter()
    {
        text_value.text = (FinancialManagement_Training.GetInstance().Money / 10000).ToString();
    }
}

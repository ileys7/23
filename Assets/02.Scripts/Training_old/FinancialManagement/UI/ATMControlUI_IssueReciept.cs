using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_IssueReciept : ATMControlUIPage
{
    public VRButton button_yes;
    public VRButton button_no;

    public Text text_value;

    public System.Action<bool> EventIssueReciept;

    private void Start()
    {
        button_yes.onDown.AddListener(() =>
        {
            EventIssueReciept?.Invoke(true);            
        });

        button_no.onDown.AddListener(() =>
        {
            EventIssueReciept?.Invoke(false);
        });
    }

    public override void Enter()
    {
        text_value.text = string.Format("{0:N0}", FinancialManagement_Training.GetInstance().Money);
    }
}

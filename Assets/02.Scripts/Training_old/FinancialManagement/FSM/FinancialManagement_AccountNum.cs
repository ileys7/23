using System.Collections;
using UnityEngine;

public class FinancialManagement_AccountNum : FsmState<FinancialManagement_Training>
{

    public override void Enter()
    {
        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.AccountNum);

        ATMControlUI_AccountNum accountNum = Owner.AtmControlUI.GetPage(ATMControlUI.Page.AccountNum) as ATMControlUI_AccountNum;
        accountNum.EventInputAccountNum += OnInputAccountNum;
    }

    public override void Exit()
    {
        ATMControlUI_AccountNum accountNum = Owner.AtmControlUI.GetPage(ATMControlUI.Page.AccountNum) as ATMControlUI_AccountNum;
        accountNum.EventInputAccountNum -= OnInputAccountNum;
    }

    private void OnInputAccountNum(string accountNum)
    {
        if (accountNum == Owner.AccountNum)
        {
            Owner.SetStepResult(4, 1);
            Owner.ChangeState(FinancialManagement_Training.TrainingState.Transfer);
        }
        else
        {
            Owner.SetStepResult(4, 0);
            ATMControlUI_AccountNum accountNumUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.AccountNum) as ATMControlUI_AccountNum;
            accountNumUI.Reset();
        }
    }
}

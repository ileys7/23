using System.Collections;
using UnityEngine;

public class FinancialManagement_SelectBank : FsmState<FinancialManagement_Training>
{
    public override void Enter()
    {
        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.SelectBank);

        ATMControlUI_SelectBank selectBank = Owner.AtmControlUI.GetPage(ATMControlUI.Page.SelectBank) as ATMControlUI_SelectBank;
        selectBank.EventSelectedBank += OnSelectedBank;
    }

    public override void Exit()
    {
        ATMControlUI_SelectBank selectBank = Owner.AtmControlUI.GetPage(ATMControlUI.Page.SelectBank) as ATMControlUI_SelectBank;
        selectBank.EventSelectedBank -= OnSelectedBank;
    }

    private void OnSelectedBank(FinancialManagement_Training.BankType type)
    {
        Debug.Log("OnSelectedBank!!!");

        if (Owner.bank == type)
        {
            Owner.SetStepResult(3, 1);
            Owner.Fsm.ChangeState(FinancialManagement_Training.TrainingState.AccountNum);
        }
        else
        {
            Owner.SetStepResult(3, 0);
        }
    }
}

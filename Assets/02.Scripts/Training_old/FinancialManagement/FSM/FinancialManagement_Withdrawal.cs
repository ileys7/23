using System.Collections;
using UnityEngine;

public class FinancialManagement_Withdrawal : FsmState<FinancialManagement_Training>
{
    public override void Enter()
    {
        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.WithdrawalGroup);

        ATMControlUI_WithdrawalGroup withdrawGroupUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.WithdrawalGroup) as ATMControlUI_WithdrawalGroup;
        withdrawGroupUI.EventWithdrawAmount += OnWithdrawAmount;

        ATMControlUI_WithdrawalValue withdrawValue = Owner.AtmControlUI.GetPage(ATMControlUI.Page.WithdrawalValue) as ATMControlUI_WithdrawalValue;
        withdrawValue.EventWithdrawAmount += OnWithdrawAmount;

        ATMControlUI_IssueReciept issueReciept = Owner.AtmControlUI.GetPage(ATMControlUI.Page.IssueReciept) as ATMControlUI_IssueReciept;
        issueReciept.EventIssueReciept += OnIssueReciept;
    }

    public override void Exit()
    {
        ATMControlUI_WithdrawalGroup withdrawGroupUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.WithdrawalGroup) as ATMControlUI_WithdrawalGroup;
        withdrawGroupUI.EventWithdrawAmount -= OnWithdrawAmount;

        ATMControlUI_WithdrawalValue withdrawValue = Owner.AtmControlUI.GetPage(ATMControlUI.Page.WithdrawalValue) as ATMControlUI_WithdrawalValue;
        withdrawValue.EventWithdrawAmount -= OnWithdrawAmount;

        ATMControlUI_IssueReciept issueReciept = Owner.AtmControlUI.GetPage(ATMControlUI.Page.IssueReciept) as ATMControlUI_IssueReciept;
        issueReciept.EventIssueReciept -= OnIssueReciept;
    }

    private void OnWithdrawAmount(int amount)
    {
        if (!Owner.IsProgressQuestion)
            return;

        if (Owner.Money == amount)
        {
            Owner.SetStepResult(3, 3);
            Owner.AtmControlUI.ChangePage(ATMControlUI.Page.WithdrawalCheck);
        }
        else
        {
            Owner.SetStepResult(3, 0);
            ATMControlUI_WithdrawalValue withdrawValue = Owner.AtmControlUI.GetPage(ATMControlUI.Page.WithdrawalValue) as ATMControlUI_WithdrawalValue;
            withdrawValue.ResetValue();
        }

        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Hard)
            Owner.SetDifficultyMessage(true, true);
    }

    private void OnIssueReciept(bool issue)
    {
        FinancialManagement_Training.GetInstance().IsIssueReciept = issue;
        Owner.Fsm.ChangeState(FinancialManagement_Training.TrainingState.ReturnObject);
    }
}

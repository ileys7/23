using System.Collections;
using UnityEngine;
using UniRx;

public class FinancialManagement_SelectType : FsmState<FinancialManagement_Training>
{

    public override void Enter()
    {
        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.SelectType);

        ATMControlUI_SelectType selectTypeUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.SelectType) as ATMControlUI_SelectType;
        selectTypeUI.button_withdraw.onDown.AddListener(OnWithdrawDown);
        selectTypeUI.button_transfer.onDown.AddListener(OnTransferDown);

        // 튜토리얼
        Owner.UiTutorial.OpenTutorial(UI_FinancialTutorial.TutorialType.Click);
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
        {
            Owner.UiTutorial.Close();
        }).AddTo(Owner);
    }

    public override void Exit()
    {
        ATMControlUI_SelectType selectTypeUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.SelectType) as ATMControlUI_SelectType;
        selectTypeUI.button_withdraw.onDown.RemoveListener(OnWithdrawDown);
        selectTypeUI.button_transfer.onDown.RemoveListener(OnTransferDown);
    }

    private void OnWithdrawDown()
    {
        if (!Owner.IsProgressQuestion)
            return;

        if (Owner.questionType == FinancialManagement_Training.QuestionType.Withdraw)
        {
            Owner.SetStepResult(1, 1);
            FinancialManagement_Training.GetInstance().Fsm.ChangeState(FinancialManagement_Training.TrainingState.Password);
        }
        else
        {
            Owner.SetStepResult(1, 0);
        }
    }

    private void OnTransferDown()
    {
        if (!Owner.IsProgressQuestion)
            return;

        if (Owner.questionType == FinancialManagement_Training.QuestionType.Transfer)
        {
            Owner.SetStepResult(1, 1);
            FinancialManagement_Training.GetInstance().Fsm.ChangeState(FinancialManagement_Training.TrainingState.Password);
        }
        else
        {
            Owner.SetStepResult(1, 0);
        }
    }
}

using System.Collections;
using UnityEngine;

public class FinancialManagement_Password : FsmState<FinancialManagement_Training>
{
    public override void Enter()
    {
        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.Password);

        ATMControlUI_Password passwordUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.Password) as ATMControlUI_Password;
        passwordUI.EventInputPassword += OnInputPassword;
    }

    public override void Exit()
    {
        ATMControlUI_Password passwordUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.Password) as ATMControlUI_Password;
        passwordUI.EventInputPassword -= OnInputPassword;
    }

    private void OnInputPassword(string password)
    {
        if (!Owner.IsProgressQuestion)
            return;

        if (Owner.Password == password)
        {
            if (Owner.questionType == FinancialManagement_Training.QuestionType.Withdraw)
            {
                Owner.SetStepResult(2, 1);
                FinancialManagement_Training.GetInstance().Fsm.ChangeState(FinancialManagement_Training.TrainingState.Withdrawal);
            }
            else
            {
                Owner.SetStepResult(2, 1);
                FinancialManagement_Training.GetInstance().Fsm.ChangeState(FinancialManagement_Training.TrainingState.SelectBank);
            }
        }
        else
        {
            Owner.SetStepResult(2, 0);
            ATMControlUI_Password passwordUI = Owner.AtmControlUI.GetPage(ATMControlUI.Page.Password) as ATMControlUI_Password;
            passwordUI.ResetPassword();
        }

        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Hard)
            Owner.SetDifficultyMessage(true, false);
    }
}

using System.Collections;
using UnityEngine;

public class FinancialManagement_Transfer : FsmState<FinancialManagement_Training>
{
    public override void Enter()
    {
        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.TransferAmount);

        ATMControlUI_TransferAmount transferAmount = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferAmount) as ATMControlUI_TransferAmount;
        transferAmount.EventTransferAmount += OnTransferAmount;

        ATMControlUI_TransferWarning transferWarning = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferWarning) as ATMControlUI_TransferWarning;
        transferWarning.EventWarningClickButton += OnWarining;

        ATMControlUI_TransferReciept transferReciept = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferReciept) as ATMControlUI_TransferReciept;
        transferReciept.EventEndReciept += OnEndReciept;
    }

    public override void Exit()
    {
        ATMControlUI_TransferAmount transferAmount = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferAmount) as ATMControlUI_TransferAmount;
        transferAmount.EventTransferAmount -= OnTransferAmount;

        ATMControlUI_TransferWarning transferWarning = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferWarning) as ATMControlUI_TransferWarning;
        transferWarning.EventWarningClickButton -= OnWarining;

        ATMControlUI_TransferReciept transferReciept = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferReciept) as ATMControlUI_TransferReciept;
        transferReciept.EventEndReciept -= OnEndReciept;
    }

    private void OnTransferAmount(int amount)
    {
        if (!Owner.IsProgressQuestion)
            return;

        if (Owner.Money == amount)
        {
            Owner.SetStepResult(5, 3);
            Owner.AtmControlUI.ChangePage(ATMControlUI.Page.TransferWarning);
        }
        else
        {
            Owner.SetStepResult(5, 0);
            ATMControlUI_TransferAmount transferAmount = Owner.AtmControlUI.GetPage(ATMControlUI.Page.TransferAmount) as ATMControlUI_TransferAmount;
            transferAmount.Reset();
        }

        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Hard)
            Owner.SetDifficultyMessage(true, true);
    }

    private void OnWarining(bool yes)
    {
        if (yes)
        {
            //Owner.SetTrainingResult(false);
        }
        else
        {
            Owner.AtmControlUI.ChangePage(ATMControlUI.Page.TransferReciept);
        }
    }

    private void OnEndReciept()
    {
        Owner.Fsm.ChangeState(FinancialManagement_Training.TrainingState.TransferEnd);
    }
}

using System.Collections;
using UnityEngine;
using UniRx;

public class FinancialManagement_ReturnObject : FsmState<FinancialManagement_Training>
{
    private bool _grabbedFinancialObject;
    private bool _grabbedReciept;
    private bool _end;

    private SerialDisposable _grabDisposable = new SerialDisposable();

    public override void Enter()
    {
        _grabbedFinancialObject = false;
        _grabbedReciept = false;
        _end = false;

        Owner.AtmControlUI.ChangePage(ATMControlUI.Page.ReturnObject);

        Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ => 
        {
            Owner.PlayReturnObject(OnCompleteReturnObject);   
        }).AddTo(Owner);

        if (FinancialManagement_Training.GetInstance().transactionType == FinancialManagement_Training.TransactionType.Card)
            Owner.CardObject.EventBeginGrab += OnGrabObject;
        else if (FinancialManagement_Training.GetInstance().transactionType == FinancialManagement_Training.TransactionType.Passbook)
            Owner.PassbookObject.EventBeginGrab += OnGrabObject;

        Owner.RecieptObject.EventBeginGrab += OnGrabObject;
    }

    public override void Exit()
    {
        if (FinancialManagement_Training.GetInstance().transactionType == FinancialManagement_Training.TransactionType.Card)
            Owner.CardObject.EventBeginGrab -= OnGrabObject;
        else if (FinancialManagement_Training.GetInstance().transactionType == FinancialManagement_Training.TransactionType.Passbook)
            Owner.PassbookObject.EventBeginGrab -= OnGrabObject;

        Owner.RecieptObject.EventBeginGrab -= OnGrabObject;
    }

    private void OnCompleteReturnObject()
    {
        _grabDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(20f)).Subscribe(_ =>
        {
            if (!IsAllGrabbed())
                Owner.SetStepResult(4, 0);
        }).AddTo(Owner);
    }

    private bool IsAllGrabbed()
    {
        if (!_grabbedFinancialObject)
            return false;

        if (Owner.IsIssueReciept && !_grabbedReciept)
            return false;

        return true;
    }

    private void OnGrabObject(TrainingObject obj)
    {
        if (obj == Owner.CardObject)
        {
            _grabbedFinancialObject = true;
        }
        else if (obj == Owner.PassbookObject)
        {
            _grabbedFinancialObject = true;
        }
        else if (obj == Owner.RecieptObject)
        {
            _grabbedReciept = true;
        }

        if (!_end && IsAllGrabbed())
        {
            _end = true;
            _grabDisposable.Disposable = null;
            Owner.SetStepResult(4, 2);
            Owner.Fsm.ChangeState(FinancialManagement_Training.TrainingState.TakeMoney);
        }
    }
}

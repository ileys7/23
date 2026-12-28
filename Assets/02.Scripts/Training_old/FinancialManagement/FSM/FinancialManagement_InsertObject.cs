using System.Collections;
using UnityEngine;
using UniRx;

public class FinancialManagement_InsertObject : FsmState<FinancialManagement_Training>
{
    public override void Enter()
    {
        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Hard)
        {
            Owner.SetDifficultyMessage(false, false);
        }
           
        Owner.SetStartInsertObject();

        Owner.CardTrigger.EventTriggerEnter += OnTriggerEnter;
        Owner.PassbookTrigger.EventTriggerEnter += OnTriggerEnter;

        Owner.CardObject.EventEndGrab += OnGrabEnd;
        Owner.PassbookObject.EventEndGrab += OnGrabEnd;

        // 튜토리얼
        Owner.UiTutorial.OpenTutorial(UI_FinancialTutorial.TutorialType.Grab);
        Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ => 
        {
            Owner.UiTutorial.Close();
        }).AddTo(Owner);
    }

    public override void Exit()
    {
        Owner.CardTrigger.EventTriggerEnter -= OnTriggerEnter;
        Owner.PassbookTrigger.EventTriggerEnter -= OnTriggerEnter;

        Owner.CardObject.EventEndGrab -= OnGrabEnd;
        Owner.PassbookObject.EventEndGrab -= OnGrabEnd;
    }

    private void OnTriggerEnter(FinancialTrigger trigger, Collider collider)
    {
        TrainingResult result = Owner.CheckTriggerFinancialObject(trigger, collider);
        if (result == TrainingResult.Success)
        {
            Owner.SetVisibleFinancialObject(false);

            // 카드 통장 삽입동작
            TrainingObject obj = collider.GetComponent<TrainingObject>();
            if (obj.isGrabbed)
                obj.GrabEnd(Vector3.zero, Vector3.zero);

            Owner.SetStepResult(0, 1);
            Owner.PlayInsertObject(() => Owner.Fsm.ChangeState(FinancialManagement_Training.TrainingState.SelectType));
        }
        else if (result == TrainingResult.Fail)
        {
            Owner.SetStepResult(0, 0);
            Owner.SetStartInsertObject();
        }
    }

    private void OnGrabEnd(TrainingObject obj)
    {
        obj.ResetTransform();
    }
}

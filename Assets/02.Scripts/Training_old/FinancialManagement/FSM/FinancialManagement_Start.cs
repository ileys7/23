using System.Collections;
using UnityEngine;
using UniRx;

public class FinancialManagement_Start : FsmState<FinancialManagement_Training>
{
    public override void Enter()
    {
        Owner.SetQuestionMessage();

        float delayTime = 5f;
        if (TrainingManager_old.Instance.TrainingDifficulty == TrainingDifficulty.Hard)
        {
            delayTime = Owner.RememberTime;
        }

        // 일정시간후 다음 단계로
        Observable.Timer(System.TimeSpan.FromSeconds(delayTime)).Subscribe(_ =>
        {
            Owner.Fsm.ChangeState(FinancialManagement_Training.TrainingState.InsertObject);
        }).AddTo(Owner);
    }
}

using System.Collections;
using UnityEngine;
using UniRx;

public class MealPreparation_Start : FsmState<MealPreparation_Training>
{
    public override void Enter()
    {
        Owner.SetQuestionMessage();

        // 일정시간후 다음 단계로
        Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ =>
        {
            Owner.Fsm.ChangeState(MealPreparation_Training.TrainingState.ContainIngredients);
        }).AddTo(Owner);
    }
}

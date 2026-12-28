using System.Collections;
using UnityEngine;
using UniRx;

public class MealPreparation_ContainIngredients : FsmState<MealPreparation_Training>
{
    private int _ingredientCount;

    public override void Enter()
    {
        _ingredientCount = 0;
        Owner.FryingPanTrigger.EventTriggerEnter += OnTriggerEnter;
        Owner.BowlTrigger.EventTriggerEnter += OnTriggerEnter;
        Owner.PotTrigger.EventTriggerEnter += OnTriggerEnter;

        Owner.PlayDoorOpenVoice();
    }

    public override void Exit()
    {
        Owner.FryingPanTrigger.EventTriggerEnter -= OnTriggerEnter;
        Owner.BowlTrigger.EventTriggerEnter -= OnTriggerEnter;
        Owner.PotTrigger.EventTriggerEnter -= OnTriggerEnter;
    }

    private void OnTriggerEnter(FinancialTrigger trigger, Collider collider)
    {
        int ingredientScore = Owner.GetIngredientScore();
        TrainingObject trainingObject = collider.GetComponent<TrainingObject>();
        TrainingResult result = Owner.CheckTriggerIngredientObject(trigger, trainingObject);
        if (result == TrainingResult.Success)
        {
            Owner.SetStepResult(_ingredientCount, ingredientScore);
            trainingObject.gameObject.SetActive(false);
            
            if (_ingredientCount == 0)
                Owner.PlayCookingSound();

            _ingredientCount++;
        }
        else if (result == TrainingResult.Fail)
        {
            Owner.SetStepResult(_ingredientCount, 0);
            Rigidbody rigidbody = trainingObject.GetComponent<Rigidbody>();
            rigidbody.isKinematic = true;
            trainingObject.ResetTransform();
        }

        if (Owner.QuestionIngredientList.Count == 0)
            Owner.EndQuestion();
    }
}

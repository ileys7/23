using System.Collections;
using UnityEngine;
using UniRx;

public class FinancialManagement_TakeMoney : FsmState<FinancialManagement_Training>
{
    private float _curTime;
    private Vector3 _moneyStartPos;
    private bool _progress;

    public override void Enter()
    {
        _progress = false;

        Owner.MoneyObject.ResetTransform();
        _moneyStartPos = Owner.MoneyObject.transform.position;

        Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            _progress = true;
            Owner.SetVisibleFinancialObject(false);
            Owner.RecieptObject.gameObject.SetActive(false);
            Owner.PlayMoneyCover(true);
            Owner.MoneyObject.gameObject.SetActive(true);
            float scale = 2f * ((float)Mathf.Max(1, Owner.Money / 10000) / 100f);
            Owner.MoneyObject.transform.localScale = new Vector3(1.2f, scale, 1.2f);
            Owner.PlaySound(Owner.audio_cashOut);
            Owner.PlayWarningSound();
            Owner.AtmLed.TurnOnLed();
        }).AddTo(Owner);

        _curTime = 0f;
    }

    public override void Update()
    {
        if (!_progress)
            return;

        if (Vector3.Distance(_moneyStartPos, Owner.MoneyObject.transform.position) > 0.1f)
        {
            _progress = false;
            Owner.StopWarnigSound();
            Owner.AtmLed.TurnOffLed();
            Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
            {
                Owner.AtmControlUI.ChangePage(ATMControlUI.Page.End);
                Owner.SetStepResult(5, 2);
                Owner.EndQuestion();

                Owner.PlayMoneyCover(false);
            }).AddTo(Owner);
        }

        _curTime += Time.deltaTime;

        if (_curTime > 20f)
        {
            _progress = false;
            Owner.SetStepResult(5, 0);
            Owner.EndQuestion();

            Owner.PlayMoneyCover(false);
            Owner.StopWarnigSound();
            Owner.AtmLed.TurnOffLed();
        }
    }

}

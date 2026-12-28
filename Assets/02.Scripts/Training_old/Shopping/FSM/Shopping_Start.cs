using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Shopping_Start : FsmState<Shopping_Training>
{
    public override void Enter()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(2f)).Subscribe(_ =>
        {
            //Owner.CloseGuideUI();
            Owner.VisibleUI(true);
            Owner.PlaySound(Owner.audio_moveVoice);
            //Owner.Fsm.ChangeState(Shopping_Training.TrainingState.Shopping);
        }).AddTo(Owner);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class Shopping_CheckOut : FsmState<Shopping_Training>
{
    public override void Enter()
    {
        // 이동
        Owner.MoveCheckOut();
        Owner.uiMarketMove.gameObject.SetActive(false);

        // 물건이 하나도 없다면 바로 종료
        if (Owner.BasketObject.ObjectList.Count == 0)
        {
            Observable.Timer(System.TimeSpan.FromSeconds(2f)).Subscribe(_ =>
            {
                Owner.ExcuteTrainingResult();
            }).AddTo(Owner);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shopping_Shopping : FsmState<Shopping_Training>
{
    public override void Enter()
    {
        Owner.CloseGuideUI();
        Owner.ActiveBasketObject(true);
        Owner.uiMarketMove.SetActiveCheckOutButton(true);
    }
}

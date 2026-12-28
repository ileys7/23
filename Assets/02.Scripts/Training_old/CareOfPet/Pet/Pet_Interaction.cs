using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet_Interaction : FsmState<Pet>
{
    public override void Enter()
    {
        if (Owner.InteractionHead)
        {
            Owner.ChangeAnimation(Pet.EAnimState.Shake);
        }
        else if (Owner.InteractionMouth)
        {
            Owner.ChangeAnimation(Pet.EAnimState.Bark1);
        }
        else if (Owner.InteractionLeftLeg)
        {
            Owner.ChangeAnimation(Pet.EAnimState.FootL);
        }
        else if (Owner.InteractionRightLeg)
        {
            Owner.ChangeAnimation(Pet.EAnimState.FootR);
        }
    }

    public override void Exit()
    {
        Owner.ResetInteraction();
    }

    public override void Update()
    {
        if (Owner.IsEndAnimation())
        {
            Owner.ChangeState(Pet.EState.Idle);
        }
    }
}

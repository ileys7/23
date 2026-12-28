using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet_Eat : FsmState<Pet>
{
    private const float RESET_MOVE_TIME = 10f;

    private enum EEatState
    {
        Move,
        Eat
    }

    private EEatState _curState;
    private FeedItem _target;

    public override void Enter()
    {
        if (Owner.TargetFeed == null)
        {
            Owner.ChangeState(Pet.EState.Idle);
            return;
        }

        ChangeEatState(EEatState.Move);
    }

    public override void Update()
    {
        switch (_curState)
        {
            case EEatState.Eat:
                if (Owner.IsEndAnimation())
                {
                    Owner.EatTargetFeed();

                    // 연속으로 먹을것인지에 대한 판단
                    if (Random.Range(0, 2) == 0)
                    {
                        Owner.FindTargetFeedItem();
                        if (Owner.TargetFeed == null)
                        {
                            Owner.ChangeState(Pet.EState.Idle);
                        }
                        else
                        {
                            ChangeEatState(EEatState.Move);
                        }
                    }
                    else
                    {
                        Owner.ChangeState(Pet.EState.Idle);
                    }
                }
                break;
            //case EEatState.Move:
            //    _curMoveTime += Time.deltaTime;

            //    if (Owner.TargetFeed == null)
            //    {
            //        Owner.ChangeState(Pet.EState.Idle);
            //        return;
            //    }

            //    if (!Owner.UpdateMoveToTarget(Owner.TargetFeed.transform.position, Pet.MOVE_WALK_SPEED, Pet.EAT_DISTANCE) || _curMoveTime >= RESET_MOVE_TIME)
            //    {
            //        //// 거리가 멀다면 Idle
            //        //if (Vector3.Distance(Owner.TargetFeed.transform.position, Owner.transform.position) > Pet.EAT_DISTANCE + 0.05)
            //        //    Owner.ChangeAnimation(Pet.EAnimState.Idle);
            //        //else
            //         ChangeEatState(EEatState.Eat);
            //    }
            //    break;
        }
    }

    private void ChangeEatState(EEatState state)
    {
        switch (state)
        {
            case EEatState.Move:
                Owner.ChangeAnimation(Pet.EAnimState.Walk);
                Owner.MoveToPosition(Pet.EMoveState.Mouth, Owner.TargetFeed.transform.position, Owner.walkSpeed, OnMoveEnd);
                break;
            case EEatState.Eat:
                Owner.ChangeAnimation(Pet.EAnimState.Eat);
                break;
        }
        _curState = state;
    }

    private void OnMoveEnd(bool arrived)
    {
        ChangeEatState(EEatState.Eat);
    }

}

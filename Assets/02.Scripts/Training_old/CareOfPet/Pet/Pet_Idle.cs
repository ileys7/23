using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet_Idle : FsmState<Pet>
{
    private enum IdleState
    {
        Idle,
        Stretching
    }

    private IdleState _curState;
    private float _curTime;
    private float _idleTime;

    public override void Enter()
    {
        Owner.MoveStop();

        if (Random.Range(0, 50) == 0)
        {
            _curState = IdleState.Stretching;
            Owner.ChangeAnimation(Pet.EAnimState.Stretching);
        }
        else
        {
            _curState = IdleState.Idle;
            _curTime = 0f;
            _idleTime = 0f;


            _idleTime = Random.Range(1f, 3f);
            Owner.ChangeAnimation(Pet.EAnimState.Idle);
        }
    }

    public override void Update()
    {
        if (Owner.SetResponseObject())
            return;

        if (Owner.SetInteraction())
            return;

        if (_curState == IdleState.Stretching)
        {
            if (Owner.IsEndAnimation())
                Owner.ChangeRandomState();
        }
        else
        {
            _curTime += Time.deltaTime;

            if (_curTime > _idleTime)
            {
                _curTime = 0f;
                Owner.ChangeRandomState();
            }
        }
    }
}

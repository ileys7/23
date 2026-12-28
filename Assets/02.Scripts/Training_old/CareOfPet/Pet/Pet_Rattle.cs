using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet_Rattle : FsmState<Pet>
{
    private float _curTime;
    private float _idleTime;
    private bool _moveEnd;
    private int _animState;

    public override void Enter()
    {
        Owner.ChangeAnimation(Pet.EAnimState.Run);
        Owner.MoveToPosition(Pet.EMoveState.Body, CareOfPet_Training.GetInstance().PlayerPetTrans.position, Owner.runSpeed, OnMoveEnd);

        _curTime = 0f;
        _idleTime = Random.Range(5f, 10f);
        _moveEnd = false;
    }

    public override void Update()
    {
        if (!_moveEnd)
            return;

        _curTime += Time.deltaTime;

        if (_curTime >= _idleTime)
        {
            Owner.ChangeRandomState();
            return;
        }

        if (Owner.SetResponseObject())
            return;

        if (Owner.SetInteraction())
            return;

        if (Owner.IsEndAnimation())
        {
            if (_animState == 2)
                ChangeAnimation(3);
            else
                ChangeAnimation(Random.Range(0, 4));
        }
    }

    private void OnMoveEnd(bool arrived)
    {
        _moveEnd = true;
        Owner.LookPlayer();

        _animState = Random.Range(0, 4);
        ChangeAnimation(_animState);
    }

    private void ChangeAnimation(int state)
    {
        switch (state)
        {
            case 0:
                Owner.ChangeAnimation(Pet.EAnimState.Idle);
                break;
            case 1:
                Owner.ChangeAnimation(Pet.EAnimState.Tail);
                break;
            case 2:
                Owner.ChangeAnimation(Pet.EAnimState.Sit);
                break;
            case 3:
                Owner.ChangeAnimation(Pet.EAnimState.SitIdle);
                break;
            default:
                Debug.LogError("존재하지않는 상태");
                break;
        }

        _animState = state;
    }
}

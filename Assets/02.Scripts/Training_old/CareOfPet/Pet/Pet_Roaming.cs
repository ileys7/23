using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet_Roaming : FsmState<Pet>
{
    private const float MOVE_END_TIME = 5f;

    private Vector3 _targetPos;
    private float _moveSpeed;
    private float _reponseObjTime;

    public override void Enter()
    {
        _targetPos = CareOfPet_Training.GetInstance().GetRandomMovePosition();

        float speed = 0f;
        if (Random.Range(0, 2) == 0)
        {
            speed = Owner.walkSpeed;
            Owner.ChangeAnimation(Pet.EAnimState.Walk);
        }
        else
        {
            speed = Owner.runSpeed;
            Owner.ChangeAnimation(Pet.EAnimState.Run);
        }

        if (!Owner.MoveToPosition(Pet.EMoveState.Body, _targetPos, speed, OnMoveEnd))
        {
            Owner.ChangeState(Pet.EState.Idle);
            return;
        }
    }

    public override void Update()
    {
        if (_reponseObjTime + 5f < Time.time && Owner.SetResponseObject())
        {
            _reponseObjTime = Time.time;
            return;
        }

        //if (Owner.navMeshAgent.isStopped)
        //{
        //    Owner.ChangeState(Pet.EState.Idle);
        //}

        //if (!Owner.UpdateMoveToTarget(_targetPos, _moveSpeed, 0.2f))
        //{
        //    Owner.ChangeState(Pet.EState.Idle);
        //}

        //_curMoveTime += Time.deltaTime;
        //if (_curMoveTime >= MOVE_END_TIME)
        //{
        //    Owner.ChangeState(Pet.EState.Idle);
        //}
    }

    public override void OnDrawGizmos()
    {
        Gizmos.DrawSphere(_targetPos, 0.2f);
    }

    private void OnMoveEnd(bool arrived)
    {
        Debug.Log("MOVE END");
        Owner.ChangeState(Pet.EState.Idle);
    }
}

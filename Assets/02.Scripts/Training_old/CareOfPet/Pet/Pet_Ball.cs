using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class Pet_Ball : FsmState<Pet>
{
    private const float END_GRAB_MOVE_TIME = 1f;
    private const float RESET_MOVE_TIME = 15f;

    private enum EBallState
    {
        Wait,
        MoveToPlayer,
        MoveToBall,
        PickUp,
        ReturnToPlayer,
        PutDown
    }

    private EBallState _curState;
    private bool _grabbed;
    private float _endGrabTime;
    private bool _moveToBall;
    private float _curMoveTime;

    private TrainingObject _ball;
    private BallObject _ballObj;
    private PetObject _ballPetObj;

    public override void Enter()
    {
        _ball = CareOfPet_Training.GetInstance().Ball;
        _ballPetObj = CareOfPet_Training.GetInstance().Ball.GetComponent<PetObject>();
        _ballObj = _ball.GetComponent<BallObject>();

        // 플레이어가 공을들고있으면 플레이어 앞으로, 아니면 공을 잡으러간다
        _grabbed = _ball.isGrabbed;
        if (_grabbed)
        {
            _moveToBall = false;
            ChangeBallState(EBallState.MoveToPlayer);
        }
        else
        {
            _moveToBall = true;
            ChangeBallState(EBallState.MoveToBall);
        }

        _endGrabTime = 0f;
        _curMoveTime = 0f;
    }

    public override void Update()
    {
        // 던지고 난후 시간 체크
        if (_grabbed && !_ball.isGrabbed)
        {
            _endGrabTime += Time.deltaTime;

            if (_endGrabTime >= END_GRAB_MOVE_TIME)
            {
                _moveToBall = true;
                _grabbed = false;
            }
        }

        // 공을 바구니에 다시넣은상태라면 다른상태로
        if (_ballPetObj.IsInsideBasket)
        {
            Owner.ChangeRandomState();
            return;
        }

        // 공을 던졌는데 개가잡기전에 다시잡는다면 다른상태로
        if (_moveToBall && _ball.isGrabbed)
        {
            Owner.ChangeRandomState();
            return;
        }

        switch (_curState)
        {
            case EBallState.Wait:
                if (_moveToBall)
                {
                    ChangeBallState(EBallState.MoveToBall);
                    return;
                }
                else
                {
                    if (Owner.IsEndAnimation())
                        ChangeBallState(EBallState.Wait);
                }
                break;
            case EBallState.PickUp:
                if (Owner.IsEndAnimation())
                {
                    ChangeBallState(EBallState.ReturnToPlayer);
                }
                break;
            case EBallState.PutDown:
                if (Owner.IsEndAnimation())
                {
                    _ball.ResetTransform();
                    Owner.ChangeState(Pet.EState.Idle);
                }
                break;
            case EBallState.MoveToBall:
                Vector3 mouthPos = Owner.mouthTrans.position;
                Vector3 ballPos = _ball.transform.position;
                mouthPos.y = 0f;
                ballPos.y = 0f;

                if (Vector3.Distance(mouthPos, ballPos) > 0.15f)
                {
                    Owner.MoveToPosition(Pet.EMoveState.Mouth, _ball.transform.position, Owner.runSpeed, OnMoveEnd);
                }
                else
                {
                    _ball.rigidbody.linearVelocity = Vector3.zero;
                    Owner.MoveStop();
                    OnMoveEnd(true);
                    return;
                }

                // 일정시간 지나도 공을 못잡는 상황이라면 다른상태로, 공리셋
                _curMoveTime += Time.fixedDeltaTime;
                if (_curMoveTime >= RESET_MOVE_TIME)
                {
                    Owner.ChangeRandomState();
                    _ball.ResetTransform();
                }
                break;
        }
    }

    private void ChangeBallState(EBallState state)
    {
        switch (state)
        {
            case EBallState.Wait:
                if (Random.Range(0, 5) == 0)
                    Owner.ChangeAnimation(Pet.EAnimState.Bark2);
                else
                    Owner.ChangeAnimation(Pet.EAnimState.Tail);
                break;
            case EBallState.MoveToPlayer:
                Owner.MoveToPosition(Pet.EMoveState.Body, CareOfPet_Training.GetInstance().PlayerPetTrans.position, Owner.runSpeed, OnMoveEnd);
                Owner.ChangeAnimation(Pet.EAnimState.Run);
                break;
            case EBallState.MoveToBall:
                Owner.MoveToPosition(Pet.EMoveState.Mouth, _ball.transform.position, Owner.runSpeed, OnMoveEnd);
                Owner.ChangeAnimation(Pet.EAnimState.Run);
                break;
            case EBallState.ReturnToPlayer:
                Owner.MoveToPosition(Pet.EMoveState.Body, CareOfPet_Training.GetInstance().PlayerPetTrans.position, Owner.runSpeed, OnMoveEnd);
                Owner.ChangeAnimation(Pet.EAnimState.BiteRun);
                Owner.PlaySound(Owner.audio_moveToBall);
                break;
            case EBallState.PickUp:
                Owner.ChangeAnimation(Pet.EAnimState.Bite);
                Owner.SetBiteObject(_ball);
                break;
            case EBallState.PutDown:
                Owner.ChangeAnimation(Pet.EAnimState.Put);
                break;
        }

        _curState = state;
    }

    private void OnMoveEnd(bool arrived)
    {
        switch (_curState)
        {
            case EBallState.MoveToPlayer:
                Owner.LookPlayer();
                ChangeBallState(EBallState.Wait);
                break;
            case EBallState.MoveToBall:
                ChangeBallState(EBallState.PickUp);
                break;
            case EBallState.ReturnToPlayer:
                Owner.LookPlayer();
                ChangeBallState(EBallState.PutDown);
                break;
        }
    }
}

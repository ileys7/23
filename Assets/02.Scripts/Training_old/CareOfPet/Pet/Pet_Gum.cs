using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet_Gum : FsmState<Pet>
{
    private const float RESET_MOVE_TIME = 10f;
    private const float BITE_TIME = 5f;

    private enum EGumState
    {
        MoveToGum,
        Sit,
        Crawl,
        CrawlBite,
        StandUp,
    }

    private TrainingObject _gum;
    private PetObject _gumPetObj;
    private EGumState _curState;
    private float _curBiteTime;

    public override void Enter()
    {
        _gum = CareOfPet_Training.GetInstance().Gum;
        _gumPetObj = CareOfPet_Training.GetInstance().Gum.GetComponent<PetObject>();
        ChangeGumState(EGumState.MoveToGum);
        _curBiteTime = 0f;
    }

    public override void Update()
    {
        // 바구니에 다시넣거나 잡고있다면 다른상태로
        if (_gumPetObj.IsInsideBasket || _gum.isGrabbed)
        {
            Owner.ChangeRandomState();
            return;
        }

        switch (_curState)
        {
            //case EGumState.MoveToGum:
            //    if (!Owner.UpdateMoveToTarget(_gum.transform.position, Pet.MOVE_RUN_SPEED, 0.25f))
            //    {
            //        ChangeGumState(EGumState.Sit);
            //        return;
            //    }
            //    // 일정시간 지나도 못잡는 상황이라면 다른상태로
            //    _curMoveTime += Time.fixedDeltaTime;
            //    if (_curMoveTime >= RESET_MOVE_TIME)
            //    {
            //        Owner.ChangeRandomState();
            //        _gum.ResetTransform();
            //    }
            //    break;
            case EGumState.Sit:
                if (Owner.IsEndAnimation())
                    ChangeGumState(EGumState.Crawl);
                break;
            case EGumState.Crawl:
                if (Owner.IsEndAnimation())
                    ChangeGumState(EGumState.CrawlBite);
                break;
            case EGumState.CrawlBite:
                _curBiteTime += Time.deltaTime;

                if (_curBiteTime >= BITE_TIME)
                {
                    ChangeGumState(EGumState.StandUp);
                }
                break;
            case EGumState.StandUp:
                if (Owner.IsEndAnimation())
                    Owner.ChangeState(Pet.EState.Idle);
                break;
        }
    }

    private void ChangeGumState(EGumState state)
    {
        switch (state)
        {
            case EGumState.MoveToGum:
                if (!Owner.MoveToPosition(Pet.EMoveState.Mouth, _gum.transform.position, Owner.runSpeed, OnMoveEnd))
                {
                    _gum.ResetTransform();
                    Owner.ChangeRandomState();
                }
                else
                    Owner.ChangeAnimation(Pet.EAnimState.Run);
                break;
            case EGumState.Sit:
                Owner.ChangeAnimation(Pet.EAnimState.Sit);
                break;
            case EGumState.Crawl:
                Owner.ChangeAnimation(Pet.EAnimState.Crawl);
                break;
            case EGumState.CrawlBite:
                Owner.PlaySound(Owner.audio_eatGum);
                Owner.ChangeAnimation(Pet.EAnimState.CrawlBite);
                break;
            case EGumState.StandUp:
                Owner.ChangeAnimation(Pet.EAnimState.StandUp);
                break;
        }

        _curState = state;
    }

    private void OnMoveEnd(bool arrived)
    {
        ChangeGumState(EGumState.Sit);
    }
}

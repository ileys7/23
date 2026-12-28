using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class CommunityMobility_WaitBus : FsmState<CommunityMobility_Training>
{
    public enum EWaitBusState
    {
        MOVE_TO_STATION,
        WAIT_STATION,
        MOVE_TO_NEXT,
    }

    private EWaitBusState _curState;
    private int _curBusIndex;
    private AudioSource _bgm;
    
    private UI_TakeBus _uiTakeBus;

    public override void Enter()
    {
        if (_uiTakeBus == null)
            _uiTakeBus = GameObject.FindObjectOfType<UI_TakeBus>(true);

        _curBusIndex = 0;
        ChangeWaitBusState(EWaitBusState.MOVE_TO_STATION);

        if (Owner.OutBusBGM != null)
        {
            _bgm = SoundManager.Instance.PlaySoundLoop(Owner.OutBusBGM, Owner.PlayerController.transform.position);
        }
    }

    public override void Exit()
    {
        UI_TextPopup.Instance.Close();
        Object.Destroy(_bgm);
    }

    private void ChangeWaitBusState(EWaitBusState state)
    {
        switch (state)
        {
            case EWaitBusState.MOVE_TO_STATION:
                Owner.InitBus(Owner.QuestionBusInfoList[_curBusIndex]);
                Owner.CurBus.MovoToPosition(Owner.BusStopPos.transform.position, 10f, 0f, OnCompleteMove);
                break;
            case EWaitBusState.WAIT_STATION:
                Owner.CurBus.OpenDoor();
                Owner.CurBus.driver.SetAnimation(Driver.EAnimState.Stop);
                // 타기, 보내기 UI
                Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ => 
                {
                    _uiTakeBus.Open(OnTakeBus, OnPassBus);
                }).AddTo(Owner);
                break;
            case EWaitBusState.MOVE_TO_NEXT:
                Owner.CurBus.CloseDoor();
                Owner.CurBus.MovoToPosition(Owner.BusEndPos.transform.position, 10f, 2f, OnCompleteMove);
                break;
        }

        _curState = state;
    }

    private void OnCompleteMove()
    {
        switch (_curState)
        {
            case EWaitBusState.MOVE_TO_STATION:
                ChangeWaitBusState(EWaitBusState.WAIT_STATION);
                break;
            case EWaitBusState.MOVE_TO_NEXT:
                // 다음버스
                _curBusIndex = (_curBusIndex + 1) % Owner.QuestionBusInfoList.Count;
                ChangeWaitBusState(EWaitBusState.MOVE_TO_STATION);
                break;
        }
    }

    private void OnTakeBus()
    {
        if (Owner.AnswerBusInfo == Owner.CurBus.Data)
        {
            _uiTakeBus.SetResult(true);
            Owner.stepScore.SetScore(0, 5);
            // 다음 상태로
            Owner.ChangeState(CommunityMobility_Training.EState.InBus);
            Owner.CurBus.driver.SetAnimation(Driver.EAnimState.Drive);
        }
        else
        {
            _uiTakeBus.SetResult(false);
            Owner.stepScore.SetScore(0, 0);
            ChangeWaitBusState(EWaitBusState.MOVE_TO_NEXT);
        }
    }

    private void OnPassBus()
    {
        if (Owner.AnswerBusInfo == Owner.CurBus.Data)
        {
            // 틀림
            _uiTakeBus.SetResult(false);
            Owner.stepScore.SetScore(0, 0);
            ChangeWaitBusState(EWaitBusState.MOVE_TO_NEXT);
        }
        else
        {
            ChangeWaitBusState(EWaitBusState.MOVE_TO_NEXT);
        }
    }
}

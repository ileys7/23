using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class CommunityMobility_InBus : FsmState<CommunityMobility_Training>
{
    public const float MOVE_TIME = 18f;
    public const float MOVE_DISTANCE = 60f;

    private int _curStationIdx;
    private AudioSource _bgm;

    public override void Enter()
    {
        Owner.PlayerController.enabled = false;
        Owner.PlayerController.transform.SetParent(Owner.CurBus.transform);
        Owner.MovePosition(Owner.CurBus.sitTrans);
        Owner.CurBus.CloseDoor();
        _curStationIdx = 0;
        MoveToNext(true);

        if (Owner.InBusBGM != null)
        {
            _bgm = SoundManager.Instance.PlaySoundLoop(Owner.InBusBGM, Owner.PlayerController.transform.position);
            _bgm.transform.SetParent(Owner.CurBus.transform);
        }
    }

    public override void Exit()
    {
        Owner.PlayerController.transform.SetParent(null);
        Object.Destroy(_bgm);
    }

    private void MoveToNext(bool first)
    {
        if (!first)
        {
            _curStationIdx = (_curStationIdx + 1) % Owner.AnswerBusInfo.stationInfoList.Count;

            Observable.Timer(System.TimeSpan.FromSeconds(3f)).Subscribe(_ =>
            {
                Owner.CurBus.CloseDoor();
            }).AddTo(Owner);
        }

        Owner.CurBus.MovoToPosition(Owner.CurBus.transform.position + new Vector3(0f, 0f, MOVE_DISTANCE), MOVE_TIME, 5f, OnCompleteMove);
        Observable.Timer(System.TimeSpan.FromSeconds(7f)).Subscribe(_ =>
        {
            if (Owner.AnswerBusInfo.stationInfoList[_curStationIdx].infoVoice != null)
            {
                AudioSource audio = SoundManager.Instance.PlaySound(
                    Owner.AnswerBusInfo.stationInfoList[_curStationIdx].infoVoice, Owner.PlayerController.transform.position);
                audio.transform.SetParent(Owner.PlayerController.transform);
            }
        }).AddTo(Owner);
    }

    private void OnCompleteMove()
    {
        Owner.CurBus.OpenDoor();
        // 정답확인
        if (Owner.CurBus.IsBellOn)
        {
            if (_curStationIdx == Owner.AnswerStationIndex)
            {
                Owner.stepScore.SetScore(1, 5);
                Owner.CurBus.simpleResult.SetResult(true);
                Owner.EndQuestion();
                Owner.UiGuide.transform.position = Owner.CurBus.sitTrans.transform.position + Owner.CurBus.sitTrans.right * 0.5f + new Vector3(0f, 0.5f, 0f);
                Owner.UiGuide.transform.eulerAngles = new Vector3(0f, 90f, 0f);
                Owner.UiGuide.SetMessage(string.Format("최종점수 : {0}점", Owner.stepScore.GetTotalScore()));
                Owner.UiGuide.Open();
            }
            else
            {
                Owner.stepScore.SetScore(1, 0);
                Owner.CurBus.simpleResult.SetResult(false);
                MoveToNext(false);
            }
        }
        else
        {
            if (_curStationIdx == Owner.AnswerStationIndex)
            {
                Owner.stepScore.SetScore(1, 0);
                Owner.CurBus.simpleResult.SetResult(false);
                MoveToNext(false);
            }
            else
            {
                MoveToNext(false);
            }
        }

        Owner.CurBus.SetBellOn(false);
    }
}

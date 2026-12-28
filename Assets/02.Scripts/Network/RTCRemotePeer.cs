using System.Collections.Generic;
using RemoteLectureSystem;
using UniRx;
using UnityEngine;

public class RTCRemotePeer : RemotePeer
{
    protected override void OnMessage(Packet msg)
    {
        EProtocol protocolID = (EProtocol)msg.PopProtocolID();

        switch (protocolID)
        {
            case EProtocol.SC_REQ_USER_INFO:
                Packet devicePacket = Packet.Create(
                    (short)EProtocol.CS_SND_DEVICE_IDENTITY);
                devicePacket.Push(RTCClient.Instance.FixedDeviceId);
                devicePacket.Push(SystemInfo.deviceName);
                Send(devicePacket);

                // 잠시후 영상송신
                Observable.Timer(System.TimeSpan.FromSeconds(1f))
                    .Subscribe(_ =>
                    {
                        EnableStream(EStreamType.Video, true);
                    })
                    .AddTo(this);
                break;
            case EProtocol.SC_SND_MANAGED_USER_LIST:
                {
                    var users = new List<RTCManagedUserEntry>();
                    var userCount = msg.PopInt32();
                    for (var index = 0; index < userCount; index++)
                    {
                        users.Add(new RTCManagedUserEntry
                        {
                            userId = msg.PopString(),
                            displayName = msg.PopString()
                        });
                    }
                    RTCClient.Instance.SetManagedUserList(users);
                }
                break;
            case EProtocol.SC_ACK_SELECT_MANAGED_USER:
                RTCClient.Instance.ApplyManagedUserSelection(
                    msg.PopEnum<EManagedUserSelectionResult>(),
                    msg.PopString(),
                    msg.PopString());
                break;
            case EProtocol.SC_SND_ADMIN_ROOM_ASSIGNMENT:
                if (msg.PopBool())
                {
                    RTCClient.Instance.ApplyAdminRoomAssignment(
                        msg.PopString(),
                        msg.PopEnum<ETrainingType>(),
                        msg.PopEnum<EDifficulty>());
                }
                else
                {
                    RTCClient.Instance.RoomRemoved();
                }
                break;
            case EProtocol.SC_SND_ROOM_INFO:
                List<RoomInfo> roomList = new List<RoomInfo>();
                int count = msg.PopInt32();
                for (int i = 0; i < count; i++)
                {
                    RoomInfo roomInfo = new RoomInfo();
                    roomInfo.roomID = msg.PopInt32();
                    roomInfo.roomName = msg.PopString();
                    roomInfo.trainingType = msg.PopEnum<ETrainingType>();
                    roomInfo.difficulty = msg.PopEnum<EDifficulty>();
                    roomInfo.state = msg.PopEnum<ETrainingState>();
                    roomList.Add(roomInfo);
                }

                RTCClient.Instance.SetRoomList(roomList);
                break;
            case EProtocol.SC_ACK_ENTER_ROOM:
                ERoomEnterResult result = msg.PopEnum<ERoomEnterResult>();
                switch (result)
                {
                    case ERoomEnterResult.Fail:
                        UIManagerVR.Instance.GetUI<UI_ClientPopupMessage>().OpenPopup("입장에 실패 했습니다.");

                        Observable.Timer(System.TimeSpan.FromSeconds(2f))
                            .Subscribe(_ =>
                            {
                                UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
                            })
                            .AddTo(this);
                        break;
                    case ERoomEnterResult.Fail_TrainingProgress:
                        UIManagerVR.Instance.GetUI<UI_ClientPopupMessage>().OpenPopup("훈련이 진행중 입니다.");

                        Observable.Timer(System.TimeSpan.FromSeconds(2f))
                            .Subscribe(_ =>
                            {
                                UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
                            })
                            .AddTo(this);
                        break;
                    case ERoomEnterResult.Success:
                        string roomName = msg.PopString();
                        ETrainingType trainingType = msg.PopEnum<ETrainingType>();
                        EDifficulty difficulty = msg.PopEnum<EDifficulty>();
                        UIManagerVR.Instance.GetUI<UI_ClientRoomInfo>().OpenRoomInfo(roomName, trainingType, difficulty);
                        break;
                }
                break;
            case EProtocol.SC_SND_ROOM_REMOVED:
                Debug.Log("SC_SND_ROOM_REMOVED");
                RTCClient.Instance.RoomRemoved();
                break;
            case EProtocol.SC_REQ_TRAINING_START:
                {
                    Debug.Log("[RTC-CONTROL] START received");
                    var trainingType = msg.PopEnum<ETrainingType>();
                    var data = TrainingSetting.Data.FindData(trainingType);
                    EDifficulty difficulty = msg.PopEnum<EDifficulty>();
                    RTCClient.Instance.PrepareRemoteTrainingStart();
                    var training = FindObjectOfType<TrainingSceneBase>();
                    if (training != null &&
                        training.TrainingType == trainingType)
                    {
                        training.StartTrainingFromAdministrator();
                    }
                    else
                    {
                        TrainingManager.Instance.StartTraining(data, difficulty);
                    }
                }
                break;
            case EProtocol.SC_REQ_TRAINING_PAUSE:
                Debug.Log("[RTC-CONTROL] PAUSE received");
                RTCClient.Instance.SetRemoteTrainingPaused(true);
                break;
            case EProtocol.SC_REQ_TRAINING_RESUME:
                Debug.Log("[RTC-CONTROL] RESUME received");
                RTCClient.Instance.SetRemoteTrainingPaused(false);
                break;
            case EProtocol.SC_REQ_TRAINING_END:
                Debug.Log("[RTC-CONTROL] END received");
                RTCClient.Instance.EndRemoteTraining();
                break;
            case EProtocol.SC_SND_TRAINING_RECOVERY:
                Debug.Log("[RTC-RECONNECT] RECOVERY received");
                RTCClient.Instance.RestoreRemoteTrainingSession(
                    msg.PopEnum<ETrainingType>(),
                    msg.PopEnum<EDifficulty>(),
                    msg.PopEnum<ETrainingState>(),
                    msg.PopFloat(),
                    msg.PopInt32(),
                    msg.PopInt32(),
                    msg.PopInt32(),
                    msg.PopString());
                break;
        }
    }
}

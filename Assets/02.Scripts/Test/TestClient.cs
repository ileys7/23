using System;
using UniRx;
using UnityEngine;

public class TestClient : MonoBehaviour
{
    private void Start()
    {
        Observable.Timer(System.TimeSpan.FromSeconds(3f))
            .Subscribe(_ =>
            {
                Update();
            });
    }
    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current?.aKey.wasPressedThisFrame == true)
        {
            Debug.Log("!!! START");
            RTCClient.Instance.UserName = "Test";
            RTCClient.Instance.UserAge = 20;
            RTCClient.Instance.UserGender = EGender.Male;

            RTCClient.Instance.StartClient(Camera.main, 0, "192.168.1.214");
        }

        if (UnityEngine.InputSystem.Keyboard.current?.sKey.wasPressedThisFrame == true)
        {
            RTCClient.Instance.EnterRoom(RTCClient.Instance.RoomList[0].roomID);
        }
    }
}

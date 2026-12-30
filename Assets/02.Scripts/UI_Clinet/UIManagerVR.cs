using System;
using System.Collections.Generic;
using Oculus.Interaction;
using UnityEngine;

public class UIManagerVR : ObjectSingleton<UIManagerVR>
{
    private Dictionary<System.Type, UIBase> _uiDic = new Dictionary<Type, UIBase>();

    private void Awake()
    {
        UIBase[] uiArr = FindObjectsOfType<UIBase>(true);
        for (int i = 0; i < uiArr.Length; i++)
        {
            _uiDic.Add(uiArr[i].GetType(), uiArr[i]);
        }
    }

    private void Start()
    {
        // Reuse each training panel's touch surface for hand and controller rays.
        foreach (var touch in GetComponentsInChildren<PokeInteractable>(true))
        {
            if (touch.PointableElement is not PointableCanvas canvas ||
                touch.SurfacePatch == null || touch.GetComponent<RayInteractable>() != null)
                continue;

            var ray = touch.gameObject.AddComponent<RayInteractable>();
            ray.InjectAllRayInteractable(touch.SurfacePatch);
            ray.InjectOptionalPointableElement(canvas);
        }

        foreach (var ui in _uiDic)
        {
            ui.Value.Init();
            ui.Value.gameObject.SetActive(false);
        }

        // Open the client screen after initialization, before the first frame is drawn.
        if (GetUI<UI_ClientUserInfo>() != null)
            RTCClient.Instance?.StartLobby();
    }

    public T GetUI<T>() where T : UIBase
    {
        if (!_uiDic.ContainsKey(typeof(T)))
            return null;

        return _uiDic[typeof(T)] as T;
    }

    public void OpenOneUI<T>() where T : UIBase
    {
        foreach (var ui in _uiDic)
        {
            if (ui.Value.GetType() == typeof(T))
            {
                ui.Value.Open();
            }
            else
            {
                ui.Value.Close();
            }
        }
    }

    //public void CloseAll()
    //{
    //    foreach (var ui in _uiDic)
    //    {
    //        ui.Value.Close();
    //    }
    //}
}

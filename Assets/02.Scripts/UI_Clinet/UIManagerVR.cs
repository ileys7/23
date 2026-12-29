using System;
using System.Collections.Generic;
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

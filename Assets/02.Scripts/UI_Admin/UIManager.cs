using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UIManager : ObjectSingleton<UIManager>
{
    private UIDocument _document;
    private Dictionary<System.Type, UIScreenBase> _uiDic = new Dictionary<System.Type, UIScreenBase>();

    public UIDocument Document => _document;
    public VisualElement Root => _document.rootVisualElement;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();
    }

    public void Init()
    {
        if (_document == null)
        {
            _document = GetComponent<UIDocument>();
        }

        _uiDic.Clear();

        UIScreenBase[] uiArr = FindObjectsOfType<UIScreenBase>(true);
        for (int i = 0; i < uiArr.Length; i++)
        {
            _uiDic.Add(uiArr[i].GetType(), uiArr[i]);
        }

        foreach (var keyValue in _uiDic)
        {
            keyValue.Value.InitElements();

            if (keyValue.Value.IsModal)
            {
                keyValue.Value.HideScreen();
            }
        }

        foreach (var keyValue in _uiDic)
        {
            keyValue.Value.Init();
        }

        foreach (var keyValue in _uiDic)
        {
            keyValue.Value.LateInit();
        }
    }

    public T GetUI<T>() where T : UIScreenBase
    {
        if (!_uiDic.ContainsKey(typeof(T)))
        {
            Debug.LogError($"GetUI UI가 존재하지 않습니다 : {typeof(T).Name}");
            return null;
        }

        return _uiDic[typeof(T)] as T;
    }
}
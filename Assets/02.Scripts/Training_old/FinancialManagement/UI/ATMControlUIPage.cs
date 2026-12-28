using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUIPage : MonoBehaviour
{
    private Canvas _canvas;
    private ATMControlUI _parentUI;

    public ATMControlUI ParentUI => _parentUI;
    public virtual void Enter() { }
    public virtual void Exit() { }

    protected virtual void Awake()
    {
        _canvas = GetComponent<Canvas>();
        if (_canvas == null)
            Debug.LogError("Canvas is null");

        //Close();
    }

    public void Init(ATMControlUI parent)
    {
        _parentUI = parent;
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}

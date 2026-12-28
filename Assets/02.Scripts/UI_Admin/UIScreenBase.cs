using System;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIScreenBase : MonoBehaviour
{
    [SerializeField] private string _screenName;

    protected VisualElement _root;
    private bool _show = true;

    public event Action onScreenStarted;
    public event Action onScreenEnded;

    public virtual bool IsModal => false;
    protected VisualElement Root => _root;
    public bool IsShow => _show;

    protected virtual void OnInitElements() {}
    protected virtual void OnInit() { }
    protected virtual void OnLateInit() { }

    protected virtual void OnValidate()
    {
        if (string.IsNullOrEmpty(_screenName))
            _screenName = GetType().Name;
    }

    public void InitElements()
    {
        SetScreen();
        OnInitElements();
    }

    public void Init()
    {
        OnInit();
    }

    public void LateInit()
    {
        OnLateInit();
    }

    private void SetScreen()
    {
        _root = UIManager.Instance.Root.Q(_screenName);
        if (_root == null)
        {
            Debug.LogError($"{_screenName}을 찾으수 없습니다.");
        }
    }

    public bool IsVisible()
    {
        if (_root == null)
            return false;

        return (_root.style.display == DisplayStyle.Flex);
    }

    public static void DisplayVisualElement(VisualElement visualElement, bool state)
    {
        if (visualElement == null)
            return;

        visualElement.style.display = state ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public static void VisibleVisualElement(VisualElement visualElement, bool state)
    {
        if (visualElement == null)
            return;

        visualElement.style.visibility = state ? Visibility.Visible : Visibility.Hidden;
    }

    public VisualElement GetVisualElement(string elementName)
    {
        if (string.IsNullOrEmpty(elementName) || _root == null)
            return null;

        return _root.Q(elementName);
    }

    public virtual void ShowScreen()
    {
        _show = true;

        if (IsModal)
        {
            Root.BringToFront();
        }

        DisplayVisualElement(_root, true);
        onScreenStarted?.Invoke();
    }

    public virtual void HideScreen()
    {
        _show = false;

        DisplayVisualElement(_root, false);
        onScreenEnded?.Invoke();
    }
}

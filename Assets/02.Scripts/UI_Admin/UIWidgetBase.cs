using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIWidgetBase
{
    private VisualElement _root;

    public VisualElement Root => _root;

    protected virtual void OnInit() { }
    protected virtual void OnInitElements() { }

    public void Init(VisualElement widget)
    {
        if (widget == null)
        {
            Debug.LogError("UIWidgetBase.Init null");
        }
        _root = widget;

        OnInitElements();
        OnInit();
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
}
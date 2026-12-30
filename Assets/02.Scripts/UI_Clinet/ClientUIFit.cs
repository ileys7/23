using UnityEngine;
using TMPro;

/// <summary>Fits branded content inside the existing desktop or world-space Canvas.</summary>
public sealed class ClientUIFit : MonoBehaviour
{
    internal RectTransform Parent;

    private void LateUpdate()
    {
        if (Parent == null) return;
        var available = Parent.rect.size;
        float scale = Mathf.Min(available.x / 1240f, available.y / 800f);
        transform.localScale = Vector3.one * Mathf.Max(.01f, scale);
    }
}
/// <summary>Shared client cards; keeps the scene's Canvas, raycasters and VR event wiring.</summary>
internal static class ClientUIStyle
{
    internal static readonly Color Background = new Color32(243, 246, 251, 255);
    internal static readonly Color Ink = new Color32(31, 41, 55, 255);
    internal static readonly Color Muted = new Color32(100, 116, 139, 255);
    internal static readonly Color Blue = new Color32(37, 99, 235, 255);
    internal static readonly Color PaleBlue = new Color32(239, 246, 255, 255);
    internal static readonly Color Green = new Color32(21, 128, 61, 255);
    internal static readonly Color Amber = new Color32(180, 83, 9, 255);
    private static Sprite _roundedPanelSprite;

    internal static RectTransform BuildRoot(Transform owner, TMP_FontAsset font, string step)
    {
        ConfigureDesktopCanvas(owner);
        // Preserve serialized objects and input components, replacing only visible content at runtime.
        for (int i = 0; i < owner.childCount; i++)
            owner.GetChild(i).gameObject.SetActive(false);
        var backdrop = owner.GetComponent<UnityEngine.UI.Image>();
        if (backdrop == null)
            backdrop = owner.gameObject.AddComponent<UnityEngine.UI.Image>();
        backdrop.sprite = null;
        backdrop.type = UnityEngine.UI.Image.Type.Simple;
        backdrop.color = Background;
        backdrop.raycastTarget = false;
        var root = Rect("ClientSessionContent", owner, 0, 0, 1200, 760);
        var fit = root.gameObject.AddComponent<ClientUIFit>();
        fit.Parent = owner as RectTransform;
        return root;
    }

    internal static void ConfigureDesktopCanvas(Transform owner)
    {
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR) && !UNITY_ANDROID
        if (UnityEngine.XR.XRSettings.isDeviceActive) return;
        var canvas = owner.GetComponentInParent<Canvas>();
        if (canvas == null) return;
        canvas = canvas.rootCanvas;
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(2000, 1200);
        scaler.matchWidthOrHeight = .5f;
        var eventSystem = UnityEngine.EventSystems.EventSystem.current;
        if (eventSystem == null)
            eventSystem = Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
            eventSystem = new GameObject("ClientDesktopEventSystem", typeof(UnityEngine.EventSystems.EventSystem))
                .GetComponent<UnityEngine.EventSystems.EventSystem>();
        bool hasDesktopModule = false;
        foreach (var module in eventSystem.GetComponents<UnityEngine.EventSystems.BaseInputModule>())
        {
            var moduleNamespace = module.GetType().Namespace ?? "";
            if (moduleNamespace.StartsWith("Oculus.Interaction") ||
                module is UnityEngine.EventSystems.StandaloneInputModule)
            {
                module.enabled = false;
                continue;
            }
            if (module.enabled && module.IsModuleSupported()) hasDesktopModule = true;
        }
        if (!hasDesktopModule)
        {
            var module = eventSystem.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (module == null)
                module = eventSystem.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            module.enabled = true;
        }
#endif
    }

    internal static RectTransform Rect(string name, Transform parent, float x, float y, float w, float h)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
        rect.gameObject.layer = parent.gameObject.layer;
        return rect;
    }

    internal static UnityEngine.UI.Image Panel(Transform parent, string name, float x, float y,
        float w, float h, Color color)
    {
        var image = Rect(name, parent, x, y, w, h).gameObject.AddComponent<UnityEngine.UI.Image>();
        image.color = color;
        image.raycastTarget = false;
        image.sprite = RoundedPanelSprite();
        image.type = UnityEngine.UI.Image.Type.Sliced;
        return image;
    }

    private static Sprite RoundedPanelSprite()
    {
        if (_roundedPanelSprite != null) return _roundedPanelSprite;
        const int size = 64;
        const float radius = 12f;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "VRAIN Client Flat Rounded Panel",
            hideFlags = HideFlags.DontSave,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float qx = Mathf.Abs(x + .5f - size * .5f) - (size * .5f - radius);
                float qy = Mathf.Abs(y + .5f - size * .5f) - (size * .5f - radius);
                float outsideX = Mathf.Max(qx, 0f);
                float outsideY = Mathf.Max(qy, 0f);
                float distance = Mathf.Sqrt(outsideX * outsideX + outsideY * outsideY) +
                    Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(.5f - distance) * 255f);
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        _roundedPanelSprite = Sprite.Create(texture, new Rect(0, 0, size, size),
            new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect,
            new Vector4(16, 16, 16, 16));
        _roundedPanelSprite.name = texture.name;
        _roundedPanelSprite.hideFlags = HideFlags.DontSave;
        return _roundedPanelSprite;
    }

    internal static TextMeshProUGUI Text(Transform parent, TMP_FontAsset font, string value,
        float size, Color color, float x, float y, float w, float h,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var text = Rect("Label", parent, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) text.font = font;
        // The scene font has an outline for VR. On small flat UI it becomes a dark halo.
        // Read first: TMP's setter compares its cached width, initially zero, not the material.
        // Setting the component property creates a TMP-owned instance, leaving the font asset intact.
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR) && !UNITY_ANDROID
        if (!UnityEngine.XR.XRSettings.isDeviceActive && text.outlineWidth > 0f)
            text.outlineWidth = 0f;
#endif
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Ellipsis;
        return text;
    }

    internal static UnityEngine.UI.Button Button(Transform parent, TMP_FontAsset font,
        string name, string label, float x, float y, float w, float h, bool primary = false)
    {
        var image = Panel(parent, name, x, y, w, h, primary ? Blue : Background);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<UnityEngine.UI.Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(.9f, .94f, 1f);
        colors.pressedColor = new Color(.8f, .86f, .98f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(.72f, .72f, .72f, .7f);
        button.colors = colors;
        var text = Text(image.transform, font, label, 23, primary ? Color.white : Ink,
            0, 0, w - 30, h - 12);
        text.gameObject.name = "ButtonLabel";
        return button;
    }

    internal static void Label(UnityEngine.UI.Button button, string label)
    {
        button.GetComponentInChildren<TMP_Text>(true).text = label;
    }
}

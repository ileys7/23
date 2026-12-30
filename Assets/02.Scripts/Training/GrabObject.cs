using Oculus.Interaction;
using Oculus.Interaction.Grab;
using Oculus.Interaction.HandGrab;
using UnityEngine;

public class GrabObjectBase : MonoBehaviour
{
    #region Editor
    public AudioClip selectAudio;
    public AudioClip unselectAudio;
    #endregion

    private Grabbable _grabbable;
    private HandGrabInteractable[] _handGrabInteractables;

    public event System.Action<GrabObjectBase> onSelect;
    public event System.Action<GrabObjectBase> onUnSelect;

    public Grabbable grabbable => _grabbable;

    protected virtual void Awake()
    {
        _grabbable = GetComponent<Grabbable>();
        _handGrabInteractables = GetComponentsInChildren<HandGrabInteractable>(true);

        // Let either hand grab at the contact point without matching a recorded
        // pose. The spray trigger has separate poses for operating the nozzle.
        if (_handGrabInteractables.Length == 0 || _handGrabInteractables[0].HandGrabPoses.Count == 0)
            return;

        var grip = _handGrabInteractables[0];
        grip.HandGrabPoses.Clear();
        grip.HandAlignment = HandAlignType.None;
        grip.InjectSupportedGrabTypes(GrabTypeFlags.All);
        for (int i = 1; i < _handGrabInteractables.Length; i++)
            _handGrabInteractables[i].enabled = false;
    }

    private void OnEnable()
    {
        grabbable.WhenPointerEventRaised += HandlePointerEventRaised;
    }

    private void OnDisable()
    {
        grabbable.WhenPointerEventRaised -= HandlePointerEventRaised;
    }

    public void SetGrabEnable(bool enable)
    {
        foreach (var grab in _handGrabInteractables)
        {
            grab.gameObject.SetActive(enable);
        }

        _grabbable.enabled = enable;
    }

    private void HandlePointerEventRaised(PointerEvent evt)
    {
        switch (evt.Type)
        {
            case PointerEventType.Hover:
                break;
            case PointerEventType.Unhover:
                break;
            case PointerEventType.Select:
                onSelect?.Invoke(this);
                if (selectAudio)
                {
                    AudioSource.PlayClipAtPoint(selectAudio, transform.position);
                }
                break;
            case PointerEventType.Unselect:
                onUnSelect?.Invoke(this);
                if (unselectAudio)
                {
                    AudioSource.PlayClipAtPoint(unselectAudio, transform.position);
                }
                break;
            case PointerEventType.Move:
                break;
            case PointerEventType.Cancel:
                break;
        }
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    public void DesktopSelect()
    {
        onSelect?.Invoke(this);
        if (selectAudio)
        {
            AudioSource.PlayClipAtPoint(selectAudio, transform.position);
        }
    }

    public void DesktopUnselect()
    {
        onUnSelect?.Invoke(this);
        if (unselectAudio)
        {
            AudioSource.PlayClipAtPoint(unselectAudio, transform.position);
        }
    }
#endif
}

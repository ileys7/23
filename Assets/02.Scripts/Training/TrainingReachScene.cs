using UnityEngine;

// The two transferred activities share the tracked fingertip and controller input.
public abstract class TrainingReachScene : TrainingSceneBase
{
    private OVRHand[] _hands;
    private OVRSkeleton[] _skeletons;

    protected override void OnInit()
    {
        _hands = Player.GetComponentsInChildren<OVRHand>(true);
        _skeletons = new OVRSkeleton[_hands.Length];
        for (int i = 0; i < _hands.Length; i++)
            _skeletons[i] = _hands[i].GetComponent<OVRSkeleton>();

#if (UNITY_STANDALONE_WIN || UNITY_EDITOR) && !UNITY_ANDROID
        if (!UnityEngine.XR.XRSettings.isDeviceActive)
        {
            PlaceDesktopUI(UIManagerVR.Instance.GetUI<UI_Menu>(), new Vector3(-0.48f, 0.22f, 0.33f));
            PlaceDesktopUI(UIManagerVR.Instance.GetUI<UI_Timer>(), new Vector3(0, 0.25f, 0.32f));
            PlaceDesktopUI(UIManagerVR.Instance.GetUI<UI_CheckAnswer>(), new Vector3(0, 0, 0.45f));
        }
#endif
    }

    private void PlaceDesktopUI(UIBase panel, Vector3 position)
    {
        panel.transform.SetParent(Player.CenterCamera.transform, false);
        panel.transform.localRotation = Quaternion.identity;
        panel.transform.localPosition = position;
    }

    protected sealed override void OnUpdate()
    {
        if (!IsProgressQuestion)
            return;

        UpdateActivity();
        if (!IsProgressQuestion)
            return;

        for (int i = 0; i < _hands.Length; i++)
        {
            var skeleton = _skeletons[i];
            if (!_hands[i].IsTracked || skeleton == null || !skeleton.IsDataValid)
                continue;

            foreach (var bone in skeleton.Bones)
            {
                if (bone.Id != OVRSkeleton.BoneId.Hand_IndexTip &&
                    bone.Id != OVRSkeleton.BoneId.XRHand_IndexTip)
                    continue;

                Touch(bone.Transform.position);
                break;
            }
        }

        var rig = Player.CameraRig;
        if (OVRInput.GetControllerPositionTracked(OVRInput.Controller.LTouch))
            Touch(rig.leftControllerAnchor.position);
        if (OVRInput.GetControllerPositionTracked(OVRInput.Controller.RTouch))
            Touch(rig.rightControllerAnchor.position);
    }

    public void SelectWithMouse(Ray ray)
    {
        if (!IsProgressQuestion || IsPaused || IsEnding)
            return;

        Collider nearest = null;
        float distance = float.MaxValue;
        foreach (var hit in Physics.RaycastAll(ray, 10f, ~0, QueryTriggerInteraction.Collide))
        {
            if (hit.distance < distance && hit.collider.transform.IsChildOf(transform))
            {
                nearest = hit.collider;
                distance = hit.distance;
            }
        }
        if (nearest != null)
            Select(nearest);
    }

    protected virtual void UpdateActivity() { }
    protected abstract void Touch(Vector3 position);
    protected abstract void Select(Collider target);
}

using UnityEngine;

public class VRPlayer : MonoBehaviour
{
    private OVRCameraRig _cameraRig;
    private Camera _centerCamera;

    public Camera CenterCamera => _centerCamera;
    public OVRCameraRig CameraRig => _cameraRig;

    private void Awake()
    {
        _cameraRig = GetComponentInChildren<OVRCameraRig>();
        _centerCamera = _cameraRig.centerEyeAnchor.GetComponent<Camera>();
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OVRHandGrabber : OVRGrabber
{
    private const float GRAB_PINCH_STRENGTH = 0.7f;
    private const int VELOCITY_LIST_COUNT = 10;

    [SerializeField]
    private OVRHand _hand;

    private GameObject _handObject;
    private bool _curPinching;
    private bool _lastPinching;

    private Vector3 _lastPos;
    private Vector3 _velocity;
    private bool _lastHandActived;
    private List<Vector3> _velocityList = new List<Vector3>();

    protected override void Start()
    {
        base.Start();
        _handObject = transform.GetChild(0).gameObject;
        _lastPos = transform.position;
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();

        UpdateGrab();

        if (_lastHandActived)
            _velocity = (transform.position - _lastPos) / Time.deltaTime;
        else
            _velocity = Vector3.zero;

        _velocityList.Add(_velocity);
        if (_velocityList.Count > VELOCITY_LIST_COUNT)
            _velocityList.RemoveAt(0);

        _lastPos = transform.position;
        _lastHandActived = _hand.isActiveAndEnabled;
        //Debug.Log("Vel " + _velocity);
    }

    private void UpdateGrab()
    {
        if (_hand.GetFingerIsPinching(OVRHand.HandFinger.Index))
            _curPinching = true;

        bool indexPinch = _hand.GetFingerPinchStrength(OVRHand.HandFinger.Index) > GRAB_PINCH_STRENGTH;
        bool middlePinch = _hand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) > GRAB_PINCH_STRENGTH;

        _curPinching = indexPinch || middlePinch;

        if (!m_grabbedObj && _curPinching && !_lastPinching && m_grabCandidates.Count > 0)
        {
            GrabBegin();
        }
        else if (!_curPinching)
        {
            //GrabEnd();
            HandGrabEnd();
        }

        _lastPinching = _curPinching;
    }

    private void HandGrabEnd()
    {
        if (m_grabbedObj != null)
        {
            //OVRPose localPose = new OVRPose { position = OVRInput.GetLocalControllerPosition(m_controller), orientation = OVRInput.GetLocalControllerRotation(m_controller) };
            //OVRPose offsetPose = new OVRPose { position = m_anchorOffsetPosition, orientation = m_anchorOffsetRotation };
            //localPose = localPose * offsetPose;

            //OVRPose trackingSpace = transform.ToOVRPose() * localPose.Inverse();
            //Vector3 linearVelocity = trackingSpace.orientation * OVRInput.GetLocalControllerVelocity(m_controller);
            //Vector3 angularVelocity = trackingSpace.orientation * OVRInput.GetLocalControllerAngularVelocity(m_controller);

            GrabbableRelease(GetVelocity(), Vector3.zero);
        }

        // Re-enable grab volumes to allow overlap events
        GrabVolumeEnable(true);
    }

    private Vector3 GetVelocity()
    {
        Vector3 total = Vector3.zero;
        for (int i = 0; i < _velocityList.Count; i++)
        {
            total += _velocityList[i];
        }

        return total / _velocityList.Count * 2f;
    }
}

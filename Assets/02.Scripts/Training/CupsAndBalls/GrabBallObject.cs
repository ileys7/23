using UnityEngine;

public class GrabBallObject : GrabObjectBase
{
    private Rigidbody _rigidbody;

    protected override void Awake()
    {
        base.Awake();

        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetKinematic(bool enable)
    {
        if (!_rigidbody.isKinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        _rigidbody.isKinematic = enable;

        if (!enable)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        SetGrabEnable(!enable);
    }
}

using System.Collections;
using UnityEngine;
using UniRx;
using System;

[RequireComponent(typeof(Rigidbody))]
public class TrainingObject : OVRGrabbable
{
    [SerializeField]
    private bool _useVelocity;

    private Collider _collider;

    private bool _init;
    private Vector3 _defaultPosition;
    private Quaternion _defaultRotation;
    private bool _defaultKinematic;
    private Transform _parent;    

    private SerialDisposable _grabEndDisposable = new SerialDisposable();
    private Rigidbody _rigidbody;
    private int _defaultLayer;

    public event System.Action<TrainingObject> EventBeginGrab;
    public event System.Action<TrainingObject> EventEndGrab;

    public Collider Collider => _collider;

    public bool UseVelocity
    {
        get => _useVelocity;
        set => _useVelocity = value;
    }

    public new Rigidbody rigidbody => _rigidbody;

    protected override void Start()
    {
        base.Start();

        _collider = GetComponent<Collider>();
        _rigidbody = GetComponent<Rigidbody>();
        _defaultLayer = gameObject.layer;

        _defaultKinematic = _rigidbody.isKinematic;
    }

    private void OnEnable()
    {
        if (!_init)
        {
            _init = true;
            _parent = transform.parent;
            _defaultPosition = transform.localPosition;
            _defaultRotation = transform.localRotation;
        }
    }

    public void ResetTransform()
    {
        ResetParent();
        ResetVelocity();

        transform.localPosition = _defaultPosition;
        transform.localRotation = _defaultRotation;
    }

    public void ResetParent()
    {
        transform.SetParent(_parent);
    }

    public void ResetVelocity()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    public void ResetDefaultKinematic()
    {
        _rigidbody.isKinematic = _defaultKinematic;
    }

    public void SetKinematic(bool kinematic)
    {
        if (_rigidbody == null)
            _rigidbody = GetComponent<Rigidbody>();

        _rigidbody.isKinematic = kinematic;

        if (kinematic)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }
    }

    public override void GrabBegin(OVRGrabber hand, Collider grabPoint)
    {
        base.GrabBegin(hand, grabPoint);
        EventBeginGrab?.Invoke(this);

        // 잡고있는 물건이 충돌 안되게 레이어변경
        gameObject.layer = LayerMask.NameToLayer("TrainingObj_NoColl");
    }

    public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
    {
        if (!_useVelocity)
        {
            linearVelocity = Vector3.zero;
            angularVelocity = Vector3.zero;
        }

        base.GrabEnd(linearVelocity, angularVelocity);
        gameObject.layer = _defaultLayer;

        // GrabEnd후 다른손으로 바로 잡는상황이 생기므로 잠시후에 EndEvent발생
        _grabEndDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(0.1f)).Subscribe(_ => 
        {
            if (!isGrabbed)
                EventEndGrab?.Invoke(this);
        }).AddTo(this);
    }

    public void SetUseGravity(bool gravity)
    {
        _rigidbody.useGravity = gravity;
    }
}

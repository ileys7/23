using System.Collections;
using UnityEngine;
using UniRx;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class VRButton : MonoBehaviour
{
    public UnityEvent onDown;
    public UnityEvent onPress;
    public UnityEvent onUp;

    public Vector3 size;
    public bool disableSound;
    public bool useGrabCollider;

    private VRButtonTrigger _proximityTrigger;
    private VRButtonTrigger _firstTrigger;
    private VRButtonTrigger _secondTrigger;
    private bool _firstOn;
    private bool _secondOn;
    private bool _curButtonDown;
    private bool _lastButtonDown;
    private AudioClip _touchSound;
    private bool _wait;
    private SerialDisposable _waitDisposable = new SerialDisposable();

    //public event System.Action EventDown;
    //public event System.Action EventPress;
    //public event System.Action EventUp;

    private void Awake()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Rigidbody>().useGravity = false;
        _touchSound = Resources.Load("Sound/touchscreen") as AudioClip;
    }

    private void Start()
    {
        Vector3 firstCenter = new Vector3(0f, 0f, -(size.z * 0.25f));
        Vector3 secondCenter = new Vector3(0f, 0f, (size.z * 0.25f));

        InitButton(ref _proximityTrigger, Vector3.zero, size, "proximity");
        InitButton(ref _firstTrigger, firstCenter, GetFirstTriggerSize(), "first");
        InitButton(ref _secondTrigger, secondCenter, GetSecondTriggerSize(), "second");
    }

    private void OnEnable()
    {
        _wait = true;
        _waitDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(1f))
            .Subscribe(_ => _wait = false);
    }

    private void Update()
    {
        if (_wait)
            return;

        _curButtonDown = false;

        // first를 먼저 누르고 second를 눌러야 반응되게 한다.
        if (_proximityTrigger.IsTriggered)
        {
            if (_firstTrigger.IsTriggered && !_secondOn)
                _firstOn = true;

            if (_secondTrigger.IsTriggered)
                _secondOn = true;

            if (_secondTrigger.IsTriggered && _firstOn)
            {
                _curButtonDown = true;
            }
        }
        else
        {
            _firstOn = false;
            _secondOn = false;
        }

        if (_curButtonDown && !_lastButtonDown)
        {
            if (!disableSound && _touchSound != null)
                AudioSource.PlayClipAtPoint(_touchSound, transform.position);

            onDown?.Invoke();
            //EventDown?.Invoke();
        }
        else if (_curButtonDown && _lastButtonDown)
        {
            onPress?.Invoke();
            //EventPress?.Invoke();
        }
        else if (!_curButtonDown && _lastButtonDown)
        {
            onUp?.Invoke();
            //EventUp?.Invoke();

            _wait = true;
            _waitDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(0.5f))
                .Subscribe(_ => _wait = false);
        }

        _lastButtonDown = _curButtonDown;
    }

    private void OnDrawGizmos()
    {
        Matrix4x4 oldMatrix = Gizmos.matrix;

        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);

        Gizmos.color = Color.blue;
        //Vector3 firstCenter = new Vector3(transform.position.x, transform.position.y, transform.position.z - (size.z * 0.25f));
        //Vector3 secondCenter = new Vector3(transform.position.x, transform.position.y, transform.position.z + (size.z * 0.25f));
        Vector3 firstCenter = new Vector3(0f, 0f, -(size.z * 0.25f));
        Vector3 secondCenter = new Vector3(0f, 0f, (size.z * 0.25f));

        Gizmos.DrawWireCube(firstCenter, GetFirstTriggerSize());
        Gizmos.DrawWireCube(secondCenter, GetSecondTriggerSize());

        Gizmos.matrix = oldMatrix;
    }

    private void InitButton(ref VRButtonTrigger trigger, Vector3 localPosition, Vector3 size, string name)
    {
        GameObject triggerObj = new GameObject(name);
        triggerObj.transform.SetParent(transform);
        triggerObj.transform.localPosition = localPosition;
        triggerObj.transform.localEulerAngles = Vector3.zero;
        triggerObj.transform.localScale = Vector3.one;
        trigger = triggerObj.AddComponent<VRButtonTrigger>();

        if (useGrabCollider)
        {
            trigger.Init(size, VRButtonTrigger.ETriggerType.Grab);
        }
        else
        {
            trigger.Init(size, VRButtonTrigger.ETriggerType.Finger);
        }
    }
    
    private Vector3 GetFirstTriggerSize()
    {
        return new Vector3(size.x, size.y, size.z * 0.5f);
    }

    private Vector3 GetSecondTriggerSize()
    {
        return new Vector3(size.x, size.y, size.z * 0.5f);
    }
}

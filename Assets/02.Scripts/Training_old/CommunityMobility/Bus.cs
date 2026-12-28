using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class Bus : MonoBehaviour
{
    public Text text_FrontNum;
    public Text text_FrontStation;
    public Text text_SideNum;
    public Text text_SideStation;
    public GameObject wheel_fl;
    public GameObject wheel_fr;
    public GameObject wheel_bl;
    public GameObject wheel_br;
    public Transform sitTrans;
    public AudioClip audio_frotDoor;
    public AudioClip audio_backDoorOpen;
    public AudioClip audio_backDoorClose;
    public AudioClip audio_bell;
    public Renderer bellRenderer;
    public ObjectTrigger bellTrigger;
    public UI_SimpleResult simpleResult;
    public Driver driver;

    private bool _bellOn;
    private Color _bellColor;
    private BusInfoData _data;

    private Animator _animator;
    private System.Action _moveComplete;
    private System.IDisposable _moveDisposable;

    public bool IsBellOn => _bellOn;
    public BusInfoData Data => _data;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _bellColor = bellRenderer.material.GetColor("_EmissionColor");
        bellTrigger.EventTriggerEnter += OnBellTriggerEnter;
    }
    public void SetBusData(BusInfoData data)
    {
        _data = data;
        text_FrontNum.text = data.busNum.ToString();
        text_SideNum.text = data.busNum.ToString();
        text_FrontStation.text = string.Format("{0} - {1}", data.firstStationName, data.lastStationName);
        text_SideStation.text = string.Format("{0} - {1}", data.firstStationName, data.lastStationName);
    }

    public void MovoToPosition(Vector3 position, float duration, float delay, System.Action onMoveComplete)
    {
        _moveComplete = onMoveComplete;
        transform.DOMove(position, duration).SetEase(Ease.Unset).SetDelay(delay).OnComplete(OnMoveComplete).OnUpdate(RotateWheel);
    }

    public void OpenDoor()
    {
        _animator.SetTrigger("Open");
        AudioSource.PlayClipAtPoint(audio_frotDoor, transform.position);
        AudioSource.PlayClipAtPoint(audio_backDoorClose, transform.position);
    }

    public void CloseDoor()
    {
        _animator.SetTrigger("Close");
        AudioSource.PlayClipAtPoint(audio_frotDoor, transform.position);
        AudioSource.PlayClipAtPoint(audio_backDoorOpen, transform.position);
    }

    public void SetBellOn(bool on)
    {
        if (_bellOn == on)
            return;

        _bellOn = on;

        if (on)
        {
            CommunityMobility_Training.Instance.PlaySound(audio_bell);
            bellRenderer.material.SetColor("_EmissionColor", Color.red);
        }
        else
        {
            bellRenderer.material.SetColor("_EmissionColor", _bellColor);
        }
    }

    private void OnMoveComplete()
    {
        _moveComplete?.Invoke();
    }
    private void RotateWheel()
    {
        float speed = Time.deltaTime * 300f;
        wheel_fr.transform.Rotate(Vector3.right, speed);
        wheel_br.transform.Rotate(Vector3.right, speed);

        wheel_fl.transform.Rotate(Vector3.right, -speed);
        wheel_bl.transform.Rotate(Vector3.right, -speed);
    }

    private void OnBellTriggerEnter(ObjectTrigger trigger, Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Hand") && other.gameObject.layer != LayerMask.NameToLayer("Finger"))
            return;

        SetBellOn(true);
    }
}

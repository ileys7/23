using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class RattleObject : MonoBehaviour
{
    private const int SAVE_COUNT = 5;
    private const float DELAY = 0.2f;

    public AudioClip audio_sound;

    private Vector3 _lastPos;
    private List<Vector3> _directionList = new List<Vector3>();
    private float _curShakeTime;
    private bool _shaked;
    private SerialDisposable _shakeDisposable = new SerialDisposable();

    public event System.Action EventSahkeObject;

    public bool IsShaked => _shaked;

    private void Start()
    {
        _lastPos = transform.position;
    }

    private void Update()
    {
        Vector3 dir = transform.position - _lastPos;

        if (_directionList.Count >= SAVE_COUNT)
        {
            Vector3 prevDir = Vector3.zero;
            for (int i = 0; i < _directionList.Count; i++)
            {
                prevDir += _directionList[i];
            }

            if (prevDir.magnitude > 0.05f && Vector3.Dot(dir.normalized, prevDir.normalized) < 0f)
            {
                if (_curShakeTime <= 0f)
                {
                    EventSahkeObject?.Invoke();
                    if (audio_sound != null)
                        AudioSource.PlayClipAtPoint(audio_sound, transform.position);
                    _curShakeTime = DELAY;
                    SetShaked();
                }
            }
        }

        _directionList.Add(dir);
        if (_directionList.Count > SAVE_COUNT)
        {
            _directionList.RemoveAt(0);
        }

        if (_curShakeTime > 0f)
            _curShakeTime -= Time.deltaTime;
        else
            _curShakeTime = 0f;

        _lastPos = transform.position;
    }

    private void SetShaked()
    {
        _shaked = true;
        _shakeDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(0.2f)).Subscribe(_ => _shaked = false).AddTo(this);
    }
}

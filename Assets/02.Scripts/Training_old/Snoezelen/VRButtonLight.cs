using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRButtonLight : MonoBehaviour
{
    public GameObject front;
    public GameObject back;
    public AudioClip audio_sound;
    public Color downColor;

    private int _num;
    private Vector3 _defaultFrontPos;
    private Color _defaultFrontColor;
    private float _maxDistance;
    private float _downDistance;
    private bool _curButtonDown;
    private bool _lastButtonDown;
    private Renderer _frontRenderer;

    public event System.Action<int> eventDown;

    public int Num
    {
        get => _num;
        set => _num = value;
    }

    private void Awake()
    {
        _frontRenderer = front.GetComponent<Renderer>();
        _defaultFrontColor = _frontRenderer.material.GetColor("_EmissionColor");
    }

    private void Start()
    {
        _defaultFrontPos = front.transform.position;
        _maxDistance = Vector3.Distance(front.transform.position, back.transform.position);
        _downDistance = _maxDistance * 0.9f;
    }

    private void Update()
    {
        float distance = Vector3.Distance(front.transform.position, back.transform.position);

        _curButtonDown = false;

        if (distance < _downDistance)
            _curButtonDown = true;

        // 위치 제한
        if (distance > _maxDistance)
        {
            front.transform.position = _defaultFrontPos;
        }

        if (_curButtonDown && !_lastButtonDown)
        {
            // DOWN
            SetDown(true);
            eventDown?.Invoke(_num);
        }
        else if (_curButtonDown && _lastButtonDown)
        {
            // PRESS
        }
        else if (!_curButtonDown && _lastButtonDown)
        {
            // UP
            SetDown(false);
        }

        _lastButtonDown = _curButtonDown;
    }

    public void SetDown(bool down)
    {
        if (down)
        {
            if (audio_sound != null)
                AudioSource.PlayClipAtPoint(audio_sound, transform.position);
            _frontRenderer.material.SetColor("_EmissionColor", downColor);
        }
        else
        {
            _frontRenderer.material.SetColor("_EmissionColor", _defaultFrontColor);
        }
    }

    public void Reset()
    {
        SetDown(false);
        front.transform.position = _defaultFrontPos;
    }
}

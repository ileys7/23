using System.Collections;
using UnityEngine;
using UniRx;

public class ATM_Led : MonoBehaviour
{
    private Color _defaultColor;
    private bool _colorChanged;
    private SerialDisposable _colorDisposable = new SerialDisposable();

    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _defaultColor = _renderer.material.GetColor("_BaseColor");
    }

    public void TurnOnLed()
    {
        _colorDisposable.Disposable = Observable.Interval(System.TimeSpan.FromSeconds(0.5f)).Subscribe(_ =>
        {
            if (_colorChanged)
            {
                _renderer.material.SetColor("_BaseColor", _defaultColor);
                _colorChanged = false;
            }
            else
            {
                _renderer.material.SetColor("_BaseColor", Color.red);
                _colorChanged = true;
            }
        });
    }

    public void TurnOffLed()
    {
        _colorDisposable.Disposable = null;
        _renderer.material.SetColor("_BaseColor", _defaultColor);
        _colorChanged = false;
    }
}

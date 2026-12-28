using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightPillar : MonoBehaviour
{
    [System.Serializable]
    public struct LightInfo
    {
        public Color minColor;
        public Color maxColor;
        public Color objectColor;
    }

    public ParticleSystem bubbleParticle;
    public Renderer[] colorObjects;
    public List<LightInfo> _lightInfoList = new List<LightInfo>();
    //===========================================================

    private int _curIndex;
    private ParticleSystem _ps;
    private float _exitTime;

    private void Awake()
    {
        _ps = GetComponentInChildren<ParticleSystem>();
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        gameObject.layer = LayerMask.NameToLayer("TrainingObj");
    }

    private void Start()
    {
        SetColor(0);
    }

    private void OnTriggerExit(Collider other)
    {
        if (Time.time - _exitTime < 1f)
            return;

        SetNextColor();
        _exitTime = Time.time;
    }

    private void SetNextColor()
    {
        if (_lightInfoList.Count == 0)
            return;

        SetColor((_curIndex + 1) % _lightInfoList.Count);
    }

    private void SetColor(int idx)
    {
        if (idx >= _lightInfoList.Count)
            return;

        _curIndex = idx;

        ParticleSystem.MainModule settings = _ps.main;
        settings.startColor = new ParticleSystem.MinMaxGradient(_lightInfoList[_curIndex].minColor, _lightInfoList[_curIndex].maxColor);

        if (colorObjects != null)
        {
            for (int i = 0; i < colorObjects.Length; i++)
            {
                colorObjects[i].material.SetColor("_EmissionColor", _lightInfoList[_curIndex].objectColor);
            }
        }
    }
}

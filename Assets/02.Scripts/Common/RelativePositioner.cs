using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 플레이어와 항상 거리를 유지하는 오브젝트
/// </summary>
public class RelativePositioner : MonoBehaviour
{
    private Vector3 _distance;
    private Quaternion _defaultPlayerRotation;
    private Quaternion _defaultRotation;
    private Quaternion _curRotation;

    private void Start()
    {
        _distance = transform.position - TrainingBase.Instance.PlayerController.transform.position;
        _defaultRotation = transform.rotation;
        _defaultPlayerRotation = TrainingBase.Instance.PlayerController.transform.rotation;

    }

    private void Update()
    {
        Quaternion offsetRotation = _defaultPlayerRotation * TrainingBase.Instance.PlayerController.transform.rotation;
        transform.position = TrainingBase.Instance.PlayerController.transform.position + (offsetRotation * _distance);

        transform.rotation = _defaultRotation * offsetRotation;
    }

    public void SetPlayerTransform(Transform trans)
    {
        //transform.position = trans.position + (TrainingBase.Instance.CurRotation * _distance);
        transform.rotation = trans.rotation;
        _curRotation = _defaultRotation * trans.rotation;
    }
}

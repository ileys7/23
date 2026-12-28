using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRButtonTrigger : MonoBehaviour
{
    public enum ETriggerType
    {
        Finger,
        Grab
    }

    private BoxCollider _collider;
    private HashSet<Collider> _triggerSet = new HashSet<Collider>();

    public bool IsTriggered => _triggerSet.Count > 0;

    private void OnDisable()
    {
        _triggerSet.Clear();
    }

    public void Init(Vector3 size, ETriggerType triggerType)
    {
        if (triggerType == ETriggerType.Finger)
        {
            gameObject.layer = LayerMask.NameToLayer("Button");
        }
        else if (triggerType == ETriggerType.Grab)
        {
            gameObject.layer = LayerMask.NameToLayer("TrainingObj");
        }

        _collider = gameObject.AddComponent<BoxCollider>();
        _collider.size = size;
        _collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        _triggerSet.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        _triggerSet.Remove(other);
    }
}

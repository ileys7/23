using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectTrigger : MonoBehaviour
{
    public System.Action<ObjectTrigger, Collider> EventTriggerEnter;
    public System.Action<ObjectTrigger, Collider> EventTriggerExit;

    private void Awake()
    {
        Collider collider = GetComponent<Collider>();
        if (!collider.isTrigger)
            Debug.LogError("ObjectTrigger in not check isTrigger");
    }
    private void OnTriggerEnter(Collider other)
    {
        EventTriggerEnter?.Invoke(this, other);
    }

    private void OnTriggerExit(Collider other)
    {
        EventTriggerExit?.Invoke(this, other);
    }
}

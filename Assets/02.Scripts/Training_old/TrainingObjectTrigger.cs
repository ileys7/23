using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingObjectTrigger : MonoBehaviour
{
    public System.Action<TrainingObject> EventTriggerEnter;
    public System.Action<TrainingObject> EventTriggerExit;

    private void OnTriggerEnter(Collider other)
    {
        TrainingObject obj = other.gameObject.GetComponent<TrainingObject>();
        if (obj == null)
            return;

        EventTriggerEnter?.Invoke(obj);
    }

    private void OnTriggerExit(Collider other)
    {
        TrainingObject obj = other.gameObject.GetComponent<TrainingObject>();
        if (obj == null)
            return;

        EventTriggerExit?.Invoke(obj);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class TrainingObjectBlockCollider : MonoBehaviour
{
    public System.Action<TrainingObject> EventCollisionEnterTrainingObject;

    private void OnCollisionEnter(Collision collision)
    {
        TrainingObject obj = collision.gameObject.GetComponent<TrainingObject>();
        if (obj == null)
            return;

        EventCollisionEnterTrainingObject?.Invoke(obj);
    }
}

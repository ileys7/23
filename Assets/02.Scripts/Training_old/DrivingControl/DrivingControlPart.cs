using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DrivingControlPart : MonoBehaviour
{
    public event System.Action<DrivingControl_Training.PartType> eventComplete;

    protected void InvokeCompete(DrivingControl_Training.PartType type)
    {
        eventComplete?.Invoke(type);
    }
}

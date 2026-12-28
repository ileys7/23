using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabTrigger : TrainingObject
{
    public override void GrabEnd(Vector3 linearVelocity, Vector3 angularVelocity)
    {
        ResetTransform();
        base.GrabEnd(linearVelocity, angularVelocity);
    }
}

using System.Collections;
using UnityEngine;

public class TransformCopy
{
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 localScale;

    public TransformCopy(Vector3 position, Quaternion rotation, Vector3 localScale)
    {
        this.position = position;
        this.rotation = rotation;
        this.localScale = localScale;
    }

    public TransformCopy()
    {
        this.position = Vector3.zero;
        this.rotation = Quaternion.identity;
        this.localScale = Vector3.one;
    }

    public TransformCopy(Transform transform)
    {
        CopyFrom(transform);
    }

    public TransformCopy(GameObject gameObject)
    {
        CopyFrom(gameObject.transform);
    }

    public void CopyFrom(Transform transform)
    {
        position = transform.position;
        rotation = transform.rotation;
        localScale = transform.localScale;
    }

    public void CopyTo(Transform transform)
    {
        transform.position = position;
        transform.rotation = rotation;
        transform.localScale = localScale;
    }

    public void CopyTo(GameObject gameObject)
    {
        CopyTo(gameObject.transform);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class VRSwipeButton : MonoBehaviour
{
    public const int SECTION_NUM = 5;

    public enum EAxis
    {
        X,
        Y,
        Z
    }
    
    public UnityEvent<float> onSwipe;

    public Vector3 size;
    public EAxis axis;
    public bool useGrabCollider;

    private BoxCollider _collider;
    private Vector3 _startPos;

    private void Awake()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        GetComponent<Rigidbody>().useGravity = false;

        _collider = gameObject.AddComponent<BoxCollider>();
        _collider.isTrigger = true;
        _collider.size = size;
        if (!useGrabCollider)
        {
            gameObject.layer = LayerMask.NameToLayer("Button");
        }
        else
        {
            gameObject.layer = LayerMask.NameToLayer("TrainingObj");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        _startPos = other.transform.position;
    }

    private void OnTriggerExit(Collider other)
    {
        ProcessSwipe(_startPos, other.transform.position);
    }

    private void OnDrawGizmos()
    {
        Matrix4x4 oldMatrix = Gizmos.matrix;

        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
        Gizmos.color = Color.blue;

        Gizmos.DrawWireCube(Vector3.zero, size);

        Gizmos.matrix = oldMatrix;
    }

    private void ProcessSwipe(Vector3 start, Vector3 end)
    {
        float goalLength = 0f;
        float startPoint = 0f;
        float endPoint = 0f;

        if (axis == EAxis.X)
        {
            goalLength = size.x * 0.5f;
            startPoint = start.x;
            endPoint = end.x;
        }
        else if (axis == EAxis.Y)
        {
            goalLength = size.y * 0.5f;
            startPoint = start.y;
            endPoint = end.y;
        }
        else if (axis == EAxis.Z)
        {
            goalLength = size.z * 0.5f;
            startPoint = start.z;
            endPoint = end.z;
        }

        float curLength = Mathf.Abs(startPoint - endPoint);

        if (curLength < goalLength)
        {
            return;
        }
        onSwipe?.Invoke(endPoint - startPoint);
    }
}

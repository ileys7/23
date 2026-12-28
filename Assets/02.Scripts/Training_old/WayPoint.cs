using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

#if UNITY_EDITOR 
using Sirenix.Utilities.Editor;
using UnityEditor;
#endif

public class WayPoint: MonoBehaviour
{
    public WayPoint forward;
    public WayPoint backward;
    public WayPoint left;
    public WayPoint right;
    public bool start;

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawSphere(transform.position, 0.2f);

        Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
        if (forward != null)
        {
            Gizmos.DrawLine(transform.position, forward.transform.position);
        }
        if (backward != null)
        {
            Gizmos.DrawLine(transform.position, backward.transform.position);
        }
        if (left != null)
        {
            Gizmos.DrawLine(transform.position, left.transform.position);
        }
        if (right != null)
        {
            Gizmos.DrawLine(transform.position, right.transform.position);
        }

        Handles.Label(transform.position, name);
    }
#endif
}

using System.Collections;
using UnityEngine;

public class FinancialTrigger : MonoBehaviour
{
    public event System.Action<FinancialTrigger, Collider> EventTriggerEnter;

    private void OnTriggerEnter(Collider other)
    {
        EventTriggerEnter?.Invoke(this, other);
    }
}
using System.Collections;
using UnityEngine;

public class Driver : MonoBehaviour
{
    private Animator _animator;

    public enum EAnimState
    {
        Drive,
        Stop
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetAnimation(EAnimState state)
    {
        if (state == EAnimState.Drive)
            _animator.SetInteger("Index", 0);
        else if (state == EAnimState.Stop)
            _animator.SetInteger("Index", 1);
    }
}

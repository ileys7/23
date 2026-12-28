using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cashier: MonoBehaviour
{
    private Animator _animator;
    private string _curAnimStateName;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetCalc()
    {
        _animator.SetTrigger("Calc");
    }

    public void SetBye()
    {
        _animator.SetTrigger("Bye");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallObject : MonoBehaviour
{
    public AudioClip audio_ball;

    private Rigidbody _rigidbody;

    public new Rigidbody rigidbody => _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_rigidbody.linearVelocity.magnitude > 0.05f)
            AudioSource.PlayClipAtPoint(audio_ball, transform.position);
    }
}

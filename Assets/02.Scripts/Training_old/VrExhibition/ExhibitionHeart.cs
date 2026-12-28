using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExhibitionHeart : MonoBehaviour
{
    private Animator _animator;
    private AudioSource _audioSource;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        _animator.SetInteger("Speed", 0);
    }

    /// <summary>
    /// 심장상태에 따른 애니메이션속도, 소리속도 변경
    /// </summary>
    /// <param name="state"></param>
    public void SetState(VrExhibition_Training.EHeartState state)
    {
        _animator.SetInteger("Speed", (int)state);
        switch (state)
        {
            case VrExhibition_Training.EHeartState.Normal:
                _audioSource.pitch = 1f;
                break;
            case VrExhibition_Training.EHeartState.Medium:
                _audioSource.pitch = 1.5f;
                break;
            case VrExhibition_Training.EHeartState.Fast:
                _audioSource.pitch = 2f;
                break;
        }
    }
}

using UnityEngine;

public class CupsAndBallsNPC : MonoBehaviour
{
    public enum ENpcState
    {
        Idle,
        Shuffle,
        ShuffleIdle,
    }

    private readonly Vector3 UpHandOffset = new Vector3(0f, 0.065f, 0f);

    private Animator _animator;

    private Transform _leftHandObj;
    private Transform _rightHandObj;
    private bool _leftIn;               // 팔겹치는 위치 조절을 위해 왼손이 몸쪽인지 체크(몸쪽으로 오는손이 밑으로 가야함)
    private float _bodyWeight;
    private ENpcState _curNpcState;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (_curNpcState == ENpcState.Idle)
            return;

        Vector3 leftPos = _leftHandObj.position + new Vector3(-0.1f, 0.16f, 0f);
        Vector3 rightPos = _rightHandObj.position + new Vector3(-0.1f, 0.16f, 0f);

        // 몸바깥쪽으로 이동하는 손이 위로 가게
        if (_leftIn)
        {
            rightPos += UpHandOffset;
            _animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 1f);
            _animator.SetIKHintPosition(AvatarIKHint.RightElbow, transform.position + transform.right + new Vector3(0f, 1.2f, 0f));
        }
        else
        {
            leftPos += UpHandOffset;
            _animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 1f);
            _animator.SetIKHintPosition(AvatarIKHint.LeftElbow, transform.position - transform.right + new Vector3(0f, 1.2f, 0f));
        }

        _animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1f);
        _animator.SetIKPosition(AvatarIKGoal.LeftHand, leftPos);
        _animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1);
        _animator.SetIKRotation(AvatarIKGoal.LeftHand, Quaternion.Euler(0f, 90f, 0f));

        //_animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 1f);
        //_animator.SetIKHintPosition(AvatarIKHint.LeftElbow, transform.position - transform.right + new Vector3(0f, 1.3f, 0f));
        //_animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 1f);
        //_animator.SetIKHintPosition(AvatarIKHint.RightElbow, transform.position + transform.right + new Vector3(0f, 1.3f, 0f));

        _animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1f);
        _animator.SetIKPosition(AvatarIKGoal.RightHand, rightPos);
        _animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1f);
        _animator.SetIKRotation(AvatarIKGoal.RightHand, Quaternion.Euler(0f, 90f, 0f));

        Vector3 lookPos = leftPos + (rightPos - leftPos) * 0.5f + new Vector3(0f, 0.2f, 0f);
        _animator.SetLookAtWeight(_bodyWeight, _bodyWeight);
        _animator.SetLookAtPosition(lookPos);

        if (_curNpcState == ENpcState.Shuffle)
        {
            _bodyWeight += Time.deltaTime;
        }
        else if (_curNpcState == ENpcState.ShuffleIdle)
        {
            _bodyWeight -= Time.deltaTime * 2f;
        }

        _bodyWeight = Mathf.Clamp(_bodyWeight, 0f, 1f);
    }

    public void PlayShuffle(GameObject objOut, GameObject objIn)
    {
        // z값이 클수록 왼쪽
        if (objOut.transform.position.z > objIn.transform.position.z)
        {
            _leftHandObj = objOut.transform;
            _rightHandObj = objIn.transform;
            _leftIn = false;
        }
        else
        {
            _rightHandObj = objOut.transform;
            _leftHandObj = objIn.transform;
            _leftIn = true;
        }

        //_bodyWeight = 0f;

        _curNpcState = ENpcState.Shuffle;
        _animator.CrossFade("Shuffle", 0.2f);
    }


    public void StopShuffle()
    {
        _curNpcState = ENpcState.ShuffleIdle;
    }

    public void SetIdle()
    {
        _curNpcState = ENpcState.Idle;
        _animator.CrossFade("Idle", 0.5f);
    }
}
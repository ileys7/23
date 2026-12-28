using UnityEngine;

public class CleaningSponge : GrabObjectBase
{
    #region Editor
    public Transform raycastStart;
    public LayerMask raycastLayerMask;
    public SnapAxis raycastAxis;
    public Texture2D brushTexture;
    public Texture2D brushRemoveTexture;
    public AudioClip audioSwipe;
    public float rayDistance;
    public float radius;
    public float strength;
    #endregion

    private Vector3 _lastPosition;
    private int collisionCount;     // 사운드 출력 체크

    private void Update()
    {
        if (Vector3.SqrMagnitude(_lastPosition - transform.position) < 0.003f)
            return;

        RaycastHit hit;
        if (Physics.Raycast(raycastStart.position,
                GetRayDirection(),
                out hit,
                rayDistance,
                LayerMask.GetMask("Interactable")))
        {
            var cleanWindow = hit.collider.GetComponent<CleanWindowObject>();
            if (cleanWindow)
            {
                cleanWindow.BlitBrush(hit.textureCoord, brushTexture, brushRemoveTexture, radius, strength);
            }

            if (collisionCount == 0)
            {
                PlaySwipeSound();
            }
            collisionCount++;
        }
        else
        {
            collisionCount = 0;
        }

        _lastPosition = transform.position;

        if (collisionCount >= 5)
        {
            PlaySwipeSound();
        }
    }

    private void OnDrawGizmos()
    {
        if (raycastStart == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(raycastStart.position, raycastStart.position + GetRayDirection() * rayDistance);
    }

    private void PlaySwipeSound()
    {
        SoundManager.Instance.PlaySound(audioSwipe, transform.position);
        collisionCount = 0;
    }

    private Vector3 GetRayDirection()
    {
        switch (raycastAxis)
        {
            case SnapAxis.X:
                return -transform.right;
            case SnapAxis.Y:
                return -transform.up;
            case SnapAxis.Z:
                return -transform.forward;
        }
        return -transform.forward;
    }
}
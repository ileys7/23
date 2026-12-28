using Oculus.Interaction.HandGrab;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class WaterSpray : GrabObjectBase, IHandGrabUseDelegate
{
    [Header("Input")]
    [SerializeField]
    private Transform _trigger;
    [SerializeField]
    private Transform _nozzle;
    [SerializeField]
    private AnimationCurve _triggerRotationCurve;
    [SerializeField]
    private SnapAxis _axis = SnapAxis.X;
    [SerializeField]
    [Range(0f, 1f)]
    private float _releaseThresold = 0.3f;
    [SerializeField]
    [Range(0f, 1f)]
    private float _fireThresold = 0.9f;
    [SerializeField]
    private float _triggerSpeed = 3f;
    [SerializeField]
    private AnimationCurve _strengthCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Output")]
    [SerializeField, Tooltip("Masks the Raycast used to find objects to make wet")]
    private LayerMask _raycastLayerMask = ~0;
    [SerializeField, Tooltip("The spread angle when spraying, larger values will make a larger area wet")]
    private float _spraySpreadAngle = 40;
    //[SerializeField, Tooltip("The spread angle when using stream, larger values will make a larger area wet")]
    //private float _streamSpreadAngle = 4;
    [SerializeField]
    private float _sprayStrength = 1.5f;
    [SerializeField]
    private int _sprayHits = 6;
    [SerializeField]
    private float _sprayRandomness = 6f;
    [SerializeField, Tooltip("The max distance of the spray, controls the raycast and shader")]
    private float _maxDistance = 2;
    [SerializeField]
    private float _dryingSpeed = 0.1f;
    //[SerializeField, Tooltip("Material for applying a stamp, should using the MeshBlitStamp shader or similar")]
    //private Material _sprayStampMaterial = null;
    //[SerializeField]
    //private Material _brushMaterial = null;
    [SerializeField, Tooltip("When not null, will be set as the '_WetBumpMap' property on wet renderers")]
    private Texture _waterBumpOverride = null;

    [SerializeField]
    private UnityEvent WhenSpray;


    private static readonly int SUBTRACT_PROPERTY = Shader.PropertyToID("_Subtract");
    private static readonly int WET_BUMPMAP_PROPERTY = Shader.PropertyToID("_WetBumpMap");
    //private static readonly int STAMP_MULTIPLIER_PROPERTY = Shader.PropertyToID("_StampMultipler");
    //private static readonly int STAMP_MATRIX_PROPERTY = Shader.PropertyToID("_StampMatrix");

    private static readonly WaitForSeconds WAIT_TIME = new WaitForSeconds(0.1f);
    private static readonly Collider[] _overlapResults = new Collider[12];

    private bool _wasFired = false;
    private float _dampedUseStrength = 0;
    private float _lastUseTime;

    #region input

    private void SprayWater()
    {
        Spray();
        WhenSpray?.Invoke();
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    public void SprayFromDesktopTest()
    {
        SprayWater();
    }
#endif

    private void UpdateTriggerRotation(float progress)
    {
        float value = _triggerRotationCurve.Evaluate(progress);
        Vector3 angles = _trigger.localEulerAngles;
        if ((_axis & SnapAxis.X) != 0)
        {
            angles.x = value;
        }
        if ((_axis & SnapAxis.Y) != 0)
        {
            angles.y = value;
        }
        if ((_axis & SnapAxis.Z) != 0)
        {
            angles.z = value;
        }
        _trigger.localEulerAngles = angles;
    }
    #endregion

    private void Spray()
    {
        StartCoroutine(StampRoutine(_sprayHits, _sprayRandomness, _spraySpreadAngle, _sprayStrength));
    }

    private IEnumerator StampRoutine(int stampCount, float randomness, float spread, float strength)
    {
        //StartStamping();
        Pose originalPose = new Pose(_nozzle.transform.position, _nozzle.transform.rotation);

        for (int i = 0; i < stampCount; i++)
        {
            yield return WAIT_TIME;
            Pose randomPose = originalPose;
            randomPose.rotation =
                randomPose.rotation *
                Quaternion.Euler(
                    Random.Range(-randomness, randomness),
                    Random.Range(-randomness, randomness),
                    0f);

            Stamp(randomPose, _maxDistance, spread, strength);
        }
        //StartDrying();
    }

    //private void StartStamping()
    //{
    //    _sprayStampMaterial.SetFloat(SUBTRACT_PROPERTY, 0);
    //}

    //private void StartDrying()
    //{
    //    _sprayStampMaterial.SetMatrix(STAMP_MATRIX_PROPERTY, Matrix4x4.zero);
    //    _sprayStampMaterial.SetFloat(SUBTRACT_PROPERTY, _dryingSpeed);
    //}

    private void Stamp(Pose pose, float maxDistance, float angle, float strength)
    {
        //_sprayStampMaterial.SetMatrix(STAMP_MATRIX_PROPERTY, CreateStampMatrix(pose, angle));
        //_sprayStampMaterial.SetFloat(STAMP_MULTIPLIER_PROPERTY, strength);

        float radius = Mathf.Tan(Mathf.Deg2Rad * angle / 2) * maxDistance;
        Vector3 startPoint = pose.position + pose.forward * radius;
        Vector3 endPoint = pose.position + pose.forward * maxDistance;
        int hitCount = Physics.OverlapCapsuleNonAlloc(startPoint, endPoint, radius, _overlapResults, _raycastLayerMask.value, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hitCount; i++)
        {
            var window = _overlapResults[i].GetComponent<CleanWindowObject>();
            if (window)
            {
                //window.sprayMaterial.SetMatrix(STAMP_MATRIX_PROPERTY, CreateStampMatrix(pose, angle));
                //window.sprayMaterial.SetFloat(STAMP_MULTIPLIER_PROPERTY, strength);
                window.BlitSpray(pose, angle, maxDistance, strength);
                //RenderSplash();
            }
        }
    }

    public void BeginUse()
    {
        _dampedUseStrength = 0f;
        _lastUseTime = Time.realtimeSinceStartup;
    }

    public void EndUse()
    {

    }

    public float ComputeUseStrength(float strength)
    {
        Debug.Log("ComputeUseStrength " + strength);
        float delta = Time.realtimeSinceStartup - _lastUseTime;
        _lastUseTime = Time.realtimeSinceStartup;
        if (strength > _dampedUseStrength)
        {
            _dampedUseStrength = Mathf.Lerp(_dampedUseStrength, strength, _triggerSpeed * delta);
        }
        else
        {
            _dampedUseStrength = strength;
        }
        float progress = _strengthCurve.Evaluate(_dampedUseStrength);
        UpdateTriggerProgress(progress);
        return progress;
    }

    private void UpdateTriggerProgress(float progress)
    {
        UpdateTriggerRotation(progress);

        if (progress >= _fireThresold && !_wasFired)
        {
            _wasFired = true;
            SprayWater();
        }
        else if (progress <= _releaseThresold)
        {
            _wasFired = false;
        }
    }
}


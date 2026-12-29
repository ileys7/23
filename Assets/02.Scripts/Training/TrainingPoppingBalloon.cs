using System.Collections.Generic;
using UnityEngine;

public sealed class TrainingPoppingBalloon : TrainingReachScene
{
    [SerializeField] private CapsuleCollider balloonPrefab;
    [SerializeField] private ParticleSystem popEffect;
    [SerializeField] private AudioClip popSound;

    private static readonly Color[] Colors =
    {
        Color.red, Color.yellow, Color.cyan, Color.green, Color.magenta, Color.white
    };

    private readonly List<CapsuleCollider> _balloons = new List<CapsuleCollider>();
    private MaterialPropertyBlock _color;
    private int _spawned;
    private int _popped;
    private float _nextSpawn;
    private EDifficulty _difficulty;

    public override ETrainingType TrainingType => ETrainingType.PoppingBalloon;

    protected override void OnInit()
    {
        base.OnInit();
        _color = new MaterialPropertyBlock();
    }

    protected override void OnStartTraining() { }

    protected override void OnStartQuestion()
    {
        _difficulty = TrainingManager.Instance.Difficulty;
        _nextSpawn = Time.time + 1f;
        _popped = _spawned = 0;
        SetTimer(60f, false);
    }

    protected override void UpdateActivity()
    {
        for (int i = _balloons.Count - 1; i >= 0; i--)
        {
            if (_balloons[i] == null)
                _balloons.RemoveAt(i);
        }

        if (Time.time >= _nextSpawn)
            Spawn();
    }

    private void Spawn()
    {
        var origin = GetPlayerTransform();
        var center = new Vector3(0f, 1.2f, 0.4f);
        Vector3 offset;
        Vector3 velocity;
        float interval;

        switch (_difficulty)
        {
            case EDifficulty.Easy:
                offset = Random.onUnitSphere * Random.Range(0f, 0.45f);
                offset.z = Random.Range(0f, 0.16f);
                velocity = Vector3.up * 0.12f;
                interval = Random.Range(0.2f, 1f);
                break;
            case EDifficulty.Normal:
                offset = new Vector3(Random.Range(-0.4f, 0.4f), -0.45f, Random.Range(0f, 0.25f));
                velocity = Vector3.up * 0.45f;
                interval = Random.Range(0.7f, 1f);
                break;
            default:
                Vector2 spread = Random.insideUnitCircle * Random.Range(0.75f, 1f);
                offset = new Vector3(spread.x, spread.y * 0.7f, Random.Range(0f, 0.28f));
                velocity = -offset * 0.9f + Vector3.up * 0.15f;
                interval = Random.Range(0.8f, 1.2f);
                break;
        }

        var balloon = Instantiate(balloonPrefab, origin.TransformPoint(center + offset), origin.rotation, transform);
        balloon.attachedRigidbody.linearVelocity = origin.TransformDirection(velocity);
        _color.SetColor("_BaseColor", Colors[Random.Range(0, Colors.Length)]);
        balloon.GetComponentInChildren<Renderer>().SetPropertyBlock(_color);
        _balloons.Add(balloon);
        Destroy(balloon.gameObject, 4f);
        _spawned++;
        _nextSpawn = Time.time + interval;
        UpdateScore();
    }

    protected override void Touch(Vector3 position)
    {
        for (int i = _balloons.Count - 1; i >= 0; i--)
        {
            var balloon = _balloons[i];
            if (balloon != null && (balloon.ClosestPoint(position) - position).sqrMagnitude <= 0.045f * 0.045f)
                Pop(balloon);
        }
    }

    protected override void Select(Collider target)
    {
        if (target is CapsuleCollider balloon)
            Pop(balloon);
    }

    private void Pop(CapsuleCollider balloon)
    {
        if (!_balloons.Remove(balloon))
            return;

        var center = balloon.bounds.center;
        balloon.GetComponentInChildren<Renderer>().GetPropertyBlock(_color);
        var effect = Instantiate(popEffect, center, Quaternion.identity, transform);
        var main = effect.main;
        main.startColor = _color.GetColor("_BaseColor");
        effect.Play();
        PlaySound(popSound, center);
        balloon.gameObject.SetActive(false);
        Destroy(balloon.gameObject);
        _popped++;
        UpdateScore();
    }

    private void UpdateScore()
    {
        Score.Value = _spawned == 0 ? 0 : _popped * 100 / _spawned;
    }

    public override void EndQuestion()
    {
        if (IsProgressQuestion)
            EndTraining();
    }

    protected override void OnEndQuestion() { }

    protected override void OnEndTraining()
    {
        UIManagerVR.Instance.GetUI<UI_Timer>().Close();
        foreach (var balloon in _balloons)
        {
            if (balloon != null)
                Destroy(balloon.gameObject);
        }
        _balloons.Clear();
    }
}

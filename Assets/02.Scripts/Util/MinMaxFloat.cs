using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public struct MinMaxFloat
{
    [SerializeField, HorizontalGroup("minMax")]
    public float min;
    [SerializeField, HorizontalGroup("minMax")]
    public float max;

    public MinMaxFloat(float min, float max)
    {
        this.min = min;
        this.max = max;
    }

    public float GetRandom()
    {
        return Random.Range(min, max);
    }
}
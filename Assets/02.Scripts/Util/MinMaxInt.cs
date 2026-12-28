using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public struct MinMaxInt
{
    [SerializeField, HorizontalGroup("minMax")]
    public int min;
    [SerializeField, HorizontalGroup("minMax")]
    public int max;

    public int GetRandom()
    {
        return Random.Range(min, max + 1);
    }
}
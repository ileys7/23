using UnityEngine;

public class PicturePuzzlePieceObject : GrabObjectBase
{
    private int _correctIndex;
    private int _slotIndex;
    private BoxCollider _collider;

    public int CorrectIndex => _correctIndex;

    public int SlotIndex
    {
        get => _slotIndex;
        set => _slotIndex = value;
    }

    protected override void Awake()
    {
        base.Awake();

        _collider = GetComponent<BoxCollider>();
    }

    public void Init(int correctIndex)
    {
        _correctIndex = correctIndex;
    }

    public Bounds GetBounds()
    {
        Vector3 offset = new Vector3(0.1f, 0f, 0f);
        //Debug.Log("!!! " + _collider.bounds);
        return new Bounds(_collider.bounds.center, _collider.bounds.size + offset);
    }

    public void SetImage(Texture2D texture)
    {
        var material = GetComponent<MeshRenderer>().material;
        material.SetTexture("_BaseMap", texture);
    }
}
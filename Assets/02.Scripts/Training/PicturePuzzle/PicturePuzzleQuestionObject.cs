using UnityEngine;

public class PicturePuzzleQuestionObject : MonoBehaviour
{
    #region Editor
    public MeshRenderer imageRenderer;
    #endregion

    public void SetImage(Texture2D texture)
    {
        var material = imageRenderer.material;
        material.SetTexture("_BaseMap", texture);
    }

    public void SetEnableImage(bool enable)
    {
        imageRenderer.gameObject.SetActive(enable);
    }
}
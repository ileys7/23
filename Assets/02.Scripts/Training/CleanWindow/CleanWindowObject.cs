using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class CleanWindowObject : MonoBehaviour
{
    #region Editor
    public Material sprayMaterial;
    public Material brushMaterial;
    public Material abbBrushMaterial;
    public Mesh mesh;
    #endregion

    private static readonly int MAIN_TEX = Shader.PropertyToID("_MainTex");
    private static readonly int WET_MAP_PROPERTY = Shader.PropertyToID("_WetMap");
    private static readonly int BRUSH_MAP_PROPERTY = Shader.PropertyToID("_BrushMap");
    private static readonly int STAMP_MULTIPLIER_PROPERTY = Shader.PropertyToID("_StampMultipler");
    private static readonly int STAMP_MATRIX_PROPERTY = Shader.PropertyToID("_StampMatrix");
    //private static readonly Collider[] _overlapResults = new Collider[12];

    [ShowInInspector, NonSerialized]
    private RenderTexture _sprayRenderTexture;
    [ShowInInspector, NonSerialized]
    private RenderTexture _brushRenderTexture;

    private MaterialPropertyBlock _propertyBlock;
    private Texture2D _resultTexture;

    private void Start()
    {
        int textureSize = 256;
        _resultTexture = new Texture2D(textureSize, textureSize);

        _sprayRenderTexture = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.RHalf);
        _brushRenderTexture = new RenderTexture(textureSize, textureSize, 0, RenderTextureFormat.RHalf);

        var renderer = GetComponent<Renderer>();
        _propertyBlock = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetTexture(WET_MAP_PROPERTY, _sprayRenderTexture);
        _propertyBlock.SetTexture(BRUSH_MAP_PROPERTY, _brushRenderTexture);
        renderer.SetPropertyBlock(_propertyBlock);
    }

    public void BlitSpray(Pose pose, float angle, float maxDistance, float strength)
    {
        Blit(sprayMaterial, _sprayRenderTexture, pose, angle, strength, maxDistance);
    }

    public void BlitBrush(Vector2 uv, Texture2D brushTexture, Texture2D brushRemoveTexture, float radius, float strength)
    {
        int resolution = _brushRenderTexture.width;
        float ratioHalf = radius / resolution;
        Vector2 uvWet = uv - new Vector2(ratioHalf, ratioHalf);
        uv *= resolution;
        
        //Debug.Log("ww " + uvWet + "  / " + ratioHalf);

        var previous = RenderTexture.active;
        RenderTexture.active = _brushRenderTexture;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0, resolution, resolution, 0);      // setup matrix for correct size

        abbBrushMaterial.SetFloat("_Strength", strength);
        abbBrushMaterial.SetTexture("_WetTex", _sprayRenderTexture);
        abbBrushMaterial.SetVector("_WetTexUV", uvWet);
        abbBrushMaterial.SetFloat("_WetTexRatio", ratioHalf * 2f);

        // 브러시 랜더 텍스쳐에 그린다.
        Graphics.DrawTexture(new Rect(uv.x - radius,
            (_brushRenderTexture.height - uv.y) - radius, 
            (radius * 2f), 
            (radius * 2f)), brushTexture, abbBrushMaterial);

        // 스프레이 물기도 없앤다.
        RenderTexture.active = _sprayRenderTexture;
        Graphics.DrawTexture(new Rect(uv.x - radius,
            (_brushRenderTexture.height - uv.y) - radius,
            (radius * 2f),
            (radius * 2f)), brushRemoveTexture);

        GL.PopMatrix();
        RenderTexture.active = previous;
    }

    public float GetCleanPercent()
    {
        var previous = RenderTexture.active;
        RenderTexture.active = _brushRenderTexture;
        _resultTexture.ReadPixels(new Rect(0, 0, _resultTexture.width, _resultTexture.height), 0, 0, false);
        _resultTexture.Apply();
        RenderTexture.active = previous;
        float total = 0f;
        for (int i = 0; i < _resultTexture.height; i++)
        {
            for (int j = 0; j < _resultTexture.width; j++)
            {
                Color color = _resultTexture.GetPixel(i, j);
                total += color.r;
            }
        }

        return total / (_resultTexture.width * _resultTexture.height);
    }

    private void Blit(Material material, RenderTexture renderTexture, Pose pose, float angle, float strength, float maxDistance)
    {
        material.SetMatrix(STAMP_MATRIX_PROPERTY, CreateStampMatrix(pose, angle, maxDistance));
        material.SetFloat(STAMP_MULTIPLIER_PROPERTY, strength);

        if (renderTexture == null)
        {
            throw new NullReferenceException("MeshBlit.Blit must have a RenderTexture assigned");
        }
        if (material == null)
        {
            throw new NullReferenceException("MeshBlit.Blit must have a Material assigned");
        }
        if (mesh == null)
        {
            throw new NullReferenceException("MeshBlit.Blit's MeshFilter has no mesh");
        }

        RenderTexture temp = RenderTexture.GetTemporary(renderTexture.descriptor);
        Graphics.Blit(renderTexture, temp);

        material.SetTexture(MAIN_TEX, temp);

        var previous = RenderTexture.active;
        RenderTexture.active = renderTexture;
        material.SetPass(0);
        Graphics.DrawMeshNow(mesh, transform.localToWorldMatrix);
        RenderTexture.active = previous;

        material.SetTexture(MAIN_TEX, null);
        RenderTexture.ReleaseTemporary(temp);
    }

    private Matrix4x4 CreateStampMatrix(Pose pose, float angle, float maxDistance)
    {
        Matrix4x4 viewMatrix = Matrix4x4.TRS(pose.position, pose.rotation, Vector3.one).inverse;
        viewMatrix.m20 *= -1f;
        viewMatrix.m21 *= -1f;
        viewMatrix.m22 *= -1f;
        viewMatrix.m23 *= -1f;
        return GL.GetGPUProjectionMatrix(Matrix4x4.Perspective(angle, 1, 0, maxDistance), true) * viewMatrix;
    }


    //private void SetBlitsPerSecond(float value)
    //{
    //    _blitsPerSecond = value;
    //    _waitForSeconds = value > 0 ? new WaitForSeconds(1 / _blitsPerSecond) : null;
    //}
}

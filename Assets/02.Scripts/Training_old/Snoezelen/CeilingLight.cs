using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CeilingLight : MonoBehaviour
{
    [System.Serializable]
    public class LightInfo
    {
        public Texture texture;
        public Color baseColor;
        [ColorUsage(false, true)]
        public Color emissionColor;
        public Sprite uiImage;
        public VRButton uiButton;
        public AudioClip bgm;
    }

    public List<LightInfo> lightList = new List<LightInfo>();
    public UI_CeilingLightQuestion uiCeilingLightQuestion;

    private AudioSource _audioBgm;
    private Renderer _renderer;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        for (int i = 0; i < lightList.Count; i++)
        {
            int index = i;
            lightList[index].uiButton.GetComponent<Button>().image.sprite = lightList[index].uiImage;
            lightList[index].uiButton.onDown.AddListener(() =>
            {
                SetLight(index);
                uiCeilingLightQuestion.Close();
            });
        }
    }

    private void Update()
    {
    }
    private void Start()
    {
        SetLight(0);
    }

    public void SetLight(int idx)
    {
        if (idx >= lightList.Count)
            return;

        _renderer.material.SetColor("_BaseColor", lightList[idx].baseColor);
        _renderer.material.SetColor("_EmissionColor", lightList[idx].emissionColor);
        _renderer.material.SetTexture("_BaseMap", lightList[idx].texture);
        _renderer.material.SetTexture("_EmissionMap", lightList[idx].texture);

        if (_audioBgm != null)
            Destroy(_audioBgm.gameObject);

        _audioBgm = SoundManager.Instance.PlaySoundLoop(lightList[idx].bgm, transform.position);

        if (_audioBgm != null)
        {
            _audioBgm.transform.SetParent(TrainingBase.Instance.PlayerController.transform);
            _audioBgm.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        }
    }

    public void StartQuestion()
    {
        LightInfo info = Util.GetRandomListItem(lightList);
        uiCeilingLightQuestion.Open(info.uiImage);
    }

    public void PlayBgm(bool play)
    {
        if (_audioBgm == null)
            return;

        if (play)
            _audioBgm.Play();
        else
            _audioBgm.Pause();
    }
}

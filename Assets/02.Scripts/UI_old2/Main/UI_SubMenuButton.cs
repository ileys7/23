using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UI_SubMenuButton : MonoBehaviour
{
    public Text text_title;
    public Text text_sub;
    public Image image_image;
    //public VRButton button_select;

    private SceneType _sceneType;
    private int _settingParam;

    private void Start()
    {
        GetComponent<VRButton>().onDown.AddListener(() =>
        {
            TrainingManager_old.Instance.LoadScene(_sceneType, _settingParam);
        });
    }
    public void SetInfo(SceneType sceneType, string title, string sub, Sprite image, int settingParam)
    {
        _sceneType = sceneType;
        _settingParam = settingParam;

        text_title.text = title;
        text_sub.text = sub;
        image_image.sprite = image;
    }
}

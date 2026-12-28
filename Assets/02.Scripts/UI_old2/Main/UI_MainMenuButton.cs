using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class UI_MainMenuButton: MonoBehaviour
{
    [LabelText("씬")]
    public SceneType scene;
    [LabelText("훈련명")]
    public string trainingName;
    [LabelText("훈련설명")]
    public string trainingExplain;
    [LabelText("훈련이미지")]
    public Sprite image;
    [LabelText("서브메뉴")]
    public List<UI_SubMenu.SubMenuInfo> subMenuList = new List<UI_SubMenu.SubMenuInfo>();

    private VRButton _button;

    private void Awake()
    {
        _button = GetComponent<VRButton>();
        _button.onDown.AddListener(() => 
        {
            if (subMenuList.Count > 0)
            {
                UI_SubMenu uiSubMenu = FindObjectOfType<UI_SubMenu>(true);
                uiSubMenu.Open(scene, trainingName, trainingExplain, subMenuList);
            }
            else
            {
                TrainingManager_old.Instance.LoadScene(scene, -1);
            }
        });
    }
}

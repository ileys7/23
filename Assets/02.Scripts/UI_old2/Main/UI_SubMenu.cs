using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_SubMenu: MonoBehaviour
{
    public enum ButtonType
    {
        Yellow,
        Green,
        Violet,
    }

    [System.Serializable]
    public class SubMenuInfo
    {
        public ButtonType buttonType;
        public string title;
        public string sub;
        public int settingParam;
    }

    public Text text_ttile;
    public Text text_explain;
    public VRButton button_exit;

    public UI_SubMenuButton[] buttons;

    //public VRButton button_easy;
    //public VRButton button_noraml;
    //public VRButton button_hard;

    private SceneType _scene;
    private List<UI_SubMenuButton> _curButtonList = new List<UI_SubMenuButton>();

    //private string _trainingName;
    //private string _explain;

    private void Start()
    {
        //button_easy.onDown.AddListener(() => 
        //{
        //    LoadScene(_scene, TrainingDifficulty.Easy);
        //});
        //button_noraml.onDown.AddListener(() =>
        //{
        //    LoadScene(_scene, TrainingDifficulty.Normal);
        //});
        //button_hard.onDown.AddListener(() =>
        //{
        //    LoadScene(_scene, TrainingDifficulty.Hard);
        //});
        button_exit.onDown.AddListener(() =>
        {
            Close();
        });

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].gameObject.SetActive(false);
        }

        gameObject.SetActive(false);
    }

    public void Open(SceneType scene, string trainingName, string explain, List<SubMenuInfo> subMenuInfoList)
    {
        ClearButton();

        UI_SelectTraining_old uiSelectTraining = FindObjectOfType<UI_SelectTraining_old>(true);
        uiSelectTraining.gameObject.SetActive(false);
        gameObject.SetActive(true);

        _scene = scene;
        text_ttile.text = trainingName;
        text_explain.text = explain.Replace("\\n", "\n");

        // 버튼생성
        float width = 594f;
        float startX = width * -(subMenuInfoList.Count - 1) * 0.5f;
        for (int i = 0; i < subMenuInfoList.Count; i++)
        {
            var button = buttons[(int)subMenuInfoList[i].buttonType];
            var inst = Instantiate(button);
            inst.gameObject.SetActive(true);
            inst.SetInfo(scene, subMenuInfoList[i].title, subMenuInfoList[i].sub, null, subMenuInfoList[i].settingParam);
            inst.transform.SetParent(transform);
            inst.transform.localScale = Vector3.one;
            inst.transform.localPosition = new Vector3(startX + (i * width), 116f, 0f);

            _curButtonList.Add(inst);
        }


        //if (hasDifficulty)
        //{
        //    button_easy.gameObject.SetActive(true);
        //    button_noraml.gameObject.SetActive(true);
        //    button_hard.gameObject.SetActive(true);
        //}
        //else
        //{
        //    button_easy.gameObject.SetActive(false);
        //    button_noraml.gameObject.SetActive(true);
        //    button_hard.gameObject.SetActive(false);
        //}
    }

    public void Close()
    {
        gameObject.SetActive(false);
        UI_SelectTraining_old uiSelectTraining = FindObjectOfType<UI_SelectTraining_old>(true);
        uiSelectTraining.gameObject.SetActive(true);
    }

    private void ClearButton()
    {
        for (int i = 0; i < _curButtonList.Count; i++)
        {
            Destroy(_curButtonList[i].gameObject);
        }
        _curButtonList.Clear();
    }
}

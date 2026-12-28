using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Menu : UIBase
{
    #region Editor
    public TextMeshProUGUI textTitle;
    public TextMeshProUGUI textTraining;
    public Button buttonMenu;

    public GameObject subMenu;
    public Button buttonStartScene;
    public Button buttonRestart;
    public Button buttonReturn;

    public FPSCounter fpsCounter;
    #endregion

    private TrainingSceneBase _scene;

    private void Start()
    {
        _scene = FindObjectOfType<TrainingSceneBase>();

        buttonMenu.onClick.AddListener(() => EnableSubMenu(true));
        buttonStartScene.onClick.AddListener(() => _scene.LoadStartScene());
        buttonRestart.onClick.AddListener(() =>_scene.Restart());
        buttonReturn.onClick.AddListener(() => EnableSubMenu(false));

        textTitle.text = _scene.CurTrainingData.TrainingName;

        EnableSubMenu(false);
    }

    private void Update()
    {
        textTraining.text = $"진행 {_scene.CurQuestionCount.Value} / {_scene.CurTrainingData.TrainingCount}\n" +
                            $"점수 {_scene.Score.Value} / {Define.TOTAL_SCORE}\n";
                            //+ $"FPS {(int)fpsCounter.FPS}";
    }

    private void EnableSubMenu(bool enable)
    {
        subMenu.gameObject.SetActive(enable);
        buttonMenu.gameObject.SetActive(!enable);
    }
}
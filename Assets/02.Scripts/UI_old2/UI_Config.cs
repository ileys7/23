using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class UI_Config : MonoBehaviour
{
    private static UI_Config _instance = null;

    public static UI_Config Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<UI_Config>();
                if (_instance == null)
                {
                    GameObject obj = Instantiate(Resources.Load("UI/UI_Config") as GameObject);
                    _instance = obj.GetComponent<UI_Config>();
                }
            }

            return _instance;
        }
    }

    public Text text_trainingName;
    public VRButton button_restart;
    public VRButton button_exit;
    public VRButton button_recenter;
    public VRButton button_close;
    public VRButton button_heigtUp;
    public VRButton button_heightDown;
    public Text text_height;

    private Vector3 _distToPlayer;

    private void Awake()
    {
        button_restart.onDown.AddListener(() => TrainingManager_old.Instance.RestartScene());
        button_exit.onDown.AddListener(() => TrainingManager_old.Instance.LoadMainScene());
        button_recenter.onDown.AddListener(() => SetRecenter());
        button_close.onDown.AddListener(() => Close());

        button_heigtUp.onDown.AddListener(() => HeightUp());
        button_heightDown.onDown.AddListener(() => HeightDown());
    }

    private void Update()
    {
        text_height.text = TrainingBase.Instance.HeightLevel.ToString();

        // 플레이어가 이동하더라도 위치가 고정되게 한다.
        transform.position = TrainingBase.Instance.PlayerController.transform.position + _distToPlayer;
    }

    public void Open()
    {
        TrainingBase.Instance.SetUIToLookAtCamera(UI_Config.Instance.transform, new Vector3(0f, -0.1f, 0.4f));

        text_trainingName.text = TrainingBase.Instance.TrainingName;
        gameObject.SetActive(true);

        _distToPlayer = transform.position - TrainingBase.Instance.PlayerController.transform.position;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void SetRecenter()
    {
        Close();
        UI_Recenter.Instance.SetRecenter();
    }

    private void HeightUp()
    {
        TrainingBase.Instance.PlayerHeightUp();
    }

    private void HeightDown()
    {
        TrainingBase.Instance.PlayerHeightDown();
    }
}

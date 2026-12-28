using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_TrainingTutorial : MonoBehaviour
{
    public VRButton button_close;
    
    private void Awake()
    {
        Close();
        button_close.onDown.AddListener(Close);
    }

    public void Open()
    {
        UI_SelectTraining_old uiSelectTraining = FindObjectOfType<UI_SelectTraining_old>(true);
        uiSelectTraining.gameObject.SetActive(false);

        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);

        UI_SelectTraining_old uiSelectTraining = FindObjectOfType<UI_SelectTraining_old>(true);
        uiSelectTraining.gameObject.SetActive(true);
    }
}

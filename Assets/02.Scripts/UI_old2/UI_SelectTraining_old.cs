using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class UI_SelectTraining_old : MonoBehaviour
{
    public VRButton button_Tutorial;

    private void Awake()
    {
        button_Tutorial.onDown.AddListener(() => 
        {
            UI_TrainingTutorial uiTutorial = FindObjectOfType<UI_TrainingTutorial>(true);
            uiTutorial.Open();
        });
    }
}

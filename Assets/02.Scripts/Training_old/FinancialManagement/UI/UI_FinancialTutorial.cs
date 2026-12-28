using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_FinancialTutorial : MonoBehaviour
{
    public enum TutorialType
    {
        Grab,
        Click
    }

    public GameObject grabTutorial;
    public GameObject clickTutorial;

    private void Awake()
    {
        Close();
    }

    public void OpenTutorial(TutorialType type)
    {
        switch (type)
        {
            case TutorialType.Grab:
                grabTutorial.SetActive(true);
                break;
            case TutorialType.Click:
                clickTutorial.SetActive(true);
                break;
        }
    }

    public void Close()
    {
        grabTutorial.SetActive(false);
        clickTutorial.SetActive(false);
    }
}

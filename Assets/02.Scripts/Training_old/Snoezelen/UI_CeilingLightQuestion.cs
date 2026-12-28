using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_CeilingLightQuestion : MonoBehaviour
{
    public Image image_question;

    private void Awake()
    {
        Close();
    }

    public void Open(Sprite sprite)
    {
        image_question.sprite = sprite;
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
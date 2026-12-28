using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UI_MoveLeftRight))]
public class UI_SnoezelenMove: MonoBehaviour
{
    public Image image_training;
    public Text text_name;
    public UI_MoveLeftRight uiMove;

    private RelativePositioner _positioner;

    private void Awake()
    {
        _positioner = GetComponent<RelativePositioner>();
    }

    public void ChangeTraining(string name, Transform trans, Sprite image)
    {
        text_name.text = name;
        image_training.sprite = image;
        //_positioner.SetPlayerTransform(trans);
    }
}

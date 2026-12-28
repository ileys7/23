using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

/// <summary>
/// TrainingObject에 가격정보 추가
/// </summary>
public class TrainingObjectPrice : TrainingObject
{
    [SerializeField, LabelText("이름"), LabelWidth(40)]
    private string _name;
    [SerializeField, LabelText("가격"), LabelWidth(40)]
    private int _price;

    public string Name => _name;
    public int Price => _price;
}

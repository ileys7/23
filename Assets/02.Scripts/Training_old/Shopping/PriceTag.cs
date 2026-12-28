using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PriceTag: MonoBehaviour
{
    public TrainingObjectPrice targetObject;

    private Text _text_name;
    private Text _text_price;

    private void Awake()
    {
        _text_name = transform.Find("Text_Name").GetComponent<Text>();
        _text_price = transform.Find("Text_Price").GetComponent<Text>();
    }

    private void Start()
    {
        if (targetObject == null)
            return;

        _text_name.text = targetObject.Name;
        _text_price.text = string.Format("{0:N0}원", targetObject.Price);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_CheckOut: MonoBehaviour
{
    public Text text_suggestionPrice;
    public Text text_totalPrice;
    public Text text_objectPrice;

    private void Update()
    {
        text_suggestionPrice.text = string.Format("제시가격 : {0:N0}원", Shopping_Training.GetInstance().AnswerPrice);
        text_totalPrice.text = string.Format("총 가격 : {0:N0}원", Shopping_Training.GetInstance().CurPrice);
    }

    public void SetObjectPrice(string objectName, int price)
    {
        text_objectPrice.text = string.Format("{0}\n{1:N0}원", objectName, price);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UI_ImageActivityExam : MonoBehaviour
{
    public Text text_message;
    public VRButton[] button_examples;

    private void Awake()
    {
        Close();
    }

    public void Init(UnityAction<int> onDownButton)
    {
        for (int i = 0; i < button_examples.Length; i++)
        {
            int index = i;
            button_examples[i].onDown.AddListener(() => onDownButton(index));
        }
    }

    public void Open(string message, List<string> exampleList)
    {
        gameObject.SetActive(true);

        text_message.text = message;

        for (int i = 0; i < exampleList.Count; i++)
        {
            Text text = button_examples[i].GetComponentInChildren<Text>();
            text.text = exampleList[i];
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}

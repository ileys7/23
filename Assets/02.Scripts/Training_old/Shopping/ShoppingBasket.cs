using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShoppingBasket: MonoBehaviour
{
    private List<TrainingObjectPrice> _objectList = new List<TrainingObjectPrice>(); // 바구니안 오브젝트

    // Link
    public TrainingObjectTrigger trainingObjectTrigger;

    public List<TrainingObjectPrice> ObjectList => _objectList;

    private void Awake()
    {
        trainingObjectTrigger.EventTriggerEnter += OnObjectTriggerEnter;
        trainingObjectTrigger.EventTriggerExit += OnObjectTriggerExit;
    }
   
    private void OnObjectTriggerEnter(TrainingObject obj)
    {
        if (!(obj is TrainingObjectPrice))
            return;
        TrainingObjectPrice objPrice = obj as TrainingObjectPrice;

        if (_objectList.Contains(objPrice))
            return;

        _objectList.Add(objPrice);
    }

    private void OnObjectTriggerExit(TrainingObject obj)
    {
        if (!(obj is TrainingObjectPrice))
            return;

        _objectList.Remove(obj as TrainingObjectPrice);
    }

    private void Update()
    {
        for (int i = 0; i < _objectList.Count; i++)
        {
            if (_objectList[i].transform.parent != transform)
            {
                if (!_objectList[i].isGrabbed)
                    _objectList[i].transform.SetParent(transform);
            }
        }
    }
}

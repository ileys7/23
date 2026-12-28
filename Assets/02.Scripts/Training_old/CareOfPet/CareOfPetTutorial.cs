using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CareOfPetTutorial : MonoBehaviour
{
    public enum TargetObjectType
    {
        Rattle,
        Head,
        Mouth,
        Ball,
        Gum,
        Feed,
        Shake
    }

    [System.Serializable]
    public class TutorialInfo
    {
        public string message;
        public AudioClip audio;
        public TargetObjectType targetType;
    }

    public List<TutorialInfo> tutorialList = new List<TutorialInfo>();
    public Text textMessage;
    public VRButton buttonNext;
    public VRButton buttonExit;
    public GameObject arrow;

    private int _curIndex;

    private void Awake()
    {
        gameObject.SetActive(false);
        arrow.SetActive(false);

        buttonNext.onDown.AddListener(OnNext);
        buttonExit.onDown.AddListener(Close);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        _curIndex = 0;

        OnNext();

        GameObject obj = FindTargetObject(tutorialList[_curIndex].targetType);
    }

    public void Close()
    {
        gameObject.SetActive(false);
        arrow.gameObject.SetActive(false);
    }

    private void OnNext()
    {
        if (_curIndex >= tutorialList.Count)
        {
            Close();
            return;
        }

        textMessage.text = tutorialList[_curIndex].message;
        CareOfPet_Training.Instance.PlaySound(tutorialList[_curIndex].audio);

        GameObject obj = FindTargetObject(tutorialList[_curIndex].targetType);

        if (obj != null)
        {
            arrow.gameObject.SetActive(true);
            arrow.transform.position = obj.transform.position + (Vector3.up * 0.1f);
            arrow.transform.SetParent(obj.transform);
            arrow.transform.rotation = Quaternion.identity;
        }

        _curIndex++;
    }

    private GameObject FindTargetObject(TargetObjectType type)
    {
        switch (type)
        {
            case TargetObjectType.Rattle:
                return CareOfPet_Training.GetInstance().Rattle.gameObject;
            case TargetObjectType.Head:
                return CareOfPet_Training.GetInstance().pet._headTrigger.gameObject;
            case TargetObjectType.Mouth:
                return CareOfPet_Training.GetInstance().pet._mouthTrigger.gameObject;
            case TargetObjectType.Ball:
                return CareOfPet_Training.GetInstance().Ball.gameObject;
            case TargetObjectType.Gum:
                return CareOfPet_Training.GetInstance().Gum.gameObject;
            case TargetObjectType.Feed:
                return CareOfPet_Training.GetInstance().Feed.gameObject;
            case TargetObjectType.Shake:
                return CareOfPet_Training.GetInstance().pet._rightLegTrigger.gameObject;
        }

        return null;
    }
}

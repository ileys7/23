using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UI_Snoezelen : MonoBehaviour
{
    public enum Page
    {
        CeilingLight,
        ImageActivity,
    }

    public Vector3 offsetPosition;
    public VRButton button_question;
    public List<Canvas> pageList = new List<Canvas>();

    private List<Canvas> _uiOrderList = new List<Canvas>();

    private void Awake()
    {
        button_question.gameObject.SetActive(false);
    }

    private void Start()
    {
        for (int i = 0; i < pageList.Count; i++)
        {
            pageList[i].gameObject.SetActive(false);
        }

        button_question.onDown.AddListener(() => 
        {
            Snoezelen_Training.GetInstance().StartDetailQuestion();
        });

        //button_exit.onDown.AddListener(() => 
        //{
        //    if (_uiOrderList.Count == 1)
        //    {
        //        // 나가기
        //        SceneManager.LoadScene(TrainingDefine.GetSceneName(SceneType.Main));
        //    }
        //    else
        //    {
        //        _uiOrderList[_uiOrderList.Count - 1].gameObject.SetActive(false);
        //        _uiOrderList.RemoveAt(_uiOrderList.Count - 1);
        //        _uiOrderList[_uiOrderList.Count - 1].gameObject.SetActive(true);
        //    }

        //});

        //SetPage(Page.Move);
    }

    public void UpdateUIPos(Transform trans)
    {
        Vector3 pos = trans.position;
        pos += trans.forward * offsetPosition.z;
        pos += trans.right * offsetPosition.x;
        pos.y = trans.position.y + offsetPosition.y;
        transform.position = pos;

        Vector3 dir = trans.position - transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        transform.eulerAngles = euler;
    }

    private void UpdateUICameraPos()
    {
        OVRPlayerController playerCtrl = Snoezelen_Training.Instance.PlayerController;
        Transform cameraTransform = Snoezelen_Training.Instance.CameraRig.centerEyeAnchor.transform;

        Vector3 pos = cameraTransform.position;
        pos += cameraTransform.forward * offsetPosition.z;
        pos += cameraTransform.right * offsetPosition.x;
        pos.y = playerCtrl.transform.position.y + offsetPosition.y;

        if (Vector3.Distance(transform.position, pos) < 0.5f)
        {
            pos = Vector3.Lerp(transform.position, pos, Time.deltaTime * 2f);
        }

        transform.position = pos;

        Vector3 dir = (cameraTransform.position + cameraTransform.right * offsetPosition.x) - transform.position;
        Quaternion rot = Quaternion.LookRotation(dir);
        Vector3 euler = rot.eulerAngles;
        euler.x = 0f;
        transform.eulerAngles = euler;
    }

    public void SetPage(Page page)
    {
        for (int i = 0; i < _uiOrderList.Count; i++)
        {
            _uiOrderList[i].gameObject.SetActive(false);
        }

        pageList[(int)page].gameObject.SetActive(true);
        _uiOrderList.Add(pageList[(int)page]);
    }

    public void ResetPage()
    {
        for (int i = 0; i < _uiOrderList.Count; i++)
        {
            _uiOrderList[i].gameObject.SetActive(false);
        }
    }

    public void SetActiveQuestionButton(bool active)
    {
        button_question.gameObject.SetActive(active);
    }

    //public void ActiveBackButton(bool active)
    //{
    //    button_exit.gameObject.SetActive(active);
    //}


}

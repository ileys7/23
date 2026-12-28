using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UniRx;

public class UI_Recenter: MonoBehaviour
{
    private static UI_Recenter _instance = null;

    public static UI_Recenter Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<UI_Recenter>();
                if (_instance == null)
                {
                    GameObject obj = Instantiate(Resources.Load("UI/UI_Recenter") as GameObject);
                    _instance = obj.GetComponent<UI_Recenter>();
                }
            }

            return _instance;
        }
    }

    public Text text_recenterProgress;

    private float _recenterTime;
    private SerialDisposable _timeDisposable = new SerialDisposable();

    public void SetRecenter()
    {
        gameObject.SetActive(true);

        _recenterTime = 5f;
        text_recenterProgress.text = "정면으로 지정할 방향을 바라 보세요";
        _timeDisposable.Disposable = Observable.EveryUpdate().Subscribe(_ =>
        {
            TrainingBase.Instance.SetUIToLookAtCamera(transform, new Vector3(0f, -0.1f, 0.4f));
            if (_recenterTime < 3f)
            {
                text_recenterProgress.text = ((int)Mathf.Ceil(_recenterTime)).ToString();
            }

            _recenterTime -= Time.deltaTime;

            if (_recenterTime <= 0f)
            {
                OVRManager.display.RecenterPose();
                _timeDisposable.Disposable = null;
                Close();
            }
        }).AddTo(this);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}

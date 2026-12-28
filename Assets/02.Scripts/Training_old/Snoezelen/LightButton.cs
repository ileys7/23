using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class LightButton: MonoBehaviour
{
    public List<VRButtonLight> lightButtonList = new List<VRButtonLight>();

    private int _curStep;
    private int _totalStep;
    private bool _answerMode;
    private int _answerStep;
    private List<int> _questionList = new List<int>();
    private SerialDisposable questionDisposable = new SerialDisposable();

    private void Start()
    {
        for (int i = 0; i < lightButtonList.Count; i++)
        {
            lightButtonList[i].Num = i;
            lightButtonList[i].eventDown += OnButtonDown;
        }
    }

    public void StartQuestion()
    {
        UI_TextPopup.Instance.Open("불이들어오는 순서를 보고 버튼을 눌러주세요.", 3f, new Vector3(0f, 0.3f, 0.5f));

        SetEnableButton(false);

        _answerMode = false;
        _curStep = 0;
        _questionList.Clear();

        _totalStep = Random.Range(3, 6);
        for (int i = 0; i < _totalStep; i++)
        {
            _questionList.Add(Random.Range(0, lightButtonList.Count));
        }

        int cnt = 0;
        questionDisposable.Disposable = Observable.Interval(System.TimeSpan.FromSeconds(0.5f)).Delay(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            if (cnt % 2 == 0)
            {
                if (_curStep >= _totalStep)
                {
                    questionDisposable.Disposable = null;
                    StartAnswer();
                    return;
                }

                if (_curStep != 0)
                {
                    lightButtonList[_questionList[_curStep - 1]].SetDown(false);
                }

                lightButtonList[_questionList[_curStep]].SetDown(true);
                _curStep++;
            }
            else
            {
                SetEnableButton(false);
            }

            cnt++;
        }).AddTo(this);
    }

    public void End()
    {
        questionDisposable.Disposable = null;
    }

    private void StartAnswer()
    {
        UI_TextPopup.Instance.Open("순서대로 버튼을 눌러주세요.", 2f, new Vector3(0f, 0.3f, 0.5f));
        _answerMode = true;
        _answerStep = 0;
        SetEnableButton(true);
    }

    private void EndAnswer()
    {
        _answerMode = false;
    }

    private void SetEnableButton(bool enable)
    {
        for (int i = 0; i < lightButtonList.Count; i++)
        {
            lightButtonList[i].Reset();
            lightButtonList[i].enabled = enable;
        }
    }

    private void OnButtonDown(int num)
    {
        if (!_answerMode)
            return;

        if (num != _questionList[_answerStep])
        {
            UI_SimpleResult ui = FindObjectOfType<UI_SimpleResult>();
            ui.SetResult(false);
            EndAnswer();
            return;
        }

        _answerStep++;

        if (_answerStep == _totalStep)
        {
            UI_SimpleResult ui = FindObjectOfType<UI_SimpleResult>();
            ui.SetResult(true);
            EndAnswer();
        }
    }
}
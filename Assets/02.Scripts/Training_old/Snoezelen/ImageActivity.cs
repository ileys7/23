using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UniRx;


public class ImageActivity : MonoBehaviour
{
    [System.Serializable]
    public class ImageActivityTheme
    {
        public List<ImageActivityThemeItem> themeItemList = new List<ImageActivityThemeItem>();
    }

    [System.Serializable]
    public class ImageActivityThemeItem
    {
        public Texture texture;
        public AudioClip audio;
        public string question;
        public List<string> exampleList = new List<string>();
    }

    public Renderer renderer_image;
    public List<ImageActivityTheme> themeList = new List<ImageActivityTheme>();

    private AudioSource _audioSource;
    private int _curThemeIndex;
    private int _curThemeItemIndex;
    private UI_ImageActivityExam _uiExam;
    private SerialDisposable _questionDisposable = new SerialDisposable();

    private void Awake()
    {
        _uiExam = FindObjectOfType<UI_ImageActivityExam>(true);
        _uiExam.Init(OnButtonDown);
    }

    private void Start()
    {
        renderer_image.enabled = false;
    }

    public void StartTheme(int themeIndex)
    {
        _questionDisposable.Disposable = null;

        renderer_image.enabled = true;

        _curThemeIndex = themeIndex;
        _curThemeItemIndex = 0;
        StartThemeItem();
    }

    public void EndQuestion()
    {
        _questionDisposable.Disposable = null;
        renderer_image.enabled = false;

        if (_audioSource != null)
            Destroy(_audioSource.gameObject);
    }

    public void SetNextTheme()
    {
        StartTheme((_curThemeIndex + 1) % themeList.Count);
    }

    public void SetNextThemeItem()
    {
        _questionDisposable.Disposable = null;

        _curThemeItemIndex++;
        if (_curThemeItemIndex >= GetCurTheme().themeItemList.Count)
            return;

        StartThemeItem();
    }

    private void StartThemeItem()
    {
        renderer_image.material.SetTexture("_EmissionMap", GetCurThemeItem().texture);
        
        if (_audioSource != null)
            Destroy(_audioSource.gameObject);
        _audioSource = SoundManager.Instance.PlaySoundLoop(GetCurThemeItem().audio, transform.position);

        // 잠시후 문제 제출
        _questionDisposable.Disposable = Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            _uiExam.Open(GetCurThemeItem().question, GetCurThemeItem().exampleList);
        }).AddTo(this);
    }

    private ImageActivityTheme GetCurTheme()
    {
        return themeList[_curThemeIndex];
    }

    private ImageActivityThemeItem GetCurThemeItem()
    {
        return themeList[_curThemeIndex].themeItemList[_curThemeItemIndex];
    }

    //private Texture GetCurTexture()
    //{
    //    return GetCurQuestion().textures[_curStep];
    //}

    //private void StartExam()
    //{
    //    if (_doExams[_curQuestionIdx])
    //        return;

    //    renderer_image.enabled = false;
    //    _doExams[_curQuestionIdx] = true;
    //    //Snoezelen_Training.GetInstance().UiSnoezelen.ActiveBackButton(false);

    //    DoExam();
    //}

    //private void DoExam()
    //{
    //    if (_questionList.Count == 0)
    //    {
    //        EndQuestion();
    //        Debug.LogError("StartExam _questionList.Count == 0");
    //        return;
    //    }

    //    ExamInfo rndQuestion = Util.GetRandomListItem(_questionList);
    //    _questionList.Remove(rndQuestion);
    //    _correctAnswer = rndQuestion.answer;

    //    _uiExam.Open(rndQuestion.text, () => OnButtonDown(true), () => OnButtonDown(false));

    //    _curExamCount++;
    //}

    private void OnButtonDown(int answer)
    {
        SetNextThemeItem();
        _uiExam.Close();
        //if (_correctAnswer == answer)
        //    _score += 2;

        //// 5문항다했으면 종료
        //if (_curExamCount >= 5)
        //{
        //    EndExam();
        //}
        //else
        //{
        //    DoExam();
        //}
    }

    //private void EndExam()
    //{
    //    //Snoezelen_Training.GetInstance().UiSnoezelen.ActiveBackButton(true);
    //    _uiExam.Close();
    //    EndQuestion();
    //}

    //private UI_Popup GetUIPopup()
    //{
    //    return FindObjectOfType<UI_Popup>(true);
    //}
}

using Sirenix.OdinInspector;
using UnityEngine;
using Eflatun.SceneReference;

[System.Serializable]
public class TrainingData
{
    [HorizontalGroup("h1"), BoxGroup("h1/기본")]
    [SerializeField, LabelText("타입"), LabelWidth(50f)]
    private ETrainingType _trainingType;
    [BoxGroup("h1/기본")]
    [SerializeField, LabelText("씬"), LabelWidth(50f)]
    private SceneReference _scene;
    [BoxGroup("h1/기본")]
    [SerializeField, LabelText("이름"), LabelWidth(50f)]
    private string _trainingName;
    [BoxGroup("h1/기본")]
    [SerializeField, LabelText("이미지"), PreviewField, LabelWidth(50f)]
    private Sprite _trainingImage;

    [BoxGroup("h1/설정")]
    [SerializeField, LabelText("시작 메시지"), TextArea, LabelWidth(60f)]
    private string _startMessage;
    [BoxGroup("h1/설정")]
    [SerializeField, LabelText("시작 음성"), LabelWidth(60f)]
    private AudioClip _startVoice;
    [BoxGroup("h1/설정")]
    [SerializeField, LabelText("BGM"), LabelWidth(60f)]
    private AudioClip _bgm;
    [BoxGroup("h1/훈련")]
    [SerializeField, LabelText("훈련횟수"), LabelWidth(60f)]
    private int _trainingCount;
    [BoxGroup("h1/훈련")]
    [SerializeField, LabelText("횟수당점수"), LabelWidth(60f)]
    private int _questionPerScore;


    public ETrainingType TrainingType => _trainingType;
    public SceneReference scene => _scene;
    public string TrainingName => _trainingName;
    public Sprite TrainingImage => _trainingImage;
    public string StartMessage => _startMessage;
    public AudioClip StartVoice => _startVoice;
    public AudioClip Bgm => _bgm;
    public int TrainingCount => _trainingCount;
    public int QuestionPerScore => _questionPerScore;
}
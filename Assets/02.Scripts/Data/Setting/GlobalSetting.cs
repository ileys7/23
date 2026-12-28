using Eflatun.SceneReference;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalSetting", menuName = "VinetreeSoft/GlobalSetting", order = 0)]
public class GlobalSetting : SettingData<GlobalSetting>
{
    [SerializeField, LabelText("클라이언트 시작 씬"), LabelWidth(80f)]
    private SceneReference _startScene;
    [SerializeField, LabelText("시작음성"), LabelWidth(80f)]
    private AudioClip _startAudio;
    [SerializeField, LabelText("종료음성"), LabelWidth(80f)]
    private AudioClip _endAudio;
    [SerializeField, LabelText("정답 효과음"), LabelWidth(80f)]
    private AudioClip _correctAudio;
    [SerializeField, LabelText("오답 효과음"), LabelWidth(80f)]
    private AudioClip _incorrectAudio;

    public SceneReference StartScene => _startScene;
    public AudioClip StartAudio => _startAudio;
    public AudioClip EndAudio => _endAudio;
    public AudioClip CorrectAudio => _correctAudio;
    public AudioClip IncorrectAudio => _incorrectAudio;
}

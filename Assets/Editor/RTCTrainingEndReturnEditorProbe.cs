#if UNITY_EDITOR
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RTCTrainingEndReturnEditorProbe
{
    private const string EnabledKey =
        "VRAIN.RTCTrainingEndReturn.EditorProbeEnabled";

    static RTCTrainingEndReturnEditorProbe()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    public static void EnableNextPlay()
    {
        EditorPrefs.SetBool(EnabledKey, true);
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode ||
            !EditorPrefs.GetBool(EnabledKey, false))
        {
            return;
        }

        EditorPrefs.DeleteKey(EnabledKey);
        var driver = new GameObject(nameof(RTCTrainingEndReturnEditorDriver));
        Object.DontDestroyOnLoad(driver);
        driver.AddComponent<RTCTrainingEndReturnEditorDriver>();
    }
}

public sealed class RTCTrainingEndReturnEditorDriver : MonoBehaviour
{
    private IEnumerator Start()
    {
        SceneManager.LoadScene("10.CleanWindow");

        var deadline = Time.realtimeSinceStartup + 15f;
        TrainingSceneBase training = null;
        while (training == null && Time.realtimeSinceStartup < deadline)
        {
            training = FindObjectOfType<TrainingSceneBase>();
            yield return null;
        }

        if (training == null)
        {
            Debug.LogError(
                "[RTC-END-RETURN-EDITOR] FAIL training scene missing");
            yield break;
        }

        yield return null;
        var rtcClient = RTCClient.Instance;
        if (rtcClient == null)
        {
            rtcClient = new GameObject("RTC Training End Probe Client")
                .AddComponent<RTCClient>();
        }
        rtcClient.EndRemoteTraining();

        deadline = Time.realtimeSinceStartup + 15f;
        while (SceneManager.GetActiveScene().name != "Client" &&
               Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        var activeScene = SceneManager.GetActiveScene().name;
        if (activeScene != "Client")
        {
            Debug.LogError(
                $"[RTC-END-RETURN-EDITOR] FAIL activeScene={activeScene}");
            yield break;
        }

        Debug.Log(
            "[RTC-END-RETURN-EDITOR] PASS activeScene=Client " +
            $"rtcClient={(RTCClient.Instance != null)} " +
            $"state={rtcClient.ReportedTrainingState} " +
            $"timeScale={Time.timeScale:0.0} audioPaused={AudioListener.pause}");
    }
}
#endif

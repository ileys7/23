#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Editor-only driver for the Windows multi-client RTC synchronization check.
[InitializeOnLoad]
public static class RTCPCSyncEditorServerProbe
{
    private const string EnabledKey = "VRAIN.RTCPCSync.EditorServerEnabled";

    static RTCPCSyncEditorServerProbe()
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
        new GameObject(nameof(RTCPCSyncEditorServerDriver))
            .AddComponent<RTCPCSyncEditorServerDriver>();
    }
}

public sealed class RTCPCSyncEditorServerDriver : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;
        var server = RTCServer.Instance;
        if (server == null)
        {
            Debug.LogError("[RTC-PC-SYNC-SERVER] FAIL RTCServer missing");
            yield break;
        }

        server.StartAdmin();
        UIManager.Instance.GetUI<UI_AdminStart>().HideScreen();
        UIManager.Instance.GetUI<UI_AdminMain>().ShowScreen();
        server.CreateRoom("PC_SYNC_TEST", ETrainingType.CleanWindow, EDifficulty.Easy);
        var room = server.RoomList[server.RoomList.Count - 1];
        Debug.Log("[RTC-PC-SYNC-SERVER] READY port=11923");

        var deadline = Time.realtimeSinceStartup + 180f;
        while (room.UserNum < 2 && Time.realtimeSinceStartup < deadline)
            yield return null;

        if (room.UserNum < 2)
        {
            Debug.LogError($"[RTC-PC-SYNC-SERVER] FAIL joined={room.UserNum}");
            yield break;
        }

        Debug.Log($"[RTC-PC-SYNC-SERVER] CLIENTS_READY joined={room.UserNum}");
        server.SelectRoom(room);
        var users = room.UserList.ToArray();
        yield return new WaitForSecondsRealtime(2f);
        room.StartTraining();
        Debug.Log("[RTC-PC-SYNC-SERVER] START");
        yield return new WaitForSecondsRealtime(4f);
        if (users.Any(user =>
                user.StatusReportCount == 0 ||
                user.TrainingState != ETrainingState.Progress ||
                user.TrainingElapsedSeconds <= 0f ||
                string.IsNullOrEmpty(user.DeviceName)))
        {
            Debug.LogError("[RTC-PC-SYNC-SERVER] FAIL telemetry progress");
            yield break;
        }

        Debug.Log(
            $"[RTC-PC-SYNC-SERVER] TELEMETRY_PROGRESS " +
            string.Join(" | ", users.Select(FormatTelemetry)));
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCStatus/Round3/AdminTelemetry.png");
        var elapsedBeforePause = users.Select(user => user.TrainingElapsedSeconds).ToArray();

        room.PauseTraining();
        Debug.Log("[RTC-PC-SYNC-SERVER] PAUSE");
        yield return new WaitForSecondsRealtime(2f);
        if (users.Any(user => user.TrainingState != ETrainingState.Paused))
        {
            Debug.LogError("[RTC-PC-SYNC-SERVER] FAIL telemetry pause");
            yield break;
        }

        Debug.Log(
            $"[RTC-PC-SYNC-SERVER] TELEMETRY_PAUSED " +
            string.Join(" | ", users.Select(FormatTelemetry)));

        room.ResumeTraining();
        Debug.Log("[RTC-PC-SYNC-SERVER] RESUME");
        yield return new WaitForSecondsRealtime(3f);
        if (users.Where((user, index) =>
                user.TrainingState != ETrainingState.Progress ||
                user.TrainingElapsedSeconds <= elapsedBeforePause[index]).Any())
        {
            Debug.LogError("[RTC-PC-SYNC-SERVER] FAIL telemetry resume");
            yield break;
        }

        Debug.Log(
            $"[RTC-PC-SYNC-SERVER] TELEMETRY_RESUMED " +
            string.Join(" | ", users.Select(FormatTelemetry)));

        room.EndTraining();
        Debug.Log("[RTC-PC-SYNC-SERVER] END");
        yield return new WaitForSecondsRealtime(2f);
        if (users.Any(user => user.TrainingState != ETrainingState.Complete))
        {
            Debug.LogError("[RTC-PC-SYNC-SERVER] FAIL telemetry complete");
            yield break;
        }

        Debug.Log(
            $"[RTC-PC-SYNC-SERVER] TELEMETRY_COMPLETE " +
            string.Join(" | ", users.Select(FormatTelemetry)));
        Debug.Log("[RTC-PC-SYNC-SERVER] PASS controls=True telemetry=True");
    }

    private static string FormatTelemetry(RTCUserPeer user)
    {
        return $"{user.UserName}:device={user.DeviceName}," +
               $"state={user.TrainingState}," +
               $"elapsed={user.TrainingElapsedSeconds:0.0}," +
               $"score={user.Score}," +
               $"count={user.CurTrainingCount}/{user.TotalTrainingCount}," +
               $"reports={user.StatusReportCount}," +
               $"age={user.SecondsSinceLastStatusReport:0.0}";
    }
}
#endif

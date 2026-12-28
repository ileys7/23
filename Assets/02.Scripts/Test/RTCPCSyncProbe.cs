using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class RTCPCSyncProbe : MonoBehaviour
{
    private const string Prefix = "[RTC-PC-SYNC]";
    private const float ClientTimeoutSeconds = 240f;

    private static bool _bootstrapped;
    private static bool _clientProbeRuntimeIsolationEnabled;

    private string _role;
    private string _clientName;
    private string _status = "BOOT";
    private bool _roomEnterRequested;
    private bool _startObserved;
    private bool _pauseObserved;
    private bool _resumeObserved;
    private bool _endObserved;
    private float _startedAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (_bootstrapped)
            return;

        var role = GetArgument("--rtc-pc-sync-role");
        if (string.IsNullOrEmpty(role))
            return;

        if (string.Equals(role, "client", StringComparison.OrdinalIgnoreCase))
        {
            EnableClientProbeRuntimeIsolation();
        }

        _bootstrapped = true;
        var probeObject = new GameObject(nameof(RTCPCSyncProbe));
        DontDestroyOnLoad(probeObject);
        probeObject.AddComponent<RTCPCSyncProbe>();
    }

    private static void EnableClientProbeRuntimeIsolation()
    {
        if (_clientProbeRuntimeIsolationEnabled)
            return;

        _clientProbeRuntimeIsolationEnabled = true;
        SceneManager.sceneLoaded += OnClientProbeSceneLoaded;
        DisableQuestInteractionBehaviours();
    }

    private static void OnClientProbeSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        DisableQuestInteractionBehaviours();
        var training = FindObjectOfType<TrainingSceneBase>();
        if (training == null)
            return;

        training.onPlayerCreated -= OnProbePlayerCreated;
        training.onPlayerCreated += OnProbePlayerCreated;
    }

    private static void OnProbePlayerCreated(VRPlayer player)
    {
        DisableQuestInteractionBehaviours();
    }

    private static void DisableQuestInteractionBehaviours()
    {
        var disabledCount = 0;
        foreach (var behaviour in FindObjectsOfType<MonoBehaviour>(true))
        {
            var componentNamespace = behaviour.GetType().Namespace;
            if (string.IsNullOrEmpty(componentNamespace) ||
                !componentNamespace.StartsWith(
                    "Oculus.Interaction",
                    StringComparison.Ordinal) ||
                !behaviour.enabled)
            {
                continue;
            }

            behaviour.enabled = false;
            disabledCount++;
        }

        if (disabledCount > 0)
        {
            Debug.Log(
                $"{Prefix} PC_RUNTIME_ISOLATION " +
                $"disabledInteractions={disabledCount}");
        }
    }

    private void Awake()
    {
        _role = GetArgument("--rtc-pc-sync-role");
        _clientName = GetArgument("--rtc-pc-sync-name") ?? "PC-Client";
        _startedAt = Time.realtimeSinceStartup;

        Log($"BOOT role={_role} name={_clientName} scene={SceneManager.GetActiveScene().name}");

        if (string.Equals(_role, "server", StringComparison.OrdinalIgnoreCase))
        {
            StartCoroutine(RunServer());
        }
        else if (string.Equals(_role, "client", StringComparison.OrdinalIgnoreCase))
        {
            StartCoroutine(RunClient());
        }
        else
        {
            Fail($"unknown role '{_role}'");
        }
    }

    private IEnumerator RunServer()
    {
        _status = "WAIT_SERVER";
        yield return WaitUntilRealtime(() => RTCServer.Instance != null, 15f);
        if (RTCServer.Instance == null)
        {
            Fail("RTCServer.Instance timeout");
            yield break;
        }

        RTCServer.Instance.StartAdmin();
        RTCServer.Instance.CreateRoom("PC_SYNC_TEST", ETrainingType.CleanWindow, EDifficulty.Easy);
        var room = RTCServer.Instance.RoomList.First();
        Log($"SERVER_READY port=11923 room={room.RoomID}");

        _status = "WAIT_CLIENTS";
        yield return WaitUntilRealtime(() => room.UserNum >= 2, 45f);
        if (room.UserNum < 2)
        {
            Fail($"client room join timeout connected={RTCServer.Instance.UserList.Count} joined={room.UserNum}");
            yield break;
        }

        Log($"SERVER_CLIENTS_READY connected={RTCServer.Instance.UserList.Count} joined={room.UserNum}");
        yield return new WaitForSecondsRealtime(2f);

        room.StartTraining();
        Log($"SERVER_CONTROL START state={room.State} recipients={room.UserNum}");
        yield return new WaitForSecondsRealtime(8f);

        room.PauseTraining();
        Log($"SERVER_CONTROL PAUSE state={room.State} recipients={room.UserNum}");
        yield return new WaitForSecondsRealtime(4f);

        room.ResumeTraining();
        Log($"SERVER_CONTROL RESUME state={room.State} recipients={room.UserNum}");
        yield return new WaitForSecondsRealtime(4f);

        var recipients = room.UserNum;
        room.EndTraining();
        Log($"SERVER_CONTROL END state={room.State} recipients={recipients} joinedAfter={room.UserNum}");
        _status = "SERVER_SEQUENCE_COMPLETE";

        yield return new WaitForSecondsRealtime(8f);
        Log("SERVER_PASS sequence complete");
        Application.Quit(0);
    }

    private IEnumerator RunClient()
    {
        _status = "WAIT_CLIENT";
        yield return WaitUntilRealtime(() => RTCClient.Instance != null, 15f);
        if (RTCClient.Instance == null)
        {
            Fail("RTCClient.Instance timeout");
            yield break;
        }

        yield return new WaitForSecondsRealtime(2f);

        var client = RTCClient.Instance;
        client.UserName = _clientName;
        client.UserAge = 20;
        client.UserGender = EGender.Male;
        client.StartClient(Camera.main, 0, "127.0.0.1");
        Log("CLIENT_CONNECT_REQUEST ip=127.0.0.1");

        while (Time.realtimeSinceStartup - _startedAt < ClientTimeoutSeconds)
        {
            if (client.IsConnected && _status == "WAIT_CLIENT")
            {
                _status = "CONNECTED";
                Log("CLIENT_CONNECTED");
            }

            if (!_roomEnterRequested &&
                client.RoomList != null &&
                client.RoomList.Count > 0 &&
                client.RoomList[0].state == ETrainingState.Wait)
            {
                _roomEnterRequested = true;
                client.EnterRoom(client.RoomList[0].roomID);
                _status = "ROOM_ENTER_REQUESTED";
                Log($"CLIENT_ROOM_ENTER_REQUEST room={client.RoomList[0].roomID}");
            }

            ObserveTrainingState();
            if (_startObserved &&
                _pauseObserved &&
                _resumeObserved &&
                _endObserved)
            {
                yield return new WaitForSecondsRealtime(3f);
                Log($"CLIENT_PASS name={_clientName} start={_startObserved} pause={_pauseObserved} resume={_resumeObserved} end={_endObserved}");
                Application.Quit(0);
                yield break;
            }

            yield return null;
        }

        Fail($"timeout connected={client.IsConnected} entered={_roomEnterRequested} start={_startObserved} pause={_pauseObserved} resume={_resumeObserved} end={_endObserved}");
    }

    private void ObserveTrainingState()
    {
        var training = FindObjectOfType<TrainingSceneBase>();
        if (training == null)
            return;

        if (!_startObserved)
        {
            _startObserved = true;
            _status = "START_RECEIVED";
            Log($"CLIENT_CONTROL START scene={SceneManager.GetActiveScene().name}");
        }

        if (training.IsPaused && !_pauseObserved)
        {
            _pauseObserved = true;
            _status = "PAUSE_RECEIVED";
            Log("CLIENT_CONTROL PAUSE isPaused=True");
        }

        if (_pauseObserved && !training.IsPaused && !_resumeObserved)
        {
            _resumeObserved = true;
            _status = "RESUME_RECEIVED";
            Log("CLIENT_CONTROL RESUME isPaused=False");
        }

        var endingField = typeof(TrainingSceneBase).GetField(
            "_isEnding",
            BindingFlags.Instance | BindingFlags.NonPublic);
        if (endingField != null &&
            (bool)endingField.GetValue(training) &&
            !_endObserved)
        {
            _endObserved = true;
            _status = "END_RECEIVED";
            Log("CLIENT_CONTROL END isEnding=True");
        }
    }

    private static IEnumerator WaitUntilRealtime(Func<bool> predicate, float timeoutSeconds)
    {
        var deadline = Time.realtimeSinceStartup + timeoutSeconds;
        while (!predicate() && Time.realtimeSinceStartup < deadline)
            yield return null;
    }

    private static string GetArgument(string name)
    {
        var args = Environment.GetCommandLineArgs();
        for (var index = 0; index < args.Length - 1; index++)
        {
            if (string.Equals(args[index], name, StringComparison.OrdinalIgnoreCase))
                return args[index + 1];
        }

        return null;
    }

    private void Fail(string reason)
    {
        _status = "FAIL";
        Debug.LogError($"{Prefix} FAIL role={_role} name={_clientName} reason={reason}");
        StartCoroutine(QuitAfterFailure());
    }

    private static IEnumerator QuitAfterFailure()
    {
        yield return new WaitForSecondsRealtime(2f);
        Application.Quit(2);
    }

    private void Log(string message)
    {
        Debug.Log($"{Prefix} {message}");
    }

    private void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleLeft,
            fontSize = 22,
            normal = { textColor = Color.white }
        };
        GUI.Box(
            new Rect(20f, 20f, Math.Min(Screen.width - 40f, 700f), 70f),
            $"{Prefix} {_role} {_clientName}: {_status}",
            style);
    }
}

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

/// <summary>
/// Windows-only input adapter for exercising the production training scenes
/// without Oculus hand/controller input. Quest builds do not compile this type.
/// </summary>
[DefaultExecutionOrder(-32000)]
public sealed class DesktopTrainingTestController : MonoBehaviour
{
    private const float MoveSpeed = 1.5f;
    private const float LookSpeed = 2f;
    private const float RayDistance = 100f;

    private static Rect PanelRect => new Rect(Mathf.Max(12f, Screen.width - 342f), 12f, 330f, 260f);

    private TrainingSceneBase _training;
    private GrabObjectBase _grabbed;
    private Rigidbody _grabbedRigidbody;
    private bool _grabbedWasKinematic;
    private bool _grabbedUsedGravity;
    private Plane _dragPlane;
    private Vector3 _dragOffset;
    private bool _showPanel = false;
    private TrainingSceneBase _framedTraining;
    private int _interactionGuardFrames;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (FindFirstObjectByType<DesktopTrainingTestController>() != null)
            return;

        var host = new GameObject("[Desktop Training Test Controller]");
        DontDestroyOnLoad(host);
        host.AddComponent<DesktopTrainingTestController>();
    }

    private void Update()
    {
        if (!UseDesktopControls())
            return;

        if (SceneManager.GetActiveScene().name == "Server")
            return;

        if (_interactionGuardFrames > 0)
        {
            _interactionGuardFrames--;
            DisableOculusInteractionBehaviours();
        }

        var keyboard = Keyboard.current;
        if (keyboard?.f1Key.wasPressedThisFrame == true)
            _showPanel = !_showPanel;

        if (_training == null)
            _training = FindFirstObjectByType<TrainingSceneBase>();

        if (_training == null)
        {
            if (keyboard != null && CanLaunchOfflineTraining())
            {
                if (keyboard.f5Key.wasPressedThisFrame) LoadTraining("09.PicturePuzzle");
                if (keyboard.f6Key.wasPressedThisFrame) LoadTraining("08.CupsAndBalls");
                if (keyboard.f7Key.wasPressedThisFrame) LoadTraining("10.CleanWindow");
                if (keyboard.f8Key.wasPressedThisFrame) LoadTraining("11.HwatuMemorize");
                if (keyboard.f9Key.wasPressedThisFrame) LoadTraining("12.PoppingBalloon");
            }
            return;
        }

        if (keyboard != null && CanLaunchOfflineTraining())
        {
            if (keyboard.f2Key.wasPressedThisFrame)
                _training.StartQuestionFromDesktopTest();
            if (keyboard.pKey.wasPressedThisFrame)
                _training.SetPaused(!_training.IsPaused);
            if (keyboard.f3Key.wasPressedThisFrame)
                _training.EndTraining();
        }

        Camera camera = Camera.main;
        if (camera == null)
            return;

        FrameTrainingOnce(camera);
        UpdateCamera(camera);

        RTCClient client = RTCClient.Instance;
        if (client != null && client.IsWaitingForAdministratorStart)
            return;

        UpdateInteraction(camera);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        BeginDesktopScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _training = null;
        _framedTraining = null;
        BeginDesktopScene();
    }

    private void BeginDesktopScene()
    {
        if (!UseDesktopControls())
            return;

        _interactionGuardFrames = 120;
        DisableOculusInteractionBehaviours();
    }

    internal static bool UseDesktopControls()
    {
#if UNITY_EDITOR_WIN
        return !XRSettings.isDeviceActive;
#else
        return true;
#endif
    }

    internal static void PrepareDesktopScene()
    {
        if (UseDesktopControls())
            DisableOculusInteractionBehaviours();
    }

    private static void DisableOculusInteractionBehaviours()
    {
        foreach (MonoBehaviour behaviour in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            if (behaviour == null || !behaviour.enabled || !behaviour.gameObject.scene.IsValid())
                continue;

            string componentNamespace = behaviour.GetType().Namespace;
            if (!string.IsNullOrEmpty(componentNamespace) && componentNamespace.StartsWith("Oculus.Interaction"))
                behaviour.enabled = false;
        }
    }

    private void FrameTrainingOnce(Camera camera)
    {
        if (_framedTraining == _training)
            return;

        if (_training is TrainingReachScene)
        {
            Transform origin = _training.GetPlayerTransform();
            float distance = _training is TrainingHwatuMemorize ? 0.08f : 0.85f;
            camera.transform.SetPositionAndRotation(
                origin.TransformPoint(new Vector3(0f, 1.2f, -distance)), origin.rotation);
            _framedTraining = _training;
            return;
        }

        GrabObjectBase[] interactables = FindObjectsByType<GrabObjectBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Vector3 focus = _training.GetPlayerTransform().position + _training.GetPlayerTransform().forward;
        int count = 0;
        foreach (GrabObjectBase interactable in interactables)
        {
            Renderer renderer = interactable.GetComponentInChildren<Renderer>(true);
            if (renderer == null)
                continue;

            focus += renderer.bounds.center;
            count++;
        }

        if (count > 0)
            focus = (focus - (_training.GetPlayerTransform().position + _training.GetPlayerTransform().forward)) / count;

        Vector3 away = Vector3.ProjectOnPlane(_training.GetPlayerTransform().position - focus, Vector3.up).normalized;
        if (away.sqrMagnitude < 0.01f)
            away = -Vector3.ProjectOnPlane(_training.GetPlayerTransform().forward, Vector3.up).normalized;

        camera.transform.position = focus + away * 1.35f + Vector3.up * 0.65f;
        camera.transform.rotation = Quaternion.LookRotation(focus - camera.transform.position, Vector3.up);
        _framedTraining = _training;
        Debug.Log($"[DESKTOP-TRAINING] Framed {_training.TrainingType} at {camera.transform.position} toward {focus}.");
    }

    private void UpdateCamera(Camera camera)
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
        {
            var delta = mouse.delta.ReadValue() * (LookSpeed * 0.1f);
            float yaw = delta.x;
            float pitch = -delta.y;
            camera.transform.Rotate(Vector3.up, yaw, Space.World);
            camera.transform.Rotate(Vector3.right, pitch, Space.Self);
        }

        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        float horizontal = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
            - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        float forward = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
            - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        float vertical = keyboard.eKey.ReadValue() - keyboard.qKey.ReadValue();

        Vector3 movement = camera.transform.right * horizontal
            + Vector3.ProjectOnPlane(camera.transform.forward, Vector3.up).normalized * forward
            + Vector3.up * vertical;
        camera.transform.position += movement * (MoveSpeed * Time.unscaledDeltaTime);
    }

    private void UpdateInteraction(Camera camera)
    {
        var mouse = Mouse.current;
        if (mouse == null)
            return;

        var position = mouse.position.ReadValue();
        if (mouse.leftButton.wasPressedThisFrame && !IsMouseOverPanel(position))
        {
            if (_training is TrainingReachScene reach)
                reach.SelectWithMouse(camera.ScreenPointToRay(position));
            else
                BeginGrab(camera, position);
        }

        if (_grabbed != null && mouse.leftButton.isPressed)
            Drag(camera, position);

        if (_grabbed is WaterSpray spray && Keyboard.current?.fKey.wasPressedThisFrame == true)
            spray.SprayFromDesktopTest();

        if (_grabbed != null && mouse.leftButton.wasReleasedThisFrame)
            EndGrab();
    }

    private void BeginGrab(Camera camera, Vector2 position)
    {
        Ray ray = camera.ScreenPointToRay(position);
        if (!Physics.Raycast(ray, out RaycastHit hit, RayDistance, ~0, QueryTriggerInteraction.Collide))
            return;

        _grabbed = hit.collider.GetComponentInParent<GrabObjectBase>();
        if (_grabbed == null || !_grabbed.isActiveAndEnabled)
            return;

        _dragPlane = new Plane(-camera.transform.forward, hit.point);
        _dragOffset = _grabbed.transform.position - hit.point;
        _grabbedRigidbody = _grabbed.GetComponent<Rigidbody>();
        if (_grabbedRigidbody != null)
        {
            _grabbedWasKinematic = _grabbedRigidbody.isKinematic;
            _grabbedUsedGravity = _grabbedRigidbody.useGravity;
            if (!_grabbedRigidbody.isKinematic)
            {
                _grabbedRigidbody.linearVelocity = Vector3.zero;
                _grabbedRigidbody.angularVelocity = Vector3.zero;
            }
            _grabbedRigidbody.isKinematic = true;
            _grabbedRigidbody.useGravity = false;
        }

        _grabbed.DesktopSelect();
    }

    private void Drag(Camera camera, Vector2 position)
    {
        Ray ray = camera.ScreenPointToRay(position);
        if (_dragPlane.Raycast(ray, out float distance))
            _grabbed.transform.position = ray.GetPoint(distance) + _dragOffset;
    }

    private void EndGrab()
    {
        GrabObjectBase released = _grabbed;
        Rigidbody releasedRigidbody = _grabbedRigidbody;
        _grabbed = null;
        _grabbedRigidbody = null;

        if (releasedRigidbody != null)
        {
            releasedRigidbody.isKinematic = _grabbedWasKinematic;
            releasedRigidbody.useGravity = _grabbedUsedGravity;
        }

        if (released != null && released.isActiveAndEnabled)
            released.DesktopUnselect();
    }

    private bool IsMouseOverPanel(Vector2 position)
    {
        if (!_showPanel)
            return false;

        Vector2 guiMouse = new Vector2(position.x, Screen.height - position.y);
        return PanelRect.Contains(guiMouse);
    }

    private void OnGUI()
    {
        if (!UseDesktopControls() || !_showPanel || SceneManager.GetActiveScene().name == "Server")
            return;

        if (_training == null)
        {
            RTCClient client = RTCClient.Instance;
            if (!CanLaunchOfflineTraining())
            {
                GUI.Box(PanelRect, "Waiting for Administrator");
                GUILayout.BeginArea(new Rect(PanelRect.x + 12f, PanelRect.y + 34f, PanelRect.width - 24f, PanelRect.height - 44f));
                GUILayout.Label("Connected training session");
                GUILayout.Label(client != null && client.HasAdminRoomAssignment
                    ? $"Assigned room: {client.AssignedRoomName}"
                    : "Waiting for room assignment");
                GUILayout.Label("Training starts for every assigned player when the administrator presses Start.");
                GUILayout.Label("Local F5-F9 shortcuts are locked while connected.");
                GUILayout.EndArea();
                return;
            }

            GUI.Box(PanelRect, "Desktop Training Launcher");
            GUILayout.BeginArea(new Rect(PanelRect.x + 12f, PanelRect.y + 34f, PanelRect.width - 24f, PanelRect.height - 44f));
            GUILayout.Label("Choose a training to test without a headset or admin server.");
            if (GUILayout.Button("Picture Puzzle (F5)")) LoadTraining("09.PicturePuzzle");
            if (GUILayout.Button("Cups and Balls (F6)")) LoadTraining("08.CupsAndBalls");
            if (GUILayout.Button("Clean Window (F7)")) LoadTraining("10.CleanWindow");
            if (GUILayout.Button("Hwatu Memory (F8)")) LoadTraining("11.HwatuMemorize");
            if (GUILayout.Button("Popping Balloon (F9)")) LoadTraining("12.PoppingBalloon");
            GUILayout.Label("F1 hides this launcher");
            GUILayout.EndArea();
            return;
        }

        bool offlineTraining = CanLaunchOfflineTraining();
        GUI.Box(PanelRect, offlineTraining
            ? "Desktop Training Test"
            : "Administrator Managed Training");
        GUILayout.BeginArea(new Rect(PanelRect.x + 12f, PanelRect.y + 28f, PanelRect.width - 24f, PanelRect.height - 36f));
        GUILayout.Label($"Training: {_training.TrainingType}");
        GUILayout.Label($"Question: {_training.CurQuestionCount.Value}  Score: {_training.Score.Value}");
        RTCClient managedClient = RTCClient.Instance;
        string state = managedClient != null && managedClient.IsWaitingForAdministratorStart
            ? "Waiting for administrator Start"
            : _training.IsEnding
                ? "Ending"
                : _training.IsPaused
                    ? "Paused"
                    : _training.IsProgressQuestion
                        ? "Running"
                        : "Ready";
        GUILayout.Label($"State: {state}");

        if (offlineTraining)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Start / Next (F2)")) _training.StartQuestionFromDesktopTest();
            if (GUILayout.Button(_training.IsPaused ? "Resume (P)" : "Pause (P)")) _training.SetPaused(!_training.IsPaused);
            if (GUILayout.Button("End (F3)")) _training.EndTraining();
            GUILayout.EndHorizontal();
        }
        else
        {
            GUILayout.Label("Start, pause, resume and end are controlled by the administrator.");
        }

        GUILayout.Label("WASD move, Q/E down/up, RMB look");
        GUILayout.Label("LMB grab/drag/select, F spray while holding bottle");
        GUILayout.Label("F1 hides this panel");
        GUILayout.EndArea();
    }

    private void LoadTraining(string sceneName)
    {
        if (!CanLaunchOfflineTraining())
        {
            Debug.LogWarning("[DESKTOP-TRAINING] Local launch ignored while RTC is connected.");
            return;
        }

        _training = null;
        SceneManager.LoadScene(sceneName);
    }

    private static bool CanLaunchOfflineTraining()
    {
        RTCClient client = RTCClient.Instance;
        return client == null ||
               (!client.IsConnected && !client.HasAdminRoomAssignment);
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (_grabbed != null)
            EndGrab();
    }
}
#endif

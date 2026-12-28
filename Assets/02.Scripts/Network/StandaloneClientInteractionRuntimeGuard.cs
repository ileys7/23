#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-32000)]
internal sealed class StandaloneClientInteractionRuntimeGuard : MonoBehaviour
{
    private const int FastScanFrameCount = 120;
    private const float SteadyScanIntervalSeconds = 0.5f;

    private int _fastScanFramesRemaining;
    private float _nextSteadyScanAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        if (FindObjectOfType<StandaloneClientInteractionRuntimeGuard>() != null)
            return;

        var guardObject = new GameObject(
            nameof(StandaloneClientInteractionRuntimeGuard));
        DontDestroyOnLoad(guardObject);
        guardObject.AddComponent<StandaloneClientInteractionRuntimeGuard>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        BeginFastScan();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BeginFastScan();
        DisableInteractionBehaviours();
    }

    private void Update()
    {
        if (_fastScanFramesRemaining > 0)
        {
            _fastScanFramesRemaining--;
            DisableInteractionBehaviours();
            return;
        }

        if (Time.unscaledTime < _nextSteadyScanAt)
            return;

        _nextSteadyScanAt =
            Time.unscaledTime + SteadyScanIntervalSeconds;
        DisableInteractionBehaviours();
    }

    private void BeginFastScan()
    {
        _fastScanFramesRemaining = FastScanFrameCount;
        _nextSteadyScanAt = 0f;
    }

    private static void DisableInteractionBehaviours()
    {
        foreach (var behaviour in
                 Resources.FindObjectsOfTypeAll<MonoBehaviour>())
        {
            if (behaviour == null ||
                !behaviour.enabled ||
                !behaviour.gameObject.scene.IsValid())
            {
                continue;
            }

            var componentNamespace = behaviour.GetType().Namespace;
            if (string.IsNullOrEmpty(componentNamespace) ||
                !componentNamespace.StartsWith("Oculus.Interaction"))
            {
                continue;
            }

            behaviour.enabled = false;
        }
    }
}
#endif

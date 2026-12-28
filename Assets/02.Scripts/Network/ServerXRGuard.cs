using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public sealed class ServerXRGuard : MonoBehaviour
{
    private const string ServerSceneName = "Server";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void DisableXRForServerScene()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (SceneManager.GetActiveScene().name != ServerSceneName)
            return;

        var guardObject = new GameObject(nameof(ServerXRGuard));
        DontDestroyOnLoad(guardObject);
        guardObject.AddComponent<ServerXRGuard>();
#endif
    }

    private IEnumerator Start()
    {
        var manager = XRGeneralSettings.Instance?.Manager;
        if (manager == null)
        {
            Debug.Log("[ServerXRGuard] XR manager is not configured.");
            Destroy(gameObject);
            yield break;
        }

        var deadline = Time.realtimeSinceStartup + 10f;
        while (!manager.isInitializationComplete &&
               Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        if (!manager.isInitializationComplete)
        {
            Debug.LogWarning("[ServerXRGuard] XR initialization did not complete before the server timeout.");
            Destroy(gameObject);
            yield break;
        }

        manager.StopSubsystems();
        manager.DeinitializeLoader();
        Debug.Log("[ServerXRGuard] XR disabled for the administrator server scene.");
        Destroy(gameObject);
    }
}

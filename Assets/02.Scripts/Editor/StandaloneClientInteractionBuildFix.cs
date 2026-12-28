using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StandaloneClientInteractionBuildFix :
    IPreprocessBuildWithReport,
    IProcessSceneWithReport
{
    private const string RuntimeBindingsFileName =
        "RuntimeActionBindings.json";

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report == null ||
            report.summary.platform != BuildTarget.StandaloneWindows64)
        {
            return;
        }

        var outputDirectory = Path.GetDirectoryName(
            report.summary.outputPath);
        if (string.IsNullOrWhiteSpace(outputDirectory))
            return;

        var staleBindingsPath = Path.Combine(
            outputDirectory,
            RuntimeBindingsFileName);
        if (!File.Exists(staleBindingsPath))
            return;

        File.Delete(staleBindingsPath);
        Debug.Log(
            $"[RTC-BUILD] Removed stale {RuntimeBindingsFileName} " +
            "before Windows build.");
    }

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null ||
            report.summary.platform != UnityEditor.BuildTarget.StandaloneWindows64)
        {
            return;
        }

        var disabledCount = 0;
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var behaviour in
                     root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                    continue;

                var componentNamespace = behaviour.GetType().Namespace;
                if (string.IsNullOrEmpty(componentNamespace) ||
                    !componentNamespace.StartsWith("Oculus.Interaction"))
                {
                    continue;
                }

                behaviour.enabled = false;
                disabledCount++;
            }
        }

        Debug.Log(
            $"[RTC-BUILD] Windows Client scene={scene.path} disabled " +
            $"{disabledCount} Oculus.Interaction components.");
    }
}

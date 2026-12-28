#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Meta XR SDK 205 and Unity OpenXR 1.17 can both contribute an Android
/// libopenxr_loader.so. Meta's OVRPlugin loader must win for Quest builds.
/// </summary>
internal sealed class MetaOpenXRLoaderBuildFix : IPreprocessBuildWithReport
{
    private const string UnityLoaderSuffix = "RuntimeLoaders/android/openxr_loader.aar";
    private const string MetaLoaderSuffix = "Plugins/AndroidOpenXR/OVRPlugin.aar";

    public int callbackOrder => int.MaxValue;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android)
        {
            return;
        }

        PluginImporter[] importers = PluginImporter.GetAllImporters();
        PluginImporter metaLoader = importers.FirstOrDefault(importer =>
            IsAndroidCompatible(importer) && HasSuffix(importer.assetPath, MetaLoaderSuffix));

        if (metaLoader == null)
        {
            return;
        }

        PluginImporter unityLoader = importers.FirstOrDefault(importer =>
            IsAndroidCompatible(importer) && HasSuffix(importer.assetPath, UnityLoaderSuffix));

        if (unityLoader == null)
        {
            return;
        }

        unityLoader.SetIncludeInBuildDelegate(_ => false);
        Debug.Log(
            "[RTC-BUILD] Meta OVRPlugin provides libopenxr_loader.so; " +
            $"excluded duplicate Unity loader: {unityLoader.assetPath}");
    }

    private static bool IsAndroidCompatible(PluginImporter importer)
    {
        return importer != null && importer.GetCompatibleWithPlatform(BuildTarget.Android);
    }

    private static bool HasSuffix(string path, string suffix)
    {
        return !string.IsNullOrEmpty(path) &&
               path.Replace('\\', '/').EndsWith(suffix, StringComparison.OrdinalIgnoreCase);
    }
}
#endif

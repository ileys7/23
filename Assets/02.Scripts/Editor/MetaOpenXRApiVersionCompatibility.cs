#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

/// <summary>
/// Meta XR SDK 205 declares OpenXR 1.1.45 while Unity OpenXR 1.17.1 is
/// built against 1.1.54. Unity already ignores the lower request and uses
/// its current API; keep the serialized Meta feature values aligned with
/// that effective runtime version so project/build validation stays clean.
/// </summary>
[InitializeOnLoad]
internal sealed class MetaOpenXRApiVersionCompatibility : IPreprocessBuildWithReport
{
    private const int RequiredStablePasses = 5;
    private const string MetaCompany = "Meta";
    private const string TargetVersionProperty = "targetOpenXRApiVersion";
    private const string CompanyProperty = "company";

    private static int _stablePassCount;

    static MetaOpenXRApiVersionCompatibility()
    {
        EditorApplication.projectChanged += QueueNormalization;
        QueueNormalization();
    }

    public int callbackOrder => int.MinValue;

    public void OnPreprocessBuild(BuildReport report)
    {
        Normalize(BuildPipeline.GetBuildTargetGroup(report.summary.platform));
    }

    private static void QueueNormalization()
    {
        _stablePassCount = 0;
        EditorApplication.update -= NormalizeOnEditorUpdate;
        EditorApplication.update += NormalizeOnEditorUpdate;
    }

    private static void NormalizeOnEditorUpdate()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            return;
        }

        bool isStable = Normalize(BuildTargetGroup.Standalone) &
                        Normalize(BuildTargetGroup.Android);
        _stablePassCount = isStable ? _stablePassCount + 1 : 0;
        if (_stablePassCount < RequiredStablePasses)
        {
            return;
        }

        EditorApplication.update -= NormalizeOnEditorUpdate;
    }

    private static bool Normalize(BuildTargetGroup targetGroup)
    {
        OpenXRSettings settings = OpenXRSettings.GetSettingsForBuildTargetGroup(targetGroup);
        string currentVersionText = GetCurrentOpenXRApiVersion();
        if (settings == null || !Version.TryParse(currentVersionText, out Version currentVersion))
        {
            return false;
        }

        int changedCount = 0;
        bool foundMetaFeature = false;
        bool allTargetsCurrent = true;
        foreach (OpenXRFeature feature in settings.GetFeatures())
        {
            if (feature == null)
            {
                continue;
            }

            var serializedFeature = new SerializedObject(feature);
            SerializedProperty company = serializedFeature.FindProperty(CompanyProperty);
            SerializedProperty targetVersion = serializedFeature.FindProperty(TargetVersionProperty);
            if (company == null || targetVersion == null ||
                !string.Equals(company.stringValue, MetaCompany, StringComparison.Ordinal))
            {
                continue;
            }

            foundMetaFeature = true;
            if (!Version.TryParse(targetVersion.stringValue, out Version requestedVersion))
            {
                continue;
            }

            if (requestedVersion.Major != currentVersion.Major)
            {
                allTargetsCurrent = false;
                continue;
            }

            if (requestedVersion >= currentVersion)
            {
                continue;
            }

            targetVersion.stringValue = currentVersionText;
            serializedFeature.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(feature);
            changedCount++;
        }

        if (changedCount == 0)
        {
            return foundMetaFeature && allTargetsCurrent;
        }

        AssetDatabase.SaveAssets();
        Debug.Log(
            $"[OPENXR-COMPAT] Updated {changedCount} Meta OpenXR feature API target(s) " +
            $"to {currentVersionText} for {targetGroup}.");
        return false;
    }

    private static string GetCurrentOpenXRApiVersion()
    {
        Type versionType = typeof(OpenXRSettings).Assembly.GetType(
            "UnityEngine.XR.OpenXR.OpenXRApiVersion");
        PropertyInfo currentProperty = versionType?.GetProperty(
            "Current",
            BindingFlags.Static | BindingFlags.NonPublic);

        return currentProperty?.GetValue(null)?.ToString();
    }
}
#endif

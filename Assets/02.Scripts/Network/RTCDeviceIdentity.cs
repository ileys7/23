using System;
using UnityEngine;

public static class RTCDeviceIdentity
{
    private const string DeviceIdKey = "VRAIN.FixedDeviceId";

    public static string GetOrCreate()
    {
        return GetOrCreate(DeviceIdKey);
    }

    private static string GetOrCreate(string key)
    {
        var existing = PlayerPrefs.GetString(key, string.Empty);
        if (!string.IsNullOrWhiteSpace(existing))
            return existing;

        var created = $"QST-{Guid.NewGuid():N}";
        PlayerPrefs.SetString(key, created);
        PlayerPrefs.Save();
        return created;
    }

#if UNITY_EDITOR
    public static string GetOrCreateEditorTest(string key)
    {
        return GetOrCreate(key);
    }
#endif
}

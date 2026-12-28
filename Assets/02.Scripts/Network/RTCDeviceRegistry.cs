using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public enum ERTCDeviceConnectionHealth
{
    Connecting,
    Online,
    Delayed,
    NoResponse,
    Disconnected
}

[Serializable]
public sealed class RTCDeviceRegistryEntry
{
    public string fixedDeviceId;
    public string deviceName;
    public string alias;
    public string assignedUserId;
    public string updatedAtUtc;
    public bool isConnected;
    public string lastConnectedAtUtc;
    public string lastStatusAtUtc;
    public string lastDisconnectedAtUtc;
}

[Serializable]
internal sealed class RTCDeviceRegistryCollection
{
    public List<RTCDeviceRegistryEntry> devices =
        new List<RTCDeviceRegistryEntry>();
}

public sealed class RTCDeviceRegistry
{
    public const double DelayedAfterSeconds = 3d;
    public const double NoResponseAfterSeconds = 10d;

    private readonly List<RTCDeviceRegistryEntry> _devices =
        new List<RTCDeviceRegistryEntry>();
    private string _outputDirectoryOverride;

    public IReadOnlyList<RTCDeviceRegistryEntry> Devices => _devices;
    public string OutputDirectory =>
        string.IsNullOrWhiteSpace(_outputDirectoryOverride)
            ? Path.Combine(
                Application.persistentDataPath,
                "VRAIN_Plus",
                "Devices")
            : _outputDirectoryOverride;
    public string RegistryPath =>
        Path.Combine(OutputDirectory, "device-registry.json");

    public event Action onChanged;

    public void SetOutputDirectoryOverride(string outputDirectory)
    {
        _outputDirectoryOverride = outputDirectory;
    }

    public int Load()
    {
        if (!File.Exists(RegistryPath))
            return 0;

        try
        {
            var collection = JsonUtility.FromJson<RTCDeviceRegistryCollection>(
                File.ReadAllText(RegistryPath, Encoding.UTF8));
            _devices.Clear();
            if (collection?.devices != null)
                _devices.AddRange(collection.devices);
            onChanged?.Invoke();
            return _devices.Count;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                $"[RTC-DEVICE] Failed to load registry: {exception.Message}");
            return 0;
        }
    }

    public RTCDeviceRegistryEntry Register(
        string fixedDeviceId,
        string deviceName)
    {
        if (string.IsNullOrWhiteSpace(fixedDeviceId))
            return null;

        var entry = _devices.FirstOrDefault(
            item => item.fixedDeviceId == fixedDeviceId);
        if (entry == null)
        {
            var now = DateTime.UtcNow.ToString("O");
            entry = new RTCDeviceRegistryEntry
            {
                fixedDeviceId = fixedDeviceId,
                deviceName = deviceName ?? string.Empty,
                alias = string.Empty,
                assignedUserId = string.Empty,
                updatedAtUtc = now,
                isConnected = true,
                lastConnectedAtUtc = now,
                lastStatusAtUtc = string.Empty,
                lastDisconnectedAtUtc = string.Empty
            };
            _devices.Add(entry);
            Save();
            onChanged?.Invoke();
        }
        else
        {
            var changed = false;
            if (!string.IsNullOrWhiteSpace(deviceName) &&
                entry.deviceName != deviceName)
            {
                entry.deviceName = deviceName;
                changed = true;
            }
            if (!entry.isConnected)
            {
                entry.isConnected = true;
                entry.lastConnectedAtUtc = DateTime.UtcNow.ToString("O");
                entry.lastStatusAtUtc = string.Empty;
                changed = true;
            }
            if (changed)
            {
                entry.updatedAtUtc = DateTime.UtcNow.ToString("O");
                Save();
                onChanged?.Invoke();
            }
        }

        return entry;
    }

    public bool SetAlias(
        string fixedDeviceId,
        string alias,
        string deviceName = null)
    {
        var entry = Get(fixedDeviceId) ??
                    Register(fixedDeviceId, deviceName);
        if (entry == null)
            return false;

        alias = alias?.Trim() ?? string.Empty;
        if (entry.alias == alias)
            return true;

        entry.alias = alias;
        entry.updatedAtUtc = DateTime.UtcNow.ToString("O");
        Save();
        onChanged?.Invoke();
        return true;
    }

    public string GetAlias(
        string fixedDeviceId,
        string fallbackDeviceName)
    {
        var entry = _devices.FirstOrDefault(
            item => item.fixedDeviceId == fixedDeviceId);
        return string.IsNullOrWhiteSpace(entry?.alias)
            ? fallbackDeviceName ?? string.Empty
            : entry.alias;
    }

    public bool AssignUser(string fixedDeviceId, string userId)
    {
        var entry = Get(fixedDeviceId) ??
                    Register(fixedDeviceId, null);
        if (entry == null)
            return false;

        userId = userId?.Trim() ?? string.Empty;
        if (entry.assignedUserId == userId)
            return true;

        entry.assignedUserId = userId;
        entry.updatedAtUtc = DateTime.UtcNow.ToString("O");
        Save();
        onChanged?.Invoke();
        return true;
    }

    public string GetAssignedUserId(string fixedDeviceId)
    {
        return _devices.FirstOrDefault(
            item => item.fixedDeviceId == fixedDeviceId)?.assignedUserId
            ?? string.Empty;
    }

    public int ClearAssignedUser(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return 0;

        var changed = _devices
            .Where(item => item.assignedUserId == userId)
            .ToArray();
        if (changed.Length == 0)
            return 0;

        var now = DateTime.UtcNow.ToString("O");
        foreach (var entry in changed)
        {
            entry.assignedUserId = string.Empty;
            entry.updatedAtUtc = now;
        }
        Save();
        onChanged?.Invoke();
        return changed.Length;
    }

    public bool RemoveDisconnected(string fixedDeviceId)
    {
        var entry = Get(fixedDeviceId);
        if (entry == null || entry.isConnected)
            return false;

        _devices.Remove(entry);
        Save();
        onChanged?.Invoke();
        return true;
    }

    public bool MarkStatusReceived(string fixedDeviceId, string deviceName = null)
    {
        var entry = Register(fixedDeviceId, deviceName);
        if (entry == null)
            return false;

        var now = DateTime.UtcNow.ToString("O");
        entry.isConnected = true;
        entry.lastStatusAtUtc = now;
        entry.updatedAtUtc = now;
        Save();
        onChanged?.Invoke();
        return true;
    }

    public bool MarkDisconnected(string fixedDeviceId)
    {
        var entry = _devices.FirstOrDefault(
            item => item.fixedDeviceId == fixedDeviceId);
        if (entry == null)
            return false;

        var now = DateTime.UtcNow.ToString("O");
        entry.isConnected = false;
        entry.lastDisconnectedAtUtc = now;
        entry.updatedAtUtc = now;
        Save();
        onChanged?.Invoke();
        return true;
    }

    public RTCDeviceRegistryEntry Get(string fixedDeviceId)
    {
        return _devices.FirstOrDefault(
            item => item.fixedDeviceId == fixedDeviceId);
    }

    public ERTCDeviceConnectionHealth GetHealth(
        RTCDeviceRegistryEntry entry,
        DateTime? nowUtc = null)
    {
        if (entry == null || !entry.isConnected)
            return ERTCDeviceConnectionHealth.Disconnected;

        var reference = ParseUtc(entry.lastStatusAtUtc);
        if (!reference.HasValue)
        {
            reference = ParseUtc(entry.lastConnectedAtUtc);
            if (!reference.HasValue)
                return ERTCDeviceConnectionHealth.Connecting;
        }

        var ageSeconds = ((nowUtc ?? DateTime.UtcNow) - reference.Value)
            .TotalSeconds;
        if (ageSeconds > NoResponseAfterSeconds)
            return ERTCDeviceConnectionHealth.NoResponse;
        if (string.IsNullOrWhiteSpace(entry.lastStatusAtUtc))
            return ERTCDeviceConnectionHealth.Connecting;
        return ageSeconds > DelayedAfterSeconds
            ? ERTCDeviceConnectionHealth.Delayed
            : ERTCDeviceConnectionHealth.Online;
    }

    public static string GetHealthText(ERTCDeviceConnectionHealth health)
    {
        switch (health)
        {
            case ERTCDeviceConnectionHealth.Online:
                return "정상";
            case ERTCDeviceConnectionHealth.Delayed:
                return "지연";
            case ERTCDeviceConnectionHealth.NoResponse:
                return "무응답";
            case ERTCDeviceConnectionHealth.Disconnected:
                return "연결 종료";
            default:
                return "연결 중";
        }
    }

    public static double GetStatusAgeSeconds(
        RTCDeviceRegistryEntry entry,
        DateTime? nowUtc = null)
    {
        var statusAt = ParseUtc(entry?.lastStatusAtUtc);
        return statusAt.HasValue
            ? Math.Max(0d, ((nowUtc ?? DateTime.UtcNow) - statusAt.Value)
                .TotalSeconds)
            : double.PositiveInfinity;
    }

#if UNITY_EDITOR
    public bool SetEditorTestConnectionState(
        string fixedDeviceId,
        bool isConnected,
        double statusAgeSeconds)
    {
        var entry = Get(fixedDeviceId);
        if (entry == null)
            return false;

        var now = DateTime.UtcNow;
        entry.isConnected = isConnected;
        entry.lastStatusAtUtc = double.IsPositiveInfinity(statusAgeSeconds)
            ? string.Empty
            : now.AddSeconds(-statusAgeSeconds).ToString("O");
        entry.lastDisconnectedAtUtc = isConnected
            ? string.Empty
            : now.ToString("O");
        entry.updatedAtUtc = now.ToString("O");
        Save();
        onChanged?.Invoke();
        return true;
    }
#endif

    private static DateTime? ParseUtc(string value)
    {
        return DateTime.TryParse(
            value,
            null,
            System.Globalization.DateTimeStyles.RoundtripKind,
            out var parsed)
            ? parsed.ToUniversalTime()
            : null;
    }

    private void Save()
    {
        Directory.CreateDirectory(OutputDirectory);
        var json = JsonUtility.ToJson(
            new RTCDeviceRegistryCollection { devices = _devices },
            true);
        File.WriteAllText(RegistryPath, json, new UTF8Encoding(false));
    }
}

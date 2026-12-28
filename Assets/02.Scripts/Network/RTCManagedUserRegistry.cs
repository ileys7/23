using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

[Serializable]
public sealed class RTCManagedUserEntry
{
    public string userId;
    public string displayName;
    public string createdAtUtc;
    public string updatedAtUtc;
}

[Serializable]
internal sealed class RTCManagedUserRegistryCollection
{
    public List<RTCManagedUserEntry> users =
        new List<RTCManagedUserEntry>();
}

public sealed class RTCManagedUserRegistry
{
    private readonly List<RTCManagedUserEntry> _users =
        new List<RTCManagedUserEntry>();
    private string _outputDirectoryOverride;

    public IReadOnlyList<RTCManagedUserEntry> Users => _users;
    public string OutputDirectory =>
        string.IsNullOrWhiteSpace(_outputDirectoryOverride)
            ? Path.Combine(
                Application.persistentDataPath,
                "VRAIN_Plus",
                "Users")
            : _outputDirectoryOverride;
    public string RegistryPath =>
        Path.Combine(OutputDirectory, "user-registry.json");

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
            var collection =
                JsonUtility.FromJson<RTCManagedUserRegistryCollection>(
                    File.ReadAllText(RegistryPath, Encoding.UTF8));
            _users.Clear();
            if (collection?.users != null)
                _users.AddRange(collection.users);
            onChanged?.Invoke();
            return _users.Count;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                $"[RTC-USERS] Failed to load registry: {exception.Message}");
            return 0;
        }
    }

    public RTCManagedUserEntry Add(string displayName)
    {
        displayName = displayName?.Trim();
        if (string.IsNullOrWhiteSpace(displayName))
            return null;

        var timestamp = DateTime.UtcNow.ToString("O");
        var entry = new RTCManagedUserEntry
        {
            userId = $"USR-{Guid.NewGuid():N}",
            displayName = displayName,
            createdAtUtc = timestamp,
            updatedAtUtc = timestamp
        };
        _users.Add(entry);
        Save();
        onChanged?.Invoke();
        return entry;
    }

    public RTCManagedUserEntry Get(string userId)
    {
        return string.IsNullOrWhiteSpace(userId)
            ? null
            : _users.FirstOrDefault(item => item.userId == userId);
    }

    public bool UpdateDisplayName(string userId, string displayName)
    {
        var entry = Get(userId);
        displayName = displayName?.Trim();
        if (entry == null || string.IsNullOrWhiteSpace(displayName))
            return false;
        if (entry.displayName == displayName)
            return true;

        entry.displayName = displayName;
        entry.updatedAtUtc = DateTime.UtcNow.ToString("O");
        Save();
        onChanged?.Invoke();
        return true;
    }

    public bool Remove(string userId)
    {
        var entry = Get(userId);
        if (entry == null)
            return false;

        _users.Remove(entry);
        Save();
        onChanged?.Invoke();
        return true;
    }

#if UNITY_EDITOR
    public RTCManagedUserEntry AddEditorTest(
        string userId,
        string displayName)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(displayName))
        {
            return null;
        }

        var entry = Get(userId);
        var timestamp = DateTime.UtcNow.ToString("O");
        if (entry == null)
        {
            entry = new RTCManagedUserEntry
            {
                userId = userId.Trim(),
                displayName = displayName.Trim(),
                createdAtUtc = timestamp,
                updatedAtUtc = timestamp
            };
            _users.Add(entry);
        }
        else
        {
            entry.displayName = displayName.Trim();
            entry.updatedAtUtc = timestamp;
        }

        Save();
        onChanged?.Invoke();
        return entry;
    }
#endif

    private void Save()
    {
        Directory.CreateDirectory(OutputDirectory);
        var json = JsonUtility.ToJson(
            new RTCManagedUserRegistryCollection { users = _users },
            true);
        File.WriteAllText(RegistryPath, json, new UTF8Encoding(false));
    }
}

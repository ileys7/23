using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public enum ETrainingEndReason
{
    Natural,
    Administrator
}

[Serializable]
public sealed class TrainingResultRecord
{
    public string sessionId;
    public string participantId;
    public string fixedDeviceId;
    public int roomId;
    public string roomName;
    public ETrainingType trainingType;
    public string trainingTypeName;
    public EDifficulty difficulty;
    public string difficultyName;
    public string userName;
    public string managedUserId;
    public string reportedUserName;
    public string deviceName;
    public string deviceAlias;
    public string startedAtUtc;
    public string endedAtUtc;
    public float activeElapsedSeconds;
    public int score;
    public int currentTrainingCount;
    public int totalTrainingCount;
    public ETrainingEndReason endReason;
    public string endReasonName;
}

[Serializable]
internal sealed class TrainingResultRecordCollection
{
    public List<TrainingResultRecord> records = new List<TrainingResultRecord>();
}

public readonly struct TrainingResultExportInfo
{
    public TrainingResultExportInfo(string csvPath, string jsonPath, int recordCount)
    {
        CsvPath = csvPath;
        JsonPath = jsonPath;
        RecordCount = recordCount;
    }

    public string CsvPath { get; }
    public string JsonPath { get; }
    public int RecordCount { get; }
}

public sealed class TrainingResultStore
{
    private readonly List<TrainingResultRecord> _records = new List<TrainingResultRecord>();
    private string _outputDirectoryOverride;

    public IReadOnlyList<TrainingResultRecord> Records => _records;
    public int Count => _records.Count;
    public string OutputDirectory =>
        string.IsNullOrWhiteSpace(_outputDirectoryOverride)
            ? Path.Combine(Application.persistentDataPath, "VRAIN_Plus", "TrainingResults")
            : _outputDirectoryOverride;

    public event Action onChanged;

    public void SetOutputDirectoryOverride(string outputDirectory)
    {
        _outputDirectoryOverride = outputDirectory;
    }

    public bool Add(TrainingResultRecord record)
    {
        if (record == null ||
            string.IsNullOrWhiteSpace(record.sessionId) ||
            string.IsNullOrWhiteSpace(record.userName))
        {
            Debug.LogWarning("[RTC-RESULTS] Ignored invalid training result.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(record.participantId))
            record.participantId = $"legacy-{record.userName}";

        if (_records.Any(item =>
                item.sessionId == record.sessionId &&
                SameParticipant(item, record)))
        {
            return false;
        }

        record.trainingTypeName = record.trainingType.ToString();
        record.difficultyName = record.difficulty.ToString();
        record.endReasonName = record.endReason.ToString();
        _records.Add(record);
        SaveLatestJson();
        onChanged?.Invoke();
        return true;
    }

    private static bool SameParticipant(TrainingResultRecord first, TrainingResultRecord second)
    {
        // Multiple desktop clients can share the same persistent device ID.
        if (!string.IsNullOrWhiteSpace(first.managedUserId) &&
            !string.IsNullOrWhiteSpace(second.managedUserId))
            return first.managedUserId == second.managedUserId;

        return first.participantId == second.participantId;
    }

    public int LoadLatest()
    {
        var latestPath = Path.Combine(OutputDirectory, "training-results-latest.json");
        if (!File.Exists(latestPath))
            return 0;

        try
        {
            var collection = JsonUtility.FromJson<TrainingResultRecordCollection>(
                File.ReadAllText(latestPath, Encoding.UTF8));
            _records.Clear();
            if (collection?.records != null)
                _records.AddRange(collection.records);
            onChanged?.Invoke();
            return _records.Count;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                $"[RTC-RESULTS] Failed to load latest results: {exception.Message}");
            return 0;
        }
    }

    public bool ClearAll()
    {
        var removedRecordCount = _records.Count;

        try
        {
            var removedFileCount = 0;
            if (Directory.Exists(OutputDirectory))
            {
                var resultFiles = Directory
                    .GetFiles(
                        OutputDirectory,
                        "training-results-*.*",
                        SearchOption.TopDirectoryOnly)
                    .Where(path =>
                        string.Equals(
                            Path.GetExtension(path),
                            ".csv",
                            StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(
                            Path.GetExtension(path),
                            ".json",
                            StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                foreach (var resultFile in resultFiles)
                {
                    File.Delete(resultFile);
                    removedFileCount++;
                }
            }

            _records.Clear();
            onChanged?.Invoke();
            Debug.Log(
                $"[RTC-RESULTS] Cleared records={removedRecordCount} " +
                $"files={removedFileCount} path={OutputDirectory}");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"[RTC-RESULTS] Failed to clear results: {exception.Message}");
            return false;
        }
    }

    public TrainingResultExportInfo Export()
    {
        Directory.CreateDirectory(OutputDirectory);
        var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var csvPath = Path.Combine(OutputDirectory, $"training-results-{timestamp}.csv");
        var jsonPath = Path.Combine(OutputDirectory, $"training-results-{timestamp}.json");

        File.WriteAllText(csvPath, BuildCsv(_records), new UTF8Encoding(true));
        File.WriteAllText(jsonPath, BuildJson(), new UTF8Encoding(false));
        return new TrainingResultExportInfo(csvPath, jsonPath, _records.Count);
    }

    public string ExportCsv(
        IReadOnlyList<TrainingResultRecord> records,
        string fileLabel)
    {
        if (records == null || records.Count == 0)
            return string.Empty;

        Directory.CreateDirectory(OutputDirectory);
        var timestamp = DateTime.Now.ToString(
            "yyyyMMdd-HHmmss",
            CultureInfo.InvariantCulture);
        var safeLabel = string.IsNullOrWhiteSpace(fileLabel)
            ? "selection"
            : new string(fileLabel
                .Where(character =>
                    char.IsLetterOrDigit(character) ||
                    character == '-' ||
                    character == '_')
                .ToArray());
        var csvPath = Path.Combine(
            OutputDirectory,
            $"training-results-{safeLabel}-{timestamp}.csv");
        File.WriteAllText(csvPath, BuildCsv(records), new UTF8Encoding(true));
        Debug.Log(
            $"[RTC-RESULTS] Exported CSV count={records.Count} path={csvPath}");
        return csvPath;
    }

    private void SaveLatestJson()
    {
        Directory.CreateDirectory(OutputDirectory);
        File.WriteAllText(
            Path.Combine(OutputDirectory, "training-results-latest.json"),
            BuildJson(),
            new UTF8Encoding(false));
    }

    private string BuildJson()
    {
        return JsonUtility.ToJson(
            new TrainingResultRecordCollection { records = _records },
            true);
    }

    private static string BuildCsv(
        IEnumerable<TrainingResultRecord> records)
    {
        var builder = new StringBuilder();
        builder.AppendLine(
            "sessionId,participantId,fixedDeviceId,roomId,roomName,trainingType,difficulty," +
            "userName,managedUserId,reportedUserName,deviceName,deviceAlias," +
            "startedAtUtc,endedAtUtc,activeElapsedSeconds,score,currentTrainingCount," +
            "totalTrainingCount,endReason");

        foreach (var record in records)
        {
            builder.AppendLine(string.Join(",",
                EscapeCsv(record.sessionId),
                EscapeCsv(record.participantId),
                EscapeCsv(record.fixedDeviceId),
                record.roomId.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(record.roomName),
                EscapeCsv(record.trainingType.ToString()),
                EscapeCsv(record.difficulty.ToString()),
                EscapeCsv(record.userName),
                EscapeCsv(record.managedUserId),
                EscapeCsv(record.reportedUserName),
                EscapeCsv(record.deviceName),
                EscapeCsv(record.deviceAlias),
                EscapeCsv(record.startedAtUtc),
                EscapeCsv(record.endedAtUtc),
                record.activeElapsedSeconds.ToString("0.###", CultureInfo.InvariantCulture),
                record.score.ToString(CultureInfo.InvariantCulture),
                record.currentTrainingCount.ToString(CultureInfo.InvariantCulture),
                record.totalTrainingCount.ToString(CultureInfo.InvariantCulture),
                EscapeCsv(record.endReason.ToString())));
        }

        return builder.ToString();
    }

    private static string EscapeCsv(string value)
    {
        value ??= string.Empty;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}

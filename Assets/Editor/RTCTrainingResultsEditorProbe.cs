#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using RemoteLectureSystem;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[InitializeOnLoad]
public static class RTCTrainingResultsEditorProbe
{
    private const string EnabledKey = "VRAIN.RTCResults.EditorProbeEnabled";

    static RTCTrainingResultsEditorProbe()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    public static void EnableNextPlay()
    {
        EditorPrefs.SetBool(EnabledKey, true);
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode ||
            !EditorPrefs.GetBool(EnabledKey, false))
        {
            return;
        }

        EditorPrefs.DeleteKey(EnabledKey);
        new GameObject(nameof(RTCTrainingResultsEditorDriver))
            .AddComponent<RTCTrainingResultsEditorDriver>();
    }
}

public sealed class RTCTrainingResultsTestPeer : RTCUserPeer
{
    public EProtocol? LastApplicationProtocolSent { get; private set; }

    public override void Send(Packet msg)
    {
        // The probe exercises the production room/peer lifecycle without a socket.
        if (System.Enum.IsDefined(typeof(EProtocol), msg.ProtocolID))
            LastApplicationProtocolSent = (EProtocol)msg.ProtocolID;
    }
}

public sealed class RTCTrainingResultsEditorDriver : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;
        var server = RTCServer.Instance;
        if (server == null)
        {
            Debug.LogError("[RTC-RESULTS-EDITOR] FAIL RTCServer missing");
            yield break;
        }

        UIManager.Instance.GetUI<UI_AdminStart>().HideScreen();
        var adminMain = UIManager.Instance.GetUI<UI_AdminMain>();
        adminMain.ShowScreen();

        var outputDirectory = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "Logs",
            "RTCResults",
            "Editor");
        server.TrainingResults.SetOutputDirectoryOverride(outputDirectory);
        var deviceRegistryDirectory = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "Logs",
            "RTCDevices",
            "Editor");
        server.DeviceRegistry.SetOutputDirectoryOverride(deviceRegistryDirectory);
        var userRegistryDirectory = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "Logs",
            "RTCUsers",
            "Editor");
        server.ManagedUsers.SetOutputDirectoryOverride(userRegistryDirectory);
        var readinessEvidenceDirectory = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "Logs",
            "RTCReadiness",
            "Editor");
        Directory.CreateDirectory(readinessEvidenceDirectory);
        var reconnectEvidenceDirectory = Path.Combine(
            Directory.GetParent(Application.dataPath).FullName,
            "Logs",
            "RTCReconnect",
            "Editor");
        Directory.CreateDirectory(reconnectEvidenceDirectory);
        var baselineCount = server.TrainingResults.Count;
        var reconnectTimerStartedAt = Time.realtimeSinceStartup;
        var reconnectTimerFired = false;
        var reconnectTimerElapsed = 0f;
        var reconnectTimer = RTCClient.ScheduleEditorTestReconnect(() =>
        {
            reconnectTimerFired = true;
            reconnectTimerElapsed =
                Time.realtimeSinceStartup - reconnectTimerStartedAt;
        });
        var restoredClientScore = 0;
        var restoredClientCount = 0;
        var restoredClientPaused = false;
        var activeRecoveryExecuted = false;
        var reloadRecoveryExecuted = false;
        var activeRecoveryPath =
            RTCClient.ExecuteRecoveryPath(
                true,
                () =>
                {
                    activeRecoveryExecuted = true;
                    RTCClient.ApplyRecoverySnapshot(
                        value => restoredClientScore = value,
                        value => restoredClientCount = value,
                        value => restoredClientPaused = value,
                        ETrainingState.Paused,
                        75,
                        7);
                },
                () => reloadRecoveryExecuted = true) ==
            RTCClient.ERecoveryExecutionPath.ActiveScene;
        var reloadRecoveryPath =
            RTCClient.ExecuteRecoveryPath(
                false,
                () => activeRecoveryExecuted = false,
                () => reloadRecoveryExecuted = true) ==
            RTCClient.ERecoveryExecutionPath.SceneReload;
        var recoverySnapshotApplied =
            activeRecoveryExecuted &&
            reloadRecoveryExecuted &&
            restoredClientScore == 75 &&
            restoredClientCount == 7 &&
            restoredClientPaused;

        const string identityTestKey =
            "VRAIN.FixedDeviceId.EditorProbe";
        PlayerPrefs.DeleteKey(identityTestKey);
        var persistentIdFirst =
            RTCDeviceIdentity.GetOrCreateEditorTest(identityTestKey);
        var persistentIdSecond =
            RTCDeviceIdentity.GetOrCreateEditorTest(identityTestKey);
        var fixedIdentityPersists =
            persistentIdFirst == persistentIdSecond &&
            persistentIdFirst.StartsWith("QST-");
        PlayerPrefs.DeleteKey(identityTestKey);

        var naturalPeer = CreatePeer("Same Display Name");
        var administratorPeer = CreatePeer("Same Display Name");
        naturalPeer.SetEditorTestDeviceIdentity(
            "QST-EDITOR-001",
            "Quest-Mock-Natural");
        administratorPeer.SetEditorTestDeviceIdentity(
            "QST-EDITOR-002",
            "Quest-Mock-Administrator");
        var naturalAliasSaved =
            naturalPeer.UI.SetEditorTestDeviceAlias("Quest-01");
        var administratorAliasSaved =
            administratorPeer.UI.SetEditorTestDeviceAlias("Quest-02");
        adminMain.ShowManagedUserManagement();
        var naturalManagedUser =
            adminMain.AddEditorTestManagedUser("Patient Natural");
        var administratorManagedUser =
            adminMain.AddEditorTestManagedUser("Patient Administrator");
        server.UserList.Add(naturalPeer);
        server.UserList.Add(administratorPeer);
        var naturalSelection =
            server.TrySelectManagedUser(
                naturalPeer,
                naturalManagedUser?.userId,
                out _) == EManagedUserSelectionResult.Success;
        var administratorSelection =
            server.TrySelectManagedUser(
                administratorPeer,
                administratorManagedUser?.userId,
                out _) == EManagedUserSelectionResult.Success;
        var duplicateSelectionPeer = CreatePeer("Duplicate Selection");
        server.UserList.Add(duplicateSelectionPeer);
        var duplicateSelectionRejected =
            server.TrySelectManagedUser(
                duplicateSelectionPeer,
                naturalManagedUser?.userId,
                out _) == EManagedUserSelectionResult.AlreadyActive;
        var unknownSelectionRejected =
            server.TrySelectManagedUser(
                duplicateSelectionPeer,
                "USR-UNKNOWN",
                out _) == EManagedUserSelectionResult.InvalidUser;
        var lockedSelectionRejected =
            server.TrySelectManagedUser(
                naturalPeer,
                administratorManagedUser?.userId,
                out _) == EManagedUserSelectionResult.Locked;
        server.UserList.Remove(duplicateSelectionPeer);
        Destroy(duplicateSelectionPeer.gameObject);
        var naturalUserAssigned =
            naturalPeer.UI.SetEditorTestAssignedUser(
                naturalManagedUser?.userId);
        var administratorUserAssigned =
            administratorPeer.UI.SetEditorTestAssignedUser(
                administratorManagedUser?.userId);
        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCUsers/Editor/AdminManagedUsers.png");
        yield return new WaitForSecondsRealtime(1f);
        adminMain.HideManagedUserManagement();
        server.CreateRoom(
            "EDITOR_RESULT_LIFECYCLE",
            ETrainingType.CleanWindow,
            EDifficulty.Easy);
        var room = server.RoomList.Last();
        server.CreateRoom(
            "EDITOR_DRAG_TARGET",
            ETrainingType.CleanWindow,
            EDifficulty.Easy);
        var dragTargetRoom = server.RoomList.Last();
        var naturalAssignedToRoom =
            server.TryAssignPlayerToRoom(
                naturalPeer,
                room,
                out _);
        var naturalMovedBetweenRooms =
            server.TryAssignPlayerToRoom(
                naturalPeer,
                dragTargetRoom,
                out _);
        var naturalMovedToLobby =
            server.TryMovePlayerToLobby(naturalPeer, out _);
        var naturalReturnedToRoom =
            server.TryAssignPlayerToRoom(
                naturalPeer,
                room,
                out _);
        var administratorAssignedToRoom =
            server.TryAssignPlayerToRoom(
                administratorPeer,
                room,
                out _);
        var administratorMoveProtocol =
            administratorPeer.LastApplicationProtocolSent ==
            EProtocol.SC_SND_ADMIN_ROOM_ASSIGNMENT;
        server.SelectRoom(room);
        var readinessBlocked =
            !room.StartTraining() &&
            room.LastStartBlockReason.Contains("준비되지 않은 참가자");
        naturalPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Wait, 0f, 0, 0, 0, "Quest-Mock-Natural");
        administratorPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Wait, 0f, 0, 0, 0,
            "Quest-Mock-Administrator");
        adminMain.UpdateUserList();
        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCReadiness/Editor/AdminReadiness.png");
        yield return new WaitForSecondsRealtime(1f);
        var readinessLabel =
            adminMain.GetVisualElement("label_readiness") as Label;
        var readinessButton =
            adminMain.GetVisualElement("button_training") as Button;
        var readinessUiPass =
            room.CanStartTraining &&
            room.ReadyUserNum == 2 &&
            readinessLabel?.text == "준비 2/2" &&
            readinessButton?.enabledSelf == true;
        var readinessStartPassed = room.StartTraining();

        naturalPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Progress, 40f, 70, 7, 10, "Quest-Mock-Natural");
        naturalPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Complete, 42.5f, 80, 8, 10, "Quest-Mock-Natural");

        administratorPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Progress, 45f, 75, 7, 10, "Quest-Mock-Administrator");
        var reconnectSessionId = administratorPeer.TrainingSessionId;
        var reconnectCaptured =
            server.CaptureReconnectState(administratorPeer);
        room.RemoveUser(administratorPeer);
        server.UserList.Remove(administratorPeer);
        server.DeviceRegistry.MarkDisconnected("QST-EDITOR-002");
        var disconnectedBeforeReconnect =
            server.DeviceRegistry.GetHealth(
                server.DeviceRegistry.Get("QST-EDITOR-002")) ==
            ERTCDeviceConnectionHealth.Disconnected;
        var reconnectedPeer = CreatePeer("Same Display Name");
        server.UserList.Add(reconnectedPeer);
        reconnectedPeer.SetEditorTestDeviceIdentity(
            "QST-EDITOR-002",
            "Quest-Mock-Administrator");
        var reconnectSelection =
            server.TrySelectManagedUser(
                reconnectedPeer,
                administratorManagedUser?.userId,
                out _) == EManagedUserSelectionResult.Success;
        var reconnectRestored =
            reconnectSelection &&
            reconnectedPeer.Room == room &&
            room.UserList.Contains(reconnectedPeer) &&
            reconnectedPeer.TrainingSessionId == reconnectSessionId &&
            reconnectedPeer.TrainingState == ETrainingState.Progress &&
            reconnectedPeer.TrainingElapsedSeconds == 45f &&
            reconnectedPeer.Score == 75 &&
            reconnectedPeer.CurTrainingCount == 7 &&
            reconnectedPeer.LastApplicationProtocolSent ==
                EProtocol.SC_SND_TRAINING_RECOVERY;
        administratorPeer = reconnectedPeer;
        administratorPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Progress, 46f, 78, 8, 10,
            "Quest-Mock-Administrator");
        var onlineAfterReconnect =
            server.DeviceRegistry.GetHealth(
                server.DeviceRegistry.Get("QST-EDITOR-002")) ==
            ERTCDeviceConnectionHealth.Online;
        adminMain.UpdateUserList();
        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCReconnect/Editor/AdminReconnectRecovery.png");
        yield return new WaitForSecondsRealtime(1f);
        room.EndTraining();

        var waitedForFinalStatus =
            room.State == ETrainingState.Complete &&
            administratorPeer.Room == room &&
            !administratorPeer.HasTrainingResult;

        yield return null;
        administratorPeer.ApplyEditorTestTrainingStatus(
            ETrainingState.Complete, 47.75f, 90, 9, 10,
            "Quest-Mock-Administrator");

        var deadline = Time.realtimeSinceStartup + 4f;
        while (room.State != ETrainingState.Wait &&
               Time.realtimeSinceStartup < deadline)
        {
            yield return null;
        }

        var newRecords = server.TrainingResults.Records
            .Skip(baselineCount)
            .ToArray();
        var participantIdsDistinct =
            naturalPeer.ParticipantId != administratorPeer.ParticipantId;
        var duplicateRejected =
            !naturalPeer.RecordTrainingResult(ETrainingEndReason.Administrator);

        adminMain.UpdateTrainingResultInfo();
        var exportButton = adminMain.GetVisualElement("button_export_results") as Button;
        var resultLabel = adminMain.GetVisualElement("label_result_count") as Label;
        var export = adminMain.ExportTrainingResults();

        yield return null;
        ScreenCapture.CaptureScreenshot("Logs/RTCResults/Editor/AdminResults.png");
        yield return new WaitForSecondsRealtime(1f);

        var csv = File.Exists(export.CsvPath)
            ? File.ReadAllText(export.CsvPath)
            : string.Empty;
        var json = File.Exists(export.JsonPath)
            ? File.ReadAllText(export.JsonPath)
            : string.Empty;
        var latestJsonPath = Path.Combine(
            outputDirectory,
            "training-results-latest.json");
        var restoredStore = new TrainingResultStore();
        restoredStore.SetOutputDirectoryOverride(outputDirectory);
        var restoredCount = restoredStore.LoadLatest();
        var restoredRegistry = new RTCDeviceRegistry();
        restoredRegistry.SetOutputDirectoryOverride(deviceRegistryDirectory);
        var restoredDeviceCount = restoredRegistry.Load();
        var restoredUsers = new RTCManagedUserRegistry();
        restoredUsers.SetOutputDirectoryOverride(userRegistryDirectory);
        var restoredUserCount = restoredUsers.Load();
        var aliasRegistryPersists =
            restoredDeviceCount >= 2 &&
            restoredRegistry.GetAlias(
                "QST-EDITOR-001",
                string.Empty) == "Quest-01" &&
            restoredRegistry.GetAlias(
                "QST-EDITOR-002",
                string.Empty) == "Quest-02";
        var userAssignmentPersists =
            naturalManagedUser != null &&
            administratorManagedUser != null &&
            restoredUserCount >= 2 &&
            restoredUsers.Get(naturalManagedUser.userId)?.displayName ==
                "Patient Natural" &&
            restoredUsers.Get(administratorManagedUser.userId)?.displayName ==
                "Patient Administrator" &&
            restoredRegistry.GetAssignedUserId("QST-EDITOR-001") ==
                naturalManagedUser.userId &&
            restoredRegistry.GetAssignedUserId("QST-EDITOR-002") ==
                administratorManagedUser.userId;

        var naturalRecord = newRecords.FirstOrDefault(record =>
            record.participantId == naturalPeer.ParticipantId);
        var administratorRecord = newRecords.FirstOrDefault(record =>
            record.participantId == administratorPeer.ParticipantId);
        if (naturalRecord == null || administratorRecord == null)
        {
            Debug.LogError(
                "[RTC-RESULT-HISTORY-EDITOR] FAIL lifecycle records missing");
            yield break;
        }
        adminMain.ShowTrainingResultHistory();
        var historyButton =
            adminMain.GetVisualElement("button_show_result_history") as Button;
        var resultDetail =
            adminMain.GetVisualElement("label_result_detail") as Label;
        var localDate = System.DateTime.Parse(administratorRecord.startedAtUtc)
            .ToLocalTime()
            .ToString("yyyy-MM-dd");
        adminMain.SetEditorTestHistoryFilters(localDate, string.Empty, "전체");
        var dateFilterIncludesBoth = adminMain.HistoryFilteredCount >= 2;
        adminMain.SetEditorTestHistoryFilters(
            localDate,
            "Quest-02",
            ETrainingType.CleanWindow.ToString());
        var filterMatchedOne = adminMain.HistoryFilteredCount == 1;
        var detailSelected = adminMain.SelectEditorTestHistoryResult(
            administratorPeer.ParticipantId);
        var selectedCsvPath = adminMain.ExportSelectedTrainingResultCsv();
        var filteredCsvPath = adminMain.ExportFilteredTrainingResultsCsv();

        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCResults/Editor/AdminResultHistory.png");
        yield return new WaitForSecondsRealtime(1f);

        var selectedCsv = File.Exists(selectedCsvPath)
            ? File.ReadAllText(selectedCsvPath)
            : string.Empty;
        var filteredCsv = File.Exists(filteredCsvPath)
            ? File.ReadAllText(filteredCsvPath)
            : string.Empty;
        var historyPass =
            adminMain.IsResultHistoryVisible &&
            historyButton != null &&
            historyButton.enabledSelf &&
            dateFilterIncludesBoth &&
            filterMatchedOne &&
            detailSelected &&
            adminMain.SelectedHistoryResult == administratorRecord &&
            resultDetail != null &&
            resultDetail.text.Contains("90점") &&
            resultDetail.text.Contains("9/10") &&
            resultDetail.text.Contains("Administrator") &&
            resultDetail.text.Contains("Quest-02") &&
            resultDetail.text.Contains("QST-EDITOR-002") &&
            File.Exists(selectedCsvPath) &&
            File.Exists(filteredCsvPath) &&
            selectedCsv.Contains("Quest-Mock-Administrator") &&
            selectedCsv.Contains("Quest-02") &&
            selectedCsv.Contains("QST-EDITOR-002") &&
            !selectedCsv.Contains("Quest-Mock-Natural") &&
            filteredCsv.Contains("Quest-Mock-Administrator") &&
            !filteredCsv.Contains("Quest-Mock-Natural");

        adminMain.HideTrainingResultHistory();
        var temporaryManagedUser =
            adminMain.AddEditorTestManagedUser("Patient Temporary");
        var userRenamed = temporaryManagedUser != null &&
            adminMain.UpdateManagedUser(
                temporaryManagedUser.userId,
                "Patient Temporary Renamed");
        server.RegisterDevice(
            "QST-EDITOR-DELETE",
            "Quest-Mock-Delete");
        server.DeviceRegistry.SetEditorTestConnectionState(
            "QST-EDITOR-DELETE",
            false,
            1d);
        var temporaryAssigned =
            server.AssignDeviceUser(
                "QST-EDITOR-DELETE",
                temporaryManagedUser?.userId);
        var userDeleted = temporaryManagedUser != null &&
            adminMain.DeleteManagedUser(temporaryManagedUser.userId);
        var assignmentClearedOnUserDelete =
            server.DeviceRegistry.GetAssignedUserId(
                "QST-EDITOR-DELETE") == string.Empty;
        var offlineDeviceDeleted =
            adminMain.DeleteEditorTestOfflineDevice(
                "QST-EDITOR-DELETE") &&
            server.DeviceRegistry.Get("QST-EDITOR-DELETE") == null;
        adminMain.ShowManagedUserManagement();
        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCUsers/Editor/AdminUserRegistryEditing.png");
        yield return new WaitForSecondsRealtime(1f);
        var managedUserControlsVisible =
            adminMain.GetVisualElement(
                $"managed_user_save_{naturalManagedUser.userId}") != null &&
            adminMain.GetVisualElement(
                $"managed_user_delete_{naturalManagedUser.userId}") != null;
        adminMain.HideManagedUserManagement();

        server.RegisterDevice(
            "QST-EDITOR-DELAYED",
            "Quest-Mock-Delayed");
        server.RegisterDevice(
            "QST-EDITOR-OFFLINE",
            "Quest-Mock-Offline");
        var onlineStateSet =
            server.DeviceRegistry.SetEditorTestConnectionState(
                "QST-EDITOR-001",
                true,
                1d);
        var noResponseStateSet =
            server.DeviceRegistry.SetEditorTestConnectionState(
                "QST-EDITOR-002",
                true,
                12d);
        var delayedStateSet =
            server.DeviceRegistry.SetEditorTestConnectionState(
                "QST-EDITOR-DELAYED",
                true,
                5d);
        var disconnectedStateSet =
            server.DeviceRegistry.SetEditorTestConnectionState(
                "QST-EDITOR-OFFLINE",
                false,
                2d);
        var offlineDeviceUpdated =
            adminMain.UpdateEditorTestOfflineDevice(
                "QST-EDITOR-OFFLINE",
                "Quest-Offline-Edited",
                naturalManagedUser.userId);
        var connectedDeleteBlocked =
            !server.DeleteDisconnectedDevice("QST-EDITOR-001");
        adminMain.ShowDeviceStatus();
        naturalPeer.UI.UpdateInfo();
        administratorPeer.UI.UpdateInfo();
        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCDevices/Editor/AdminDeviceStatus.png");
        yield return new WaitForSecondsRealtime(1f);

        var naturalConnectionLabel =
            naturalPeer.UI.Root.Q<Label>("label_connection_health");
        var administratorConnectionLabel =
            administratorPeer.UI.Root.Q<Label>("label_connection_health");
        var deviceSummary =
            adminMain.GetVisualElement("label_device_status_summary") as Label;
        var naturalDevice = server.DeviceRegistry.Get("QST-EDITOR-001");
        var noResponseDevice = server.DeviceRegistry.Get("QST-EDITOR-002");
        var offlineDevice =
            server.DeviceRegistry.Get("QST-EDITOR-OFFLINE");
        var delayedDevice =
            server.DeviceRegistry.Get("QST-EDITOR-DELAYED");
        var boundaryReference = System.DateTime.UtcNow;
        var boundaryDevice = new RTCDeviceRegistryEntry
        {
            isConnected = true,
            lastStatusAtUtc = boundaryReference.ToString("O")
        };
        var boundaryPass =
            server.DeviceRegistry.GetHealth(
                boundaryDevice,
                boundaryReference.AddSeconds(3d)) ==
                ERTCDeviceConnectionHealth.Online &&
            server.DeviceRegistry.GetHealth(
                boundaryDevice,
                boundaryReference.AddSeconds(3.001d)) ==
                ERTCDeviceConnectionHealth.Delayed &&
            server.DeviceRegistry.GetHealth(
                boundaryDevice,
                boundaryReference.AddSeconds(10d)) ==
                ERTCDeviceConnectionHealth.Delayed &&
            server.DeviceRegistry.GetHealth(
                boundaryDevice,
                boundaryReference.AddSeconds(10.001d)) ==
                ERTCDeviceConnectionHealth.NoResponse;
        var connectionAlertPass =
            onlineStateSet &&
            noResponseStateSet &&
            delayedStateSet &&
            disconnectedStateSet &&
            boundaryPass &&
            adminMain.IsDeviceStatusPanelVisible &&
            server.DeviceRegistry.GetHealth(naturalDevice) ==
                ERTCDeviceConnectionHealth.Online &&
            server.DeviceRegistry.GetHealth(noResponseDevice) ==
                ERTCDeviceConnectionHealth.NoResponse &&
            server.DeviceRegistry.GetHealth(delayedDevice) ==
                ERTCDeviceConnectionHealth.Delayed &&
            server.DeviceRegistry.GetHealth(offlineDevice) ==
                ERTCDeviceConnectionHealth.Disconnected &&
            naturalConnectionLabel?.text.Contains("정상") == true &&
            administratorConnectionLabel?.text.Contains("무응답") == true &&
            deviceSummary?.text.Contains("경고") == true &&
            adminMain.GetVisualElement(
                "device_status_QST-EDITOR-DELAYED") != null &&
            adminMain.GetVisualElement(
                "device_status_QST-EDITOR-OFFLINE") != null;
        var registryManagementPass =
            userRenamed &&
            temporaryAssigned &&
            userDeleted &&
            assignmentClearedOnUserDelete &&
            offlineDeviceDeleted &&
            managedUserControlsVisible &&
            offlineDeviceUpdated &&
            connectedDeleteBlocked &&
            offlineDevice?.alias == "Quest-Offline-Edited" &&
            offlineDevice?.assignedUserId == naturalManagedUser.userId &&
            adminMain.GetVisualElement(
                "offline_device_save_QST-EDITOR-OFFLINE") != null &&
            adminMain.GetVisualElement(
                "offline_device_delete_QST-EDITOR-OFFLINE") != null;
        var offlineUserDropdown =
            adminMain.GetVisualElement(
                "offline_device_user_QST-EDITOR-OFFLINE") as DropdownField;
        var distinctOfflineUserChoices =
            offlineUserDropdown != null &&
            offlineUserDropdown.choices.Count ==
                offlineUserDropdown.choices.Distinct().Count() &&
            offlineUserDropdown.choices
                .Where(choice => choice != "미배정")
                .All(choice => choice.Contains("(") && choice.Contains(")"));
        var clientReconnectPolicyPass =
            reconnectTimerFired &&
            reconnectTimerElapsed >= 2.9f &&
            activeRecoveryPath &&
            reloadRecoveryPath &&
            recoverySnapshotApplied;
        reconnectTimer.Dispose();

        var pass =
            newRecords.Length == 2 &&
            readinessBlocked &&
            readinessUiPass &&
            readinessStartPassed &&
            reconnectCaptured &&
            disconnectedBeforeReconnect &&
            reconnectRestored &&
            onlineAfterReconnect &&
            fixedIdentityPersists &&
            naturalAliasSaved &&
            administratorAliasSaved &&
            naturalSelection &&
            administratorSelection &&
            duplicateSelectionRejected &&
            unknownSelectionRejected &&
            lockedSelectionRejected &&
            naturalUserAssigned &&
            administratorUserAssigned &&
            naturalAssignedToRoom &&
            naturalMovedBetweenRooms &&
            naturalMovedToLobby &&
            naturalReturnedToRoom &&
            administratorAssignedToRoom &&
            administratorMoveProtocol &&
            userAssignmentPersists &&
            aliasRegistryPersists &&
            participantIdsDistinct &&
            waitedForFinalStatus &&
            duplicateRejected &&
            naturalRecord != null &&
            naturalRecord.fixedDeviceId == "QST-EDITOR-001" &&
            naturalRecord.deviceAlias == "Quest-01" &&
            naturalRecord.managedUserId == naturalManagedUser.userId &&
            naturalRecord.userName == "Patient Natural" &&
            naturalRecord.reportedUserName == "Patient Natural" &&
            naturalRecord.endReason == ETrainingEndReason.Natural &&
            naturalRecord.activeElapsedSeconds == 42.5f &&
            naturalRecord.score == 80 &&
            naturalRecord.currentTrainingCount == 8 &&
            administratorRecord != null &&
            administratorRecord.fixedDeviceId == "QST-EDITOR-002" &&
            administratorRecord.deviceAlias == "Quest-02" &&
            administratorRecord.managedUserId ==
                administratorManagedUser.userId &&
            administratorRecord.userName == "Patient Administrator" &&
            administratorRecord.reportedUserName ==
                "Patient Administrator" &&
            administratorRecord.endReason == ETrainingEndReason.Administrator &&
            administratorRecord.activeElapsedSeconds == 47.75f &&
            administratorRecord.score == 90 &&
            administratorRecord.currentTrainingCount == 9 &&
            room.State == ETrainingState.Wait &&
            naturalPeer.Room == null &&
            administratorPeer.Room == null &&
            exportButton != null &&
            exportButton.enabledSelf &&
            resultLabel != null &&
            File.Exists(export.CsvPath) &&
            File.Exists(export.JsonPath) &&
            File.Exists(latestJsonPath) &&
            restoredCount == server.TrainingResults.Count &&
            ContainsExpectedResults(csv) &&
            ContainsExpectedResults(json) &&
            historyPass &&
            connectionAlertPass &&
            registryManagementPass &&
            distinctOfflineUserChoices &&
            clientReconnectPolicyPass;

        if (!pass)
        {
            Debug.LogError(
                $"[RTC-RESULTS-EDITOR] FAIL new={newRecords.Length} " +
                $"fixedId={fixedIdentityPersists} aliasSaved=" +
                $"{naturalAliasSaved}/{administratorAliasSaved} " +
                $"userAssigned={naturalUserAssigned}/" +
                $"{administratorUserAssigned} " +
                $"userReload={userAssignmentPersists}:{restoredUserCount} " +
                $"aliasReload={aliasRegistryPersists}:{restoredDeviceCount} " +
                $"idsDistinct={participantIdsDistinct} waited={waitedForFinalStatus} " +
                $"dedup={duplicateRejected} natural={Format(naturalRecord)} " +
                $"administrator={Format(administratorRecord)} room={room.State} " +
                $"button={exportButton?.enabledSelf} label={resultLabel?.text} " +
                $"restored={restoredCount}/{server.TrainingResults.Count} " +
                $"history={historyPass} filtered={adminMain.HistoryFilteredCount} " +
                $"detail={resultDetail?.text} connectionAlert=" +
                $"{connectionAlertPass} summary={deviceSummary?.text} " +
                $"naturalConnection={naturalConnectionLabel?.text} " +
                $"administratorConnection={administratorConnectionLabel?.text} " +
                $"readiness={readinessBlocked}/{readinessUiPass}/" +
                $"{readinessStartPassed}:{readinessLabel?.text} " +
                $"registryManagement={registryManagementPass} " +
                $"distinctOfflineUsers={distinctOfflineUserChoices} " +
                $"clientReconnectPolicy={clientReconnectPolicyPass}:" +
                $"{reconnectTimerFired}/{reconnectTimerElapsed:0.000}/" +
                $"{activeRecoveryPath}/{reloadRecoveryPath}/" +
                $"{recoverySnapshotApplied}");
            yield break;
        }

        var clearButton =
            adminMain.GetVisualElement("button_clear_results") as Button;
        adminMain.ShowTrainingResultHistory();
        var firstClearRequest = adminMain.RequestTrainingResultsClear();
        var clearConfirmationArmed =
            !firstClearRequest &&
            adminMain.IsResultClearConfirmationArmed &&
            clearButton != null &&
            clearButton.text == "다시 눌러 전체 삭제";
        yield return null;
        ScreenCapture.CaptureScreenshot(
            "Logs/RTCResults/Editor/AdminResultClearConfirmation.png");
        yield return new WaitForSecondsRealtime(1f);
        var secondClearRequest = adminMain.RequestTrainingResultsClear();
        var remainingResultFiles = Directory.Exists(outputDirectory)
            ? Directory.GetFiles(
                outputDirectory,
                "training-results-*.*",
                SearchOption.TopDirectoryOnly)
            : System.Array.Empty<string>();
        var clearedStore = new TrainingResultStore();
        clearedStore.SetOutputDirectoryOverride(outputDirectory);
        var clearPass =
            clearConfirmationArmed &&
            secondClearRequest &&
            !adminMain.IsResultClearConfirmationArmed &&
            server.TrainingResults.Count == 0 &&
            adminMain.HistoryFilteredCount == 0 &&
            adminMain.SelectedHistoryResult == null &&
            resultLabel.text == "결과 0건" &&
            clearButton != null &&
            !clearButton.enabledSelf &&
            clearButton.text == "결과 전체 초기화" &&
            remainingResultFiles.Length == 0 &&
            clearedStore.LoadLatest() == 0;

        if (!clearPass)
        {
            Debug.LogError(
                "[RTC-RESULT-CLEAR-EDITOR] FAIL " +
                $"armed={clearConfirmationArmed} " +
                $"cleared={secondClearRequest} " +
                $"records={server.TrainingResults.Count} " +
                $"history={adminMain.HistoryFilteredCount} " +
                $"label={resultLabel?.text} " +
                $"button={clearButton?.text}:{clearButton?.enabledSelf} " +
                $"files={remainingResultFiles.Length}");
            yield break;
        }

        Debug.Log(
            $"[RTC-CLIENT-RECONNECT-EDITOR] PASS timer=True " +
            $"elapsed={reconnectTimerElapsed:0.000} activePath=True " +
            $"reloadPath=True snapshotApply=True");
        Debug.Log(
            "[RTC-RECONNECT-EDITOR] PASS captured=True disconnected=True " +
            "sameDeviceRestored=True roomReattached=True sessionPreserved=True " +
            "telemetryPreserved=True recoveryPacket=True onlineAfterStatus=True " +
            "screenshot=Logs/RTCReconnect/Editor/AdminReconnectRecovery.png");
        Debug.Log(
            "[RTC-REGISTRY-MANAGEMENT-EDITOR] PASS userRename=True " +
            "userDelete=True assignmentCleared=True offlineEdit=True " +
            "offlineDelete=True connectedDeleteBlocked=True " +
            "distinctUserChoices=True " +
            "screenshots=Logs/RTCUsers/Editor/AdminUserRegistryEditing.png," +
            "Logs/RTCDevices/Editor/AdminDeviceStatus.png");
        Debug.Log(
            "[RTC-READINESS-EDITOR] PASS blockedBeforeReady=True " +
            "ready=2/2 startEnabled=True bulkStart=True " +
            "screenshot=Logs/RTCReadiness/Editor/AdminReadiness.png");
        Debug.Log(
            $"[RTC-RESULTS-EDITOR] PASS lifecycle=True sameNameDistinct=True " +
            $"finalTelemetry=True natural={Format(naturalRecord)} " +
            $"administrator={Format(administratorRecord)} reload={restoredCount} " +
            $"csv={export.CsvPath} json={export.JsonPath}");
        Debug.Log(
            $"[RTC-RESULT-HISTORY-EDITOR] PASS visible=True dateFilter=True " +
            $"userDeviceFilter=True trainingFilter=True detail=True " +
            $"selectedCsv={selectedCsvPath} filteredCsv={filteredCsvPath}");
        Debug.Log(
            "[RTC-RESULT-CLEAR-EDITOR] PASS confirmation=True " +
            "records=0 history=0 files=0 reload=0 " +
            "screenshot=Logs/RTCResults/Editor/" +
            "AdminResultClearConfirmation.png");
        Debug.Log(
            $"[RTC-DEVICE-IDENTITY-EDITOR] PASS fixedIdPersistent=True " +
            $"ids=QST-EDITOR-001,QST-EDITOR-002 aliases=Quest-01,Quest-02 " +
            $"registryReload={restoredDeviceCount}");
        Debug.Log(
            $"[RTC-USER-ASSIGNMENT-EDITOR] PASS users=" +
            $"{naturalManagedUser.userId},{administratorManagedUser.userId} " +
            $"assignments=QST-EDITOR-001:Patient Natural," +
            $"QST-EDITOR-002:Patient Administrator " +
            $"userReload={restoredUserCount} deviceReload={restoredDeviceCount}");
        Debug.Log(
            "[RTC-SHARED-USER-EDITOR] PASS listFromRegistry=True " +
            "selectionLocked=True duplicateRejected=True " +
            "unknownRejected=True reconnectSameUser=True " +
            "adminRoomAssign=True roomMove=True lobbyMove=True " +
            "resultSnapshot=True " +
            "screenshot=Logs/RTCReadiness/Editor/AdminReadiness.png");
        Debug.Log(
            "[RTC-CONNECTION-ALERT-EDITOR] PASS online=1 delayed=1 " +
            "noResponse=1 disconnected=1 boundaries=" +
            "3.000:Online,3.001:Delayed,10.000:Delayed," +
            "10.001:NoResponse cardHealth=True retainedLastState=True " +
            "screenshot=Logs/RTCDevices/Editor/AdminDeviceStatus.png");
    }

    private static RTCTrainingResultsTestPeer CreatePeer(string userName)
    {
        var peer = new GameObject($"Result Test Peer {userName}")
            .AddComponent<RTCTrainingResultsTestPeer>();
        peer.Init();
        peer.SetEditorTestIdentity(userName);
        return peer;
    }

    private static bool ContainsExpectedResults(string content)
    {
        return content.Contains("Patient Natural") &&
               content.Contains("Patient Administrator") &&
               content.Contains("Quest-Mock-Natural") &&
               content.Contains("Quest-Mock-Administrator") &&
               content.Contains("Natural") &&
               content.Contains("Administrator") &&
               content.Contains("42.5") &&
               content.Contains("47.75");
    }

    private static string Format(TrainingResultRecord record)
    {
        return record == null
            ? "missing"
            : $"{record.endReason}:{record.activeElapsedSeconds:0.##}:" +
              $"{record.score}:{record.currentTrainingCount}/" +
              $"{record.totalTrainingCount}";
    }
}
#endif

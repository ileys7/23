using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class UI_ClientUserInfo : UIBase
{
    // Preserve serialized references and the existing VR Canvas/input infrastructure.
    public TMP_InputField inputName;
    public TMP_InputField inputAge;
    public UnityEngine.UI.Button buttonMale;
    public UnityEngine.UI.Button buttonFemale;
    public UnityEngine.UI.Button buttonStart;
    public UnityEngine.UI.Button buttonClose;
    public UnityEngine.UI.Button buttonSetting;
    private RectTransform _view;
    private RectTransform _userContent;
    private TMP_Text _status;
    private TMP_Text _selectedLabel;
    private UnityEngine.UI.Button _confirm;
    private readonly List<UnityEngine.UI.Button> _cards = new List<UnityEngine.UI.Button>();
    private RTCClient _client;
    private string _selectedId;
    private string _selectedName;
    private bool _pending;
    private float _pendingSince;
    private bool _wasConnected;
    private Coroutine _lockedUserRedirect;

    public override void OnInit() { EnsureView(); }
    protected override void OnOpen()
    {
        EnsureView();
        ScheduleLockedUserRedirect();
    }
    private void OnEnable()
    {
        EnsureView();
        Unsubscribe();
        _client = RTCClient.Instance;
        _pending = false;
        _selectedId = null;
        _selectedName = null;
        if (_client == null) return;
        _client.onManagedUserListReceived += RenderUsers;
        _client.onManagedUserSelectionCompleted += SelectionCompleted;
        _wasConnected = _client.IsConnected;
        RenderUsers(_client.SelectableUsers);
        ScheduleLockedUserRedirect();
    }

    private void Start()
    {
        if (_client != null && !_client.IsConnected && !string.IsNullOrWhiteSpace(_client.GetServerIP()))
            _client.StartClient();
    }

    public void ShowConnecting()
    {
        _status.text = "서버에 연결하고 있습니다.";
    }

    private void OnDisable()
    {
        if (_lockedUserRedirect != null)
            StopCoroutine(_lockedUserRedirect);
        _lockedUserRedirect = null;
        Unsubscribe();
    }

    private void ScheduleLockedUserRedirect()
    {
        if (!isActiveAndEnabled || _lockedUserRedirect != null ||
            _client == null || !_client.UserSelectionLocked || _client.HasRecoverableTraining)
            return;
        _lockedUserRedirect = StartCoroutine(RestoreLockedUserScreen());
    }

    private System.Collections.IEnumerator RestoreLockedUserScreen()
    {
        // UIBase.Open calls OnOpen/OnEnable inside OpenOneUI's loop. Wait until that
        // loop finishes so it cannot close the lobby opened by this recovery redirect.
        yield return null;
        _lockedUserRedirect = null;
        if (isActiveAndEnabled && _client != null &&
            _client.UserSelectionLocked && !_client.HasRecoverableTraining)
            UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
    }
    private void Unsubscribe()
    {
        if (_client == null) return;
        _client.onManagedUserListReceived -= RenderUsers;
        _client.onManagedUserSelectionCompleted -= SelectionCompleted;
        _client = null;
    }
    private void Update()
    {
        if (_client == null) return;
        bool connected = _client.IsConnected;
        if (!connected && _wasConnected)
        {
            _pending = false;
            _selectedId = null;
            _selectedName = null;
            RenderUsers(_client.SelectableUsers);
            _status.text = "연결이 끊겼습니다. 연결 상태를 확인해 주세요.";
        }
        _wasConnected = connected;
        if (_pending && Time.unscaledTime - _pendingSince > 10f)
        {
            _pending = false;
            _status.text = "서버 응답이 늦어지고 있습니다. 연결 확인 후 다시 시도해 주세요.";
            SetControls();
        }
        _confirm.interactable = connected && !_pending && !string.IsNullOrEmpty(_selectedId) && !_client.UserSelectionLocked;
    }

    private void EnsureView()
    {
        if (_view != null) return;
        var font = inputName != null && inputName.textComponent != null ? inputName.textComponent.font : TMP_Settings.defaultFontAsset;
        _view = ClientUIStyle.BuildRoot(transform, font, "01  사용자 선택");
        var card = ClientUIStyle.Panel(_view, "UserSelectionCard", 0, -15, 1080, 480, Color.white).transform;
        ClientUIStyle.Text(card, font, "누가 훈련에 참여하나요?", 35, ClientUIStyle.Ink, 0, 186, 970, 60);
        ClientUIStyle.Text(card, font, "이름을 선택한 뒤 참여 버튼을 눌러 주세요.", 20, ClientUIStyle.Muted, 0, 137, 970, 38);
        _status = ClientUIStyle.Text(card, font, "서버에서 사용자 명단을 불러오는 중입니다.", 19, ClientUIStyle.Muted, 0, -202, 970, 45);
        var scrollRoot = ClientUIStyle.Rect("ManagedUserScroll", card, -205, -12, 555, 225);
        var scroll = scrollRoot.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
        var viewport = ClientUIStyle.Panel(scrollRoot, "Viewport", 0, 0, 555, 225, ClientUIStyle.Background).rectTransform;
        viewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
        viewport.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        _userContent = ClientUIStyle.Rect("Content", viewport, 0, 0, 535, 225);
        _userContent.anchorMin = new Vector2(0, 1);
        _userContent.anchorMax = Vector2.one;
        _userContent.pivot = new Vector2(.5f, 1);
        _userContent.anchoredPosition = Vector2.zero;
        _userContent.sizeDelta = new Vector2(-20, 0);
        var layout = _userContent.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.spacing = 10;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        _userContent.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>().verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = viewport;
        scroll.content = _userContent;
        scroll.horizontal = false;
        scroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
        var selection = ClientUIStyle.Panel(card, "SelectionSummary", 285, -12, 360, 225, ClientUIStyle.PaleBlue).transform;
        ClientUIStyle.Text(selection, font, "참여할 사용자", 18, ClientUIStyle.Blue, 0, 73, 320, 35);
        _selectedLabel = ClientUIStyle.Text(selection, font, "이름을 선택해 주세요", 28, ClientUIStyle.Ink, 0, 20, 320, 65);
        _confirm = ClientUIStyle.Button(selection, font, "ConfirmUser", "이름 선택 후 참여", 0, -65, 320, 62, true);
        _confirm.onClick.AddListener(ConfirmSelection);
        _confirm.interactable = false;
        var settings = ClientUIStyle.Button(_view, font, "ServerSettings", "서버 설정", -445, -310, 190, 56);
        settings.GetComponent<UnityEngine.UI.Image>().color = Color.white;
        settings.onClick.AddListener(() => UIManagerVR.Instance.OpenOneUI<UI_ClientSetting>());
        var retry = ClientUIStyle.Button(_view, font, "RetryConnection", "연결 재시도", -225, -310, 210, 56);
        retry.GetComponent<UnityEngine.UI.Image>().color = Color.white;
        retry.onClick.AddListener(() => { if (_client != null) _client.StartClient(); });
        var close = ClientUIStyle.Button(_view, font, "QuitClient", "앱 종료", 455, -310, 170, 56);
        close.GetComponent<UnityEngine.UI.Image>().color = Color.white;
        close.onClick.AddListener(Application.Quit);
    }
    private void RenderUsers(IReadOnlyList<RTCManagedUserEntry> users)
    {
        EnsureView();
        foreach (var card in _cards)
            if (card != null) { card.gameObject.SetActive(false); Destroy(card.gameObject); }
        _cards.Clear();
        if (users == null || users.All(user => user.userId != _selectedId))
        { _selectedId = null; _selectedName = null; }
        if (users != null)
        {
            foreach (var user in users)
            {
                var entry = user;
                bool duplicate = users.Count(other => other.displayName == entry.displayName) > 1;
                string suffix = duplicate ? $" ({ShortId(entry.userId)})" : string.Empty;
                var button = ClientUIStyle.Button(_userContent, _selectedLabel.font, $"User_{entry.userId}", entry.displayName + suffix, 0, 0, 500, 70);
                button.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().preferredHeight = 70;
                button.onClick.AddListener(() =>
                {
                    if (_pending || _client == null || _client.UserSelectionLocked) return;
                    _selectedId = entry.userId;
                    _selectedName = entry.displayName;
                    _status.text = "참여하면 이번 접속 동안 사용자 이름이 고정됩니다.";
                    SetControls();
                });
                _cards.Add(button);
            }
        }
        _status.text = users == null || users.Count == 0
            ? "선택 가능한 사용자가 없습니다. 관리자 PC에서 사용자를 추가해 주세요."
            : "이름을 선택한 뒤 참여해 주세요. 결과는 선택한 이름으로 기록됩니다.";
        SetControls();
    }
    private void SetControls()
    {
        foreach (var card in _cards)
        {
            bool selected = card.gameObject.name == $"User_{_selectedId}";
            card.GetComponent<UnityEngine.UI.Image>().color = selected ? ClientUIStyle.PaleBlue : ClientUIStyle.Background;
            card.GetComponentInChildren<TMP_Text>().color = selected ? ClientUIStyle.Blue : ClientUIStyle.Ink;
            card.interactable = !_pending;
        }
        _selectedLabel.text = _selectedName ?? "이름을 선택해 주세요";
        ClientUIStyle.Label(_confirm, _pending ? "확인 중…" : string.IsNullOrEmpty(_selectedId) ? "이름 선택 후 참여" : $"{_selectedName} 님으로 참여");
        _confirm.interactable = _client != null && _client.IsConnected && !_pending && !string.IsNullOrEmpty(_selectedId) && !_client.UserSelectionLocked;
    }
    private void ConfirmSelection()
    {
        if (_pending || _client == null || string.IsNullOrEmpty(_selectedId)) return;
        _pending = _client.SelectManagedUser(_selectedId);
        _pendingSince = Time.unscaledTime;
        _status.text = _pending ? "서버에서 사용자 선택을 확인하는 중입니다…" : "사용자를 선택할 수 없습니다. 연결 상태와 명단을 확인해 주세요.";
        SetControls();
    }
    private void SelectionCompleted(EManagedUserSelectionResult result, string displayName)
    {
        _pending = false;
        if (result == EManagedUserSelectionResult.Success)
        {
            _status.text = $"{displayName} 님으로 참여했습니다.";
            if (_client != null && !_client.HasRecoverableTraining)
                UIManagerVR.Instance.OpenOneUI<UI_ClientLobby>();
            return;
        }
        _status.text = result == EManagedUserSelectionResult.AlreadyActive
            ? "다른 기기에서 사용 중인 이름입니다. 다른 이름을 선택해 주세요."
            : result == EManagedUserSelectionResult.Locked
                ? "이미 사용자가 고정된 접속입니다. 관리자에게 문의해 주세요."
                : "사용자 명단이 변경되었습니다. 이름을 다시 선택해 주세요.";
        SetControls();
    }
    private static string ShortId(string id) => string.IsNullOrEmpty(id) || id.Length <= 8 ? id : id.Substring(id.Length - 8);
}

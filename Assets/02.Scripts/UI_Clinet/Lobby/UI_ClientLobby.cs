using TMPro;
using UnityEngine;

public class UI_ClientLobby : UIBase
{
    // Serialized legacy controls stay intact; room assignment belongs to the administrator.
    public GameObject content;
    public UnityEngine.UI.Button buttonClose;
    public WidgetRoomItem roomItemPrefab;
    private RectTransform _view;
    private TMP_Text _name;
    private TMP_Text _state;
    private TMP_Text _message;
    private TMP_Text _details;
    private bool _showDetails;

    public override void OnInit() { EnsureView(); }
    protected override void OnOpen() { EnsureView(); Refresh(); }
    private void OnEnable() { EnsureView(); Refresh(); }
    private void Update() { Refresh(); }

    private void EnsureView()
    {
        if (_view != null) return;
        var source = GetComponentInChildren<TMP_Text>(true);
        var font = source != null ? source.font : TMP_Settings.defaultFontAsset;
        _view = ClientUIStyle.BuildRoot(transform, font, "02  방 배정 대기");
        var card = ClientUIStyle.Panel(_view, "AssignmentWaitingCard", 0, -15, 1080, 480, Color.white).transform;
        ClientUIStyle.Text(card, font, "훈련에 참여할 준비가 되었습니다", 23, ClientUIStyle.Muted, 0, 180, 960, 44);
        _name = ClientUIStyle.Text(card, font, "", 48, ClientUIStyle.Ink, 0, 107, 970, 85);
        var badge = ClientUIStyle.Panel(card, "WaitingStatus", 0, 21, 240, 48, new Color32(255, 247, 237, 255)).transform;
        _state = ClientUIStyle.Text(badge, font, "방 배정 대기", 20, ClientUIStyle.Amber, 0, 0, 220, 40);
        _message = ClientUIStyle.Text(card, font, "", 27, ClientUIStyle.Ink, 0, -65, 970, 90);
        ClientUIStyle.Text(card, font, "관리자가 방을 배정하면 훈련 화면으로 자동 이동합니다.", 20, ClientUIStyle.Muted, 0, -153, 970, 52);
        _details = ClientUIStyle.Text(_view, font, "", 15, ClientUIStyle.Muted, 0, -289, 730, 68);
        var diagnostic = ClientUIStyle.Button(_view, font, "ConnectionDetails", "연결 정보", -455, -310, 170, 56);
        diagnostic.GetComponent<UnityEngine.UI.Image>().color = Color.white;
        diagnostic.onClick.AddListener(() => { _showDetails = !_showDetails; Refresh(); });
        var close = ClientUIStyle.Button(_view, font, "QuitClient", "앱 종료", 455, -310, 170, 56);
        close.GetComponent<UnityEngine.UI.Image>().color = Color.white;
        close.onClick.AddListener(Application.Quit);
    }

    private void Refresh()
    {
        if (_view == null) return;
        var client = RTCClient.Instance;
        if (client == null) return;
        _name.text = string.IsNullOrWhiteSpace(client.UserName) ? "사용자 확인 중" : $"{client.UserName} 님";
        _state.text = client.HasAdminRoomAssignment ? "훈련 화면 준비 중" : "방 배정 대기";
        _message.text = !client.IsConnected
            ? "서버와의 연결을 확인하고 있습니다.\n관리자에게 연결 상태를 확인해 주세요."
            : client.HasAdminRoomAssignment
                ? $"{client.AssignedRoomName}\n훈련 화면으로 이동하고 있습니다."
                : "관리자가 훈련을 배정하고 있습니다.\n잠시만 기다려 주세요.";
        _details.text = _showDetails ? $"서버 {client.GetServerIP()}\n장치 {client.FixedDeviceId}" : "";
    }
}

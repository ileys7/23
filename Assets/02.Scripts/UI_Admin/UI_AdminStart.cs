using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class UI_AdminStart : UIScreenBase
{
    private Button _button_start;
    private DropdownField _dropdown_mic;

    public override bool IsModal => true;

    protected override void OnInitElements()
    {
        _button_start = Root.Q<Button>("button_start");
        _dropdown_mic = Root.Q<DropdownField>("dropdown_mic");

        _button_start.clicked += () =>
        {
            RTCServer.Instance.SetMic(_dropdown_mic.value);
            RTCServer.Instance.StartAdmin();
            UIManager.Instance.GetUI<UI_AdminMain>().ShowScreen();
            HideScreen();
        };
        _dropdown_mic.choices = Microphone.devices.ToList();
    }
}

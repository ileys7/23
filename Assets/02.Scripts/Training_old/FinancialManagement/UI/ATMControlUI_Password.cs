using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ATMControlUI_Password : ATMControlUIPage
{
    public VRButton[] button_nums;
    public VRButton button_back;
    public VRButton button_clear;
    public Text text_password;

    public AudioClip audio_Password;

    private string _password;

    public string Password => text_password.text;
    public System.Action<string> EventInputPassword;

    private void Start()
    {
        for (int i = 0; i < button_nums.Length; i++)
        {
            int num = i;
            
            button_nums[num].onDown.AddListener(() => 
            {
                if (_password.Length >= 4)
                    return;

                _password += num.ToString();

                if (_password.Length >= 4)
                {
                    EventInputPassword?.Invoke(_password);
                }

                UpdateText();
            });
        }

        button_back.onDown.AddListener(() =>
        {
            if (text_password.text.Length == 0)
                return;

            _password = _password.Remove(_password.Length - 1);
            UpdateText();
        });

        button_clear.onDown.AddListener(() =>
        {
            _password = string.Empty;
            UpdateText();
        });
    }

    public void OnEnable()
    {
        _password = string.Empty;
        UpdateText();
    }

    public override void Enter()
    {
        AudioSource.PlayClipAtPoint(audio_Password, ParentUI.transform.position);
    }

    public void ResetPassword()
    {
        _password = string.Empty;
        UpdateText();
    }

    private void UpdateText()
    {
        text_password.text = "";
        for (int i = 0; i < _password.Length; i++)
        {
            text_password.text += "*";
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

public class UiSettingsHandler : MonoBehaviour
{
    public Toggle sandboxToggle;
    void Start()
    {
       sandboxToggle.isOn = UserSettings.GameSettings.sandboxMode;
    }    
    public void SetSandboxMode(bool value)
    {
        UserSettings.GameSettings.sandboxMode = value;
    }
}

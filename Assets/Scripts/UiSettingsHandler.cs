using UnityEngine;
using UnityEngine.UI;

public class UiSettingsHandler : MonoBehaviour
{
    public Toggle sandboxToggle;
    void Start()
    {
       sandboxToggle.isOn = PlayerSettings.GameSettings.sandboxMode;
    }    
    public void SetSandboxMode(bool value)
    {
        PlayerSettings.GameSettings.sandboxMode = value;
    }
}

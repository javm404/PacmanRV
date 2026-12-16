using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiSettingsHandler : MonoBehaviour
{
    public Toggle sandboxToggle;
    public TMP_Dropdown screenModeDropdown;
    public TMP_Dropdown pixelSizeDropdown;
    public RenderTexture pixelTexture;
    public Camera pixelCamera;
    public static int currentPixelOpt = 0;

    void Start()
    {
        sandboxToggle.isOn = UserSettings.GameSettings.sandboxMode;
        screenModeDropdown.value = PlayerPrefs.GetInt("Fullscreen", 0);

        pixelSizeDropdown.value = PlayerPrefs.GetInt("PixelOpt", 2);
        pixelSizeDropdown.RefreshShownValue();
        SetPixelSize(pixelSizeDropdown.value);
    }

    public void SetSandboxMode(bool value)
    {
        UserSettings.GameSettings.sandboxMode = value;
    }

    public void SetScreenMode(int index)
    {
        bool fullscreen = (index == 0); // 0 = Windowed, 1 = Fullscreen

        FullScreenMode mode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Resolution current = Screen.currentResolution;

        if (fullscreen)
        {
            Screen.SetResolution(current.width, current.height, mode);
        }
        else
        {
            int w = PlayerPrefs.GetInt("ResWidth", 1280);
            int h = PlayerPrefs.GetInt("ResHeight", 720);
            Screen.SetResolution(w, h, mode);
        }

        PlayerPrefs.SetInt("Fullscreen", index);
        PlayerPrefs.Save();
    }

    public void SetPixelSize(int opt)
    {
        int w = 512, h = 288;
        if (opt == 0) { w = 256; h = 144; }
        if (opt == 1) { w = 320; h = 180; }
        if (opt == 2) { w = 512; h = 288; }
        if (opt == 3) { w = 960; h = 540; }

        pixelCamera.targetTexture = null;
        pixelTexture.Release();
        pixelTexture.width = w;
        pixelTexture.height = h;
        pixelCamera.targetTexture = pixelTexture;
        
        PlayerPrefs.SetInt("PixelOpt", opt);
        PlayerPrefs.Save();
    }

}

using UnityEngine;
using UnityEngine.UI;

public class SliderSelfAssign : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string id;
    
    // register myself into the AudioManager
    void OnEnable()
    {
        if(AudioManager.instance != null)
            AudioManager.instance.RegisterVolumeSlider(GetComponent<Slider>(), id);
    }

    void OnDisable()
    {
        if(AudioManager.instance != null)
            AudioManager.instance.UnregisterVolumeSlider(id);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

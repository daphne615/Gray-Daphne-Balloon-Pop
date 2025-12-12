using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [Header("UI")]
    public Slider VolumeSlider;

    [Header("Value")]
    public static float currentVolume;
    

    void Start()
    {
        // Initialize slider and hook the event
        if (VolumeSlider != null)
        {
            currentVolume = VolumeSlider.value;
            VolumeSlider.onValueChanged.AddListener(OnSliderChanged);
        }
    }

    void OnSliderChanged(float value)
    {
        currentVolume = value;
        // Optional: do something with the value
        Debug.Log("Float updated to: " + currentVolume);
    }
}

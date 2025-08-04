using UnityEngine.UI;
using UnityEngine;
using UnityEngine.Audio;

public class VolumeControl : MonoBehaviour
{
    public AudioMixer audioMixer, SFXMixer;
    public string parameterName = "Vol";
    public string SFXparameterName = "SFX";
    public Slider volumeSlider, SFXslider;

    private void Start()
    {
        // Initialize the slider value based on the current mixer volume
        float volume;
        if (audioMixer.GetFloat(parameterName, out volume))
        {
            volumeSlider.value = Mathf.InverseLerp(-80f, 10f, volume); // Map -80 to 0 dB to 0-1 range
        }

        volumeSlider.onValueChanged.AddListener(SetVolume);

        float SFX;
        if (SFXMixer.GetFloat(SFXparameterName, out SFX))
        {
            SFXslider.value = Mathf.InverseLerp(-80f, 10f, SFX); // Map -80 to 0 dB to 0-1 range
        }

        SFXslider.onValueChanged.AddListener(SetSFX);
    }

    public void SetVolume(float sliderValue)
    {
        // Map slider value back to dB scale (-80 to 0)
        float volume = Mathf.Lerp(-80f, 0f, sliderValue);
        audioMixer.SetFloat(parameterName, volume);
    }

    public void SetSFX(float sliderValue)
    {
        // Map slider value back to dB scale (-80 to 0)
        float volume = Mathf.Lerp(-80f, 0f, sliderValue);
        SFXMixer.SetFloat(SFXparameterName, volume);
    }
}

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject mainButtons;
    [SerializeField] Slider volumeSlider;

    [Header("Audio")]
    [SerializeField] AudioMixer mixer;

    void Start()
    {

        settingsPanel.SetActive(false);
        mainButtons.SetActive(true);

   
        float vol = PlayerPrefs.GetFloat("Volume", 0.75f);
        volumeSlider.value = vol;
        SetVolume(vol);
    }

    public void OpenSettings()
    {
        mainButtons.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainButtons.SetActive(true);
    }

    public void SetVolume(float value)
    {
      
        mixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }
}
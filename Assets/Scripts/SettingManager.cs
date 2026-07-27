using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;
    public GameObject settingsCanvas;
    public Dropdown skinDropdown;

    private void Start()
    {
        // Ambil nilai terakhir (kalau ada)
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        // Set default dropdown value
        if (skinDropdown != null)
        {
            skinDropdown.value = SkinManager.Instance.selectedSkinIndex;
            skinDropdown.onValueChanged.AddListener(OnSkinChanged);
        }
    }

    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat("MusicVolume", value);
        AudioListener.volume = value;
        if (BacksoundManager.Instance != null)
            BacksoundManager.Instance.SetVolume(value);
    }

    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
    }

    public void CloseSettings()
    {
        settingsCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        settingsCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnSkinChanged(int index)
    {
        SkinManager.Instance.SetSkin(index);
        PlayerPrefs.SetInt("SelectedSkin", index);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsCanvas.activeSelf)
                CloseSettings();
            else
                OpenSettings();
        }
    }
}

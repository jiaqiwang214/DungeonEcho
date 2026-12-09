using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class SettingsUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject pausePanel;

    [Header("Volume Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Volume Text")]
    [SerializeField] private TMP_Text musicValueText;
    [SerializeField] private TMP_Text sfxValueText;

    private GameObject previousPanel;

    private void Start()
    {
        settingsPanel.SetActive(false);

        RefreshVolumeUI();

        musicSlider.onValueChanged.AddListener(
            OnMusicVolumeChanged
        );

        sfxSlider.onValueChanged.AddListener(
            OnSFXVolumeChanged
        );
    }

    private void Update()
    {
        if (!settingsPanel.activeSelf)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseSettings();
        }
    }

    public void OpenFromMainMenu()
    {
        OpenSettings(mainMenuPanel);
    }

    public void OpenFromPauseMenu()
    {
        OpenSettings(pausePanel);
    }

    private void OpenSettings(GameObject sourcePanel)
    {
        AudioManager.Instance?.PlayButtonClick();

        previousPanel = sourcePanel;

        sourcePanel.SetActive(false);

        settingsPanel.SetActive(true);

        Time.timeScale = 0f;

        RefreshVolumeUI();
    }

    public void CloseSettings()
    {
        AudioManager.Instance?.PlayButtonClick();

        settingsPanel.SetActive(false);

        if (previousPanel != null)
        {
            previousPanel.SetActive(true);
        }

        // Keep the game paused while returning
        // to either the main menu or pause menu.
        Time.timeScale = 0f;
    }

    private void RefreshVolumeUI()
    {
        AudioManager audio = AudioManager.Instance;

        if (audio == null)
            return;

        musicSlider.SetValueWithoutNotify(
            audio.MusicVolume
        );

        sfxSlider.SetValueWithoutNotify(
            audio.SFXVolume
        );

        UpdateVolumeText();
    }

    private void OnMusicVolumeChanged(float value)
    {
        AudioManager.Instance?.SetMusicVolume(value);

        UpdateVolumeText();
    }

    private void OnSFXVolumeChanged(float value)
    {
        AudioManager.Instance?.SetSFXVolume(value);

        UpdateVolumeText();
    }

    private void UpdateVolumeText()
    {
        musicValueText.text =
            Mathf.RoundToInt(musicSlider.value * 100)
            + "%";

        sfxValueText.text =
            Mathf.RoundToInt(sfxSlider.value * 100)
            + "%";
    }

    public void ResetDefaults()
    {
        AudioManager audio = AudioManager.Instance;

        if (audio == null)
            return;

        audio.SetMusicVolume(0.3f);
        audio.SetSFXVolume(0.7f);

        RefreshVolumeUI();

        audio.PlayButtonClick();
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(
                OnMusicVolumeChanged
            );
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveListener(
                OnSFXVolumeChanged
            );
        }
    }
}

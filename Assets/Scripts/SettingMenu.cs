using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("Controls")]
    public Toggle audioToggle;
    public Slider sensitivitySlider;
    public TMP_Text sensitivityValueText; // optional; if not using TMP, use Text

    private void Start()
    {
        // Ensure correct initial state
        ShowMain();
    }

    private void OnEnable()
    {
        SyncUIFromSettings();
    }

    private void SyncUIFromSettings()
    {
        if (GameSettings.Instance == null) return;

        if (audioToggle != null)
            audioToggle.isOn = GameSettings.Instance.AudioOn;

        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = GameSettings.Instance.MouseSensitivity;
            UpdateSensText(sensitivitySlider.value);
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        SyncUIFromSettings();
    }

    public void BackToMain()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void OnAudioToggled(bool isOn)
    {
        if (GameSettings.Instance == null) return;
        GameSettings.Instance.AudioOn = isOn;
    }

    public void OnSensitivityChanged(float value)
    {
        if (GameSettings.Instance == null) return;
        GameSettings.Instance.MouseSensitivity = value;
        UpdateSensText(value);
    }

    private void UpdateSensText(float v)
    {
        if (sensitivityValueText != null)
            sensitivityValueText.text = v.ToString("0.00");
    }

    // Convenience aliases if you prefer "Show/Hide"
    private void ShowMain()    { mainMenuPanel.SetActive(true);  settingsPanel.SetActive(false); }
    private void ShowSettings(){ mainMenuPanel.SetActive(false); settingsPanel.SetActive(true);  }
}

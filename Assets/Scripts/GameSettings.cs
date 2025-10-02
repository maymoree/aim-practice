using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance { get; private set; }

    public const string KEY_AUDIO_ON = "audio_on";
    public const string KEY_SENS     = "mouse_sens";

    [SerializeField] private bool audioOn = true;
    [SerializeField] private float mouseSensitivity = 1.0f;

    public bool AudioOn
    {
        get => audioOn;
        set { audioOn = value; ApplyAudio(); Save(); }
    }

    public float MouseSensitivity
    {
        get => mouseSensitivity;
        set { mouseSensitivity = Mathf.Max(0.01f, value); Save(); }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
        ApplyAudio();
    }

    private void Load()
    {
        audioOn = PlayerPrefs.GetInt(KEY_AUDIO_ON, 1) == 1;
        mouseSensitivity = PlayerPrefs.GetFloat(KEY_SENS, 1.0f);
        if (mouseSensitivity <= 0f) mouseSensitivity = 1.0f;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(KEY_AUDIO_ON, audioOn ? 1 : 0);
        PlayerPrefs.SetFloat(KEY_SENS, mouseSensitivity);
        PlayerPrefs.Save();
    }

    private void ApplyAudio()
    {
        // Simple global toggle. If you use an AudioMixer, swap this to set an exposed param instead.
        AudioListener.pause = !audioOn;
        // Alternatively: AudioListener.volume = audioOn ? 1f : 0f;
    }
}

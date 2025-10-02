using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    AudioSource source;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // keep across scenes

        source = GetComponent<AudioSource>();
    }

    public void PlayOneShot(AudioClip clip)
    {
        source.PlayOneShot(clip);
    }
}
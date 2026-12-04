using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    private AudioSource source;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("Duplicate AudioManager removed");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
    }

    private void Start() { if (Instance == this) PlayMusic(); }

    public void PlayMusic()
    {
        if (source.clip != null && !source.isPlaying)
        {
            source.Play();
            Debug.Log("AudioManager: music playing");
        }
    }
}

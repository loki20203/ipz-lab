using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip hitClip;
    private AudioSource source;
    private void Awake() => source = GetComponent<AudioSource>();
    private void OnEnable() => Player.OnHealthChanged += PlayHit;
    private void OnDisable() => Player.OnHealthChanged -= PlayHit;

    private void PlayHit(int hp)
    {
        if (hitClip != null) source.PlayOneShot(hitClip);
    }
}

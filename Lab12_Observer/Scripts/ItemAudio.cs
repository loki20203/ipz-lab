// ItemAudio.cs
using UnityEngine;
[RequireComponent(typeof(AudioSource))]
public class ItemAudio : MonoBehaviour
{
    [SerializeField] private AudioClip pickupClip;
    private AudioSource source;
    private void Awake() => source = GetComponent<AudioSource>();
    private void OnEnable() => ItemCollector.OnItemCollected += Play;
    private void OnDisable() => ItemCollector.OnItemCollected -= Play;
    private void Play(string item, int total)
    {
        if (pickupClip != null) source.PlayOneShot(pickupClip);
    }
}

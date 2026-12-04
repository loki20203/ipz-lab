using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    private void Start()
    {
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        Refresh();
    }
    private void Refresh()
    {
        volumeSlider.SetValueWithoutNotify(SettingsManager.Instance.Volume);
        qualityDropdown.SetValueWithoutNotify(SettingsManager.Instance.Quality);
    }
    public void SetVolume(float v) => SettingsManager.Instance.SetVolume(v);
    public void SetQuality(int q) => SettingsManager.Instance.SetQuality(q);
    public void Save() => SettingsManager.Instance.Save();
    public void Load() { SettingsManager.Instance.Load(); Refresh(); }
    public void PlayMusic() => AudioManager.Instance.PlayMusic();
}

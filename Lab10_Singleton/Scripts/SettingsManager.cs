using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }
    public float Volume { get; private set; }
    public int Quality { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.Log("Duplicate SettingsManager removed");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }
    public void SetVolume(float value)
    {
        Volume = Mathf.Clamp01(value);
        AudioListener.volume = Volume;
    }
    public void SetQuality(int value)
    {
        Quality = Mathf.Clamp(value, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(Quality);
    }
    public void Save()
    {
        PlayerPrefs.SetFloat("Volume", Volume);
        PlayerPrefs.SetInt("Quality", Quality);
        PlayerPrefs.Save();
        LogSettings("saved");
    }
    public void Load()
    {
        SetVolume(PlayerPrefs.GetFloat("Volume", 1f));
        SetQuality(PlayerPrefs.GetInt("Quality", QualitySettings.GetQualityLevel()));
        LogSettings("loaded");
    }
    private void LogSettings(string action)
    {
        Debug.Log($"Settings {action}: volume={Volume:F2}, " +
                  $"quality={QualitySettings.names[Quality]}");
    }
}

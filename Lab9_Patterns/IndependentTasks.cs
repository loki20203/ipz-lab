using System;
using System.Collections.Generic;

// Singleton для налаштування музики.
sealed class AudioManager
{
    public static AudioManager Instance { get; } = new AudioManager();
    private AudioManager() { }
    public int Volume { get; private set; } = 70;
    public void SetVolume(int value)
    {
        Volume = Math.Max(0, Math.Min(100, value));
    }
}

interface IAchievementSubscriber
{
    void OnUnlocked(string title);
}
class AchievementUI : IAchievementSubscriber
{
    public void OnUnlocked(string title) =>
        Console.WriteLine("UI achievement: " + title);
}
class AchievementLog : IAchievementSubscriber
{
    public void OnUnlocked(string title) =>
        Console.WriteLine("Log achievement: " + title);
}
class AchievementSystem
{
    private readonly List<IAchievementSubscriber> listeners =
        new List<IAchievementSubscriber>();
    private readonly HashSet<string> unlocked = new HashSet<string>();
    public void Subscribe(IAchievementSubscriber listener)
    {
        if (!listeners.Contains(listener)) listeners.Add(listener);
    }
    public void Unlock(string title)
    {
        if (!unlocked.Add(title)) return; // Не дублюємо досягнення.
        foreach (var listener in listeners.ToArray())
            listener.OnUnlocked(title);
    }
}
class IndependentTasks
{
    public static void Run()
    {
        var audio = AudioManager.Instance;
        Console.WriteLine("Music volume: " + audio.Volume + "%");
        Console.WriteLine("Same AudioManager: " +
            object.ReferenceEquals(audio, AudioManager.Instance));
        AudioManager.Instance.SetVolume(40);
        Console.WriteLine("Music volume: " + audio.Volume + "%");
        var achievements = new AchievementSystem();
        achievements.Subscribe(new AchievementUI());
        achievements.Subscribe(new AchievementLog());
        achievements.Unlock("First Victory");
    }
}

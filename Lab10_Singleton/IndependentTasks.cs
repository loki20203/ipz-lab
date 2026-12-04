using System;
using System.IO;
using System.Text.Json;
internal sealed class SettingsManager {
 public static SettingsManager Instance {get;}=new(); private SettingsManager(){}
 public float Volume {get;private set;}=1; public int Quality {get;private set;}=2;
 public void SetVolume(float value)=>Volume=Math.Clamp(value,0,1);
 public void SetQuality(int value)=>Quality=Math.Clamp(value,0,2);
 public void Save(string path)=>File.WriteAllText(path,JsonSerializer.Serialize(new SettingsData(Volume,Quality)));
 public void Load(string path){if(!File.Exists(path))return; var data=JsonSerializer.Deserialize<SettingsData>(File.ReadAllText(path)); if(data!=null){SetVolume(data.Volume);SetQuality(data.Quality);}}
 private record SettingsData(float Volume,int Quality);
}
internal static class IndependentTasks { public static void Run(){var s=SettingsManager.Instance; string path="settings.json"; s.SetVolume(.6f);s.SetQuality(2);s.Save(path);s.SetVolume(1);s.SetQuality(0);s.Load(path);Console.WriteLine(FormattableString.Invariant($"Settings loaded: Volume={s.Volume:0.0}, Quality={s.Quality}"));Console.WriteLine($"Same SettingsManager: {ReferenceEquals(s,SettingsManager.Instance)}");} }

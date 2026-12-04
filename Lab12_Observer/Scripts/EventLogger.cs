// EventLogger.cs
using UnityEngine;
public class EventLogger : MonoBehaviour
{
    private void OnEnable() => ItemCollector.OnItemCollected += Log;
    private void OnDisable() => ItemCollector.OnItemCollected -= Log;
    private void Log(string item, int total)
    {
        Debug.Log($"Item collected: {item} | Total: {total}");
    }
}

// ItemStatistics.cs
using UnityEngine;
public class ItemStatistics : MonoBehaviour
{
    [SerializeField] private ItemCollector collector;
    public int TotalCollected { get; private set; }
    private void Start() => TotalCollected = collector.Count;
    private void OnEnable() => ItemCollector.OnItemCollected += Track;
    private void OnDisable() => ItemCollector.OnItemCollected -= Track;
    private void Track(string item, int total) => TotalCollected = total;
}

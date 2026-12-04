using System;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    public static event Action<string, int> OnItemCollected;
    [SerializeField] private string itemName = "Gold Coin";
    public int Count { get; private set; }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) Collect(itemName);
    }
    public void Collect(string item)
    {
        Count++;
        OnItemCollected?.Invoke(item, Count);
    }
}

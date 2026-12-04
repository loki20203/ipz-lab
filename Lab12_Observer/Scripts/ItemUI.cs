using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    [SerializeField] private ItemCollector collector;
    [SerializeField] private Text itemText;
    private void OnEnable() => ItemCollector.OnItemCollected += Refresh;
    private void OnDisable() => ItemCollector.OnItemCollected -= Refresh;
    private void Start() => Refresh("", collector.Count);

    private void Refresh(string item, int total)
    {
        itemText.text = "Items: " + total;
    }
}

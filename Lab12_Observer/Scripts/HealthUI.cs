using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Text healthText;
    [SerializeField] private Image healthFill;
    private void OnEnable() => Player.OnHealthChanged += UpdateHealth;
    private void OnDisable() => Player.OnHealthChanged -= UpdateHealth;
    private void Start() => UpdateHealth(player.Health);

    private void UpdateHealth(int value)
    {
        healthText.text = $"Health: {value} / 100";
        healthFill.fillAmount = value / 100f;
        Debug.Log("Player health: " + value);
    }
}

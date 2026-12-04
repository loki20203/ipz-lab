using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static event Action<int> OnHealthChanged;
    [SerializeField] private int damagePerPress = 20;
    private int health = 100;
    public int Health => health;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
            TakeDamage(damagePerPress);
    }

    public void TakeDamage(int amount)
    {
        int next = Mathf.Max(0, health - Mathf.Max(0, amount));
        if (next == health) return;
        health = next;
        // Сповіщення всіх підписників про зміну HP.
        OnHealthChanged?.Invoke(health);
    }
}

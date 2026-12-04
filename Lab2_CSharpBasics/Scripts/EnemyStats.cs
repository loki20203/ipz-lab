using UnityEngine;
using System.Globalization;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int attackPower = 30;
    public int health = 80;
    public float moveSpeed = 3.5f;
    public int playerDefense = 5;
    public int playerHealth = 100;

    void Start()
    {
        int damage = Mathf.Max(0, attackPower - playerDefense);
        int remainingHealth = Mathf.Max(0, playerHealth - damage);
        Debug.Log("Enemy " + enemyName + " | HP: " + health +
            " | Speed: " + moveSpeed.ToString(
            "0.0", CultureInfo.InvariantCulture));
        Debug.Log("Enemy " + enemyName + " deals " + damage + " damage");
        Debug.Log("Player health: " + remainingHealth);
    }
}

using UnityEngine;
using System.Globalization;

public class DataTypes : MonoBehaviour
{
    public int health = 100;
    public float speed = 4.5f;
    public string playerName = "Hero";
    public bool isAlive = true;
    public int a = 10;
    public int b = 4;

    void Start()
    {
        Debug.Log("Player: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed.ToString(
            "0.0", CultureInfo.InvariantCulture));
        Debug.Log("Is alive: " + isAlive);
        Debug.Log("Sum: " + (a + b));
        Debug.Log("Difference: " + (a - b));
        Debug.Log("Product: " + (a * b));
        Debug.Log("Health > 0: " + (health > 0));
        Debug.Log("Player " + playerName + " | HP: " + health);
    }
}

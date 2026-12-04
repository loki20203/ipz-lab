using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    private IMovementStrategy strategy;
    public string CurrentMovement => strategy?.Name ?? "None";
    public void SetStrategy(IMovementStrategy value)
    {
        strategy = value;
        Debug.Log(gameObject.name + ": " + CurrentMovement);
    }
    private void Update()
    {
        strategy?.Move(transform, Time.deltaTime);
    }
}

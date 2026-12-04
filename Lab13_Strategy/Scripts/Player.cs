using UnityEngine;

public class Player : MonoBehaviour
{
    private IAttackStrategy attackStrategy;
    public string CurrentAttack => attackStrategy?.Name ?? "None";

    public void SetStrategy(IAttackStrategy strategy)
    {
        attackStrategy = strategy;
        Debug.Log("Strategy: " + CurrentAttack);
    }

    public void Attack()
    {
        attackStrategy?.Attack();
    }
}

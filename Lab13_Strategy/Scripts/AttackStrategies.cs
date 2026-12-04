using UnityEngine;

public interface IAttackStrategy
{
    string Name { get; }
    void Attack();
}

public class MeleeAttack : IAttackStrategy
{
    public string Name => "Melee";
    public void Attack() => Debug.Log("Player attacks with sword!");
}

public class RangedAttack : IAttackStrategy
{
    public string Name => "Ranged";
    public void Attack() => Debug.Log("Player shoots an arrow!");
}

public class MagicAttack : IAttackStrategy
{
    public string Name => "Magic";
    public void Attack() => Debug.Log("Player casts a fireball!");
}

// Нова стратегія: клас Player не змінюється.
public class IceAttack : IAttackStrategy
{
    public string Name => "Ice";
    public void Attack() => Debug.Log("Player casts an ice spell!");
}

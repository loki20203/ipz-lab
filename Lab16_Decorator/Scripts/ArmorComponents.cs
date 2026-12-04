using UnityEngine;

public struct DamageResult
{
    public int Damage;
    public int Heal;
    public DamageResult(int damage, int heal)
    {
        Damage = damage;
        Heal = heal;
    }
}

public interface IArmor
{
    DamageResult ReceiveHit(int damage);
}

public class BasicArmor : IArmor
{
    public DamageResult ReceiveHit(int damage)
    {
        return new DamageResult(Mathf.Max(0, damage - 5), 0);
    }
}

public abstract class ArmorDecorator : IArmor
{
    protected readonly IArmor armor;
    protected ArmorDecorator(IArmor armor) => this.armor = armor;
    public virtual DamageResult ReceiveHit(int damage)
        => armor.ReceiveHit(damage);
}

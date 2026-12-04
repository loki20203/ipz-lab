using UnityEngine;

public interface IWeapon
{
    void Attack();
}

public class BasicWeapon : IWeapon
{
    public void Attack()
    {
        Debug.Log("Sword attack!");
    }
}

// Спільна основа для всіх декораторів зброї.
public abstract class WeaponDecorator : IWeapon
{
    protected readonly IWeapon weapon;
    protected WeaponDecorator(IWeapon weapon)
    {
        this.weapon = weapon;
    }
    public virtual void Attack() => weapon.Attack();
}

using UnityEngine;

public class FireDecorator : WeaponDecorator
{
    public FireDecorator(IWeapon weapon) : base(weapon) { }
    public override void Attack()
    {
        base.Attack();
        Debug.Log("...and adds fire damage!");
    }
}

public class IceDecorator : WeaponDecorator
{
    public IceDecorator(IWeapon weapon) : base(weapon) { }
    public override void Attack()
    {
        base.Attack();
        Debug.Log("...and slows the enemy!");
    }
}

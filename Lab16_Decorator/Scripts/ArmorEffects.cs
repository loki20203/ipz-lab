using UnityEngine;

public class MagicShieldDecorator : ArmorDecorator
{
    public MagicShieldDecorator(IArmor armor) : base(armor) { }
    public override DamageResult ReceiveHit(int damage)
    {
        DamageResult r = base.ReceiveHit(damage);
        r.Damage = Mathf.Max(0, r.Damage - 10);
        return r;
    }
}

public class RegenerationDecorator : ArmorDecorator
{
    public RegenerationDecorator(IArmor armor) : base(armor) { }
    public override DamageResult ReceiveHit(int damage)
    {
        DamageResult r = base.ReceiveHit(damage);
        if (damage > 0) r.Heal += 5;
        return r;
    }
}

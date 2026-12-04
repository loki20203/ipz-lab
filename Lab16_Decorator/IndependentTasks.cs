using System;
internal record struct DamageResult(int Damage,int Heal);
internal interface IArmor{DamageResult ReceiveHit(int damage);}
internal sealed class BasicArmor:IArmor{public DamageResult ReceiveHit(int damage)=>new(Math.Max(0,damage-5),0);}
internal abstract class ArmorDecorator:IArmor{protected readonly IArmor armor;protected ArmorDecorator(IArmor a)=>armor=a;public virtual DamageResult ReceiveHit(int damage)=>armor.ReceiveHit(damage);}
internal sealed class MagicShieldDecorator:ArmorDecorator{public MagicShieldDecorator(IArmor a):base(a){}public override DamageResult ReceiveHit(int damage){var r=base.ReceiveHit(damage);return r with{Damage=Math.Max(0,r.Damage-10)};}}
internal sealed class RegenerationDecorator:ArmorDecorator{public RegenerationDecorator(IArmor a):base(a){}public override DamageResult ReceiveHit(int damage){var r=base.ReceiveHit(damage);return r with{Heal=r.Heal+(damage>0?5:0)};}}
internal static class IndependentTasks{public static void Run(){int hp=100;bool shield=true,regen=true;void Hit(){IArmor a=new BasicArmor();if(shield)a=new MagicShieldDecorator(a);if(regen)a=new RegenerationDecorator(a);var r=a.ReceiveHit(30);hp=Math.Max(0,hp-r.Damage);if(hp>0)hp=Math.Min(100,hp+r.Heal);Console.WriteLine($"Damage: {r.Damage}, Heal: {r.Heal}, HP: {hp}");}Hit();shield=false;Console.WriteLine("Shield OFF");Hit();}}

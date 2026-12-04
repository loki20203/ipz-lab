using System;
internal interface IWeapon{void Attack();}
internal sealed class BasicWeapon:IWeapon{public void Attack()=>Console.WriteLine("Sword attack!");}
internal abstract class WeaponDecorator:IWeapon{protected readonly IWeapon weapon;protected WeaponDecorator(IWeapon w)=>weapon=w;public virtual void Attack()=>weapon.Attack();}
internal sealed class FireDecorator:WeaponDecorator{public FireDecorator(IWeapon w):base(w){}public override void Attack(){base.Attack();Console.WriteLine("...and adds fire damage!");}}
internal sealed class IceDecorator:WeaponDecorator{public IceDecorator(IWeapon w):base(w){}public override void Attack(){base.Attack();Console.WriteLine("...and slows the enemy!");}}
internal static class LabDemo{public static void Run(){IWeapon sword=new BasicWeapon();sword.Attack();new FireDecorator(sword).Attack();new IceDecorator(new FireDecorator(sword)).Attack();}}

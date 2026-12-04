using System;
internal interface IAttackStrategy{string Name{get;}void Attack();}
internal sealed class MeleeAttack:IAttackStrategy{public string Name=>"Melee";public void Attack()=>Console.WriteLine("Player attacks with sword!");}
internal sealed class RangedAttack:IAttackStrategy{public string Name=>"Ranged";public void Attack()=>Console.WriteLine("Player shoots an arrow!");}
internal sealed class MagicAttack:IAttackStrategy{public string Name=>"Magic";public void Attack()=>Console.WriteLine("Player casts a fireball!");}
internal sealed class IceAttack:IAttackStrategy{public string Name=>"Ice";public void Attack()=>Console.WriteLine("Player casts an ice spell!");}
internal sealed class Player{private IAttackStrategy strategy=new MeleeAttack();public void SetStrategy(IAttackStrategy value)=>strategy=value;public void Attack(){Console.WriteLine("Selected: "+strategy.Name);strategy.Attack();}}
internal static class LabDemo{public static void Run(){var p=new Player();foreach(var s in new IAttackStrategy[]{new MeleeAttack(),new RangedAttack(),new MagicAttack(),new IceAttack()}){p.SetStrategy(s);p.Attack();}}}

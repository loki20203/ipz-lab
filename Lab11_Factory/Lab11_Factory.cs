using System;
using System.Collections.Generic;
internal interface IEnemy {string Name{get;} void Attack();}
internal record Enemy(string Name,string Action):IEnemy {public void Attack()=>Console.WriteLine(Action);}
internal sealed class EnemySpawner {private readonly Dictionary<string,Func<IEnemy>> catalog=new(); public void Register(string type,Func<IEnemy> creator)=>catalog[type]=creator; public IEnemy CreateEnemy(string type)=>catalog.TryGetValue(type,out var creator)?creator():throw new ArgumentException("Unknown enemy: "+type);}
internal static class LabDemo {public static void Run(){var factory=new EnemySpawner();factory.Register("Goblin",()=>new Enemy("Goblin","Goblin attacks!"));factory.Register("Troll",()=>new Enemy("Troll","Troll smashes!")); foreach(var type in new[]{"Goblin","Troll"}){var enemy=factory.CreateEnemy(type);Console.WriteLine("Spawned: "+enemy.Name);enemy.Attack();} factory.Register("Dragon",()=>new Enemy("Dragon","Dragon breathes fire!"));var dragon=factory.CreateEnemy("Dragon");Console.WriteLine("Spawned: "+dragon.Name);dragon.Attack();} }

using System;
using System.Collections.Generic;

// Контракт для об’єктів, які отримують шкоду
interface IDamageable
{
    void TakeDamage(int amount);
}

class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Console.WriteLine("Enemy took " + amount + " damage!");
    }
}

class Player : IDamageable
{
    public void TakeDamage(int amount)
    {
        Console.WriteLine("Player lost " + amount + " HP!");
    }
}

class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Console.WriteLine("Boss enraged! Damage: " + amount);
    }
}

// Спільна основа для різних видів зброї
abstract class Weapon
{
    protected string name;
    protected Weapon(string name)
    {
        this.name = name;
    }
    public abstract void Attack();
    public void ShowInfo()
    {
        Console.WriteLine("Weapon: " + name);
    }
}
class Sword : Weapon
{
    public Sword() : base("Sword") { }
    public override void Attack()
    {
        Console.WriteLine("Swing sword!");
    }
}

class Bow : Weapon
{
    public Bow() : base("Bow") { }
    public override void Attack()
    {
        Console.WriteLine("Shoot arrow!");
    }
}

interface IMovable { void Move(); }
interface IAttackable { void Attack(); }

// Один клас реалізує два інтерфейси
class Character : IMovable, IAttackable
{
    public void Move() => Console.WriteLine("Character is moving.");
    public void Attack() => Console.WriteLine("Character attacks!");
}

class Lab8_Interfaces
{
    public static void Run()
    {
        // Поліморфізм через інтерфейс
        List<IDamageable> targets = new List<IDamageable>
        {
            new Player(), new Enemy(), new Boss()
        };
        foreach (IDamageable target in targets)
            target.TakeDamage(20);

        // Поліморфізм через абстрактний клас
        Weapon[] weapons = { new Sword(), new Bow() };
        foreach (Weapon weapon in weapons)
        {
            weapon.ShowInfo();
            weapon.Attack();
        }
        Character character = new Character();
        IMovable movable = character;
        IAttackable attackable = character;
        movable.Move();
        attackable.Attack();
    }
}

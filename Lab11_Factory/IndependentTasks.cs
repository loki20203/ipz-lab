using System;


public interface IWeapon
{
    string Name { get; }
    int Range { get; }
    string Effect { get; }
    void Attack();
}

public class Sword : IWeapon
{
    public string Name => "Sword";
    public int Range => 2;
    public string Effect => "Melee slash";
    public void Attack() => Console.WriteLine("Sword slash! Range: 2 m");
}

public class Bow : IWeapon
{
    public string Name => "Bow";
    public int Range => 15;
    public string Effect => "Arrow shot";
    public void Attack() => Console.WriteLine("Arrow shot! Range: 15 m");
}

public class MagicOrb : IWeapon
{
    public string Name => "Magic Orb";
    public int Range => 20;
    public string Effect => "Magic burst";
    public void Attack() => Console.WriteLine("Magic burst! Range: 20 m");
}

public static class WeaponFactory
{
    // Клієнт отримує зброю через спільний інтерфейс.
    public static IWeapon CreateWeapon(string type)
    {
        switch (type)
        {
            case "Sword": return new Sword();
            case "Bow": return new Bow();
            case "MagicOrb": return new MagicOrb();
            default: throw new ArgumentException("Unknown weapon type");
        }
    }
}

internal static class IndependentTasks
{
    public static void Run()
    {
        foreach (string type in new[] { "Sword", "Bow", "MagicOrb" })
        {
            IWeapon weapon = WeaponFactory.CreateWeapon(type);
            Console.WriteLine($"{weapon.Name} | range={weapon.Range} | effect={weapon.Effect}");
            weapon.Attack();
        }
    }
}

using System;

class Character
{
    protected string name;
    protected int health;

    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }

    // Спільний метод для всіх персонажів
    public virtual void ShowInfo()
    {
        Console.WriteLine($"Name: {name}, Health: {health}");
    }

    public virtual void Action() => Console.WriteLine("Character acts!");
}

class Warrior : Character
{
    private int strength;
    public Warrior(string n, int h, int s) : base(n, h)
    {
        strength = s;
    }
    public void Attack() => Console.WriteLine($"{name} attacks with a sword.");
    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Strength: {strength}");
    }
    public override void Action() => Console.WriteLine("Warrior attacks!");
}

class Mage : Character
{
    private int mana;
    public Mage(string n, int h, int m) : base(n, h)
    {
        mana = m;
    }
    public void CastSpell() => Console.WriteLine($"{name} casts a fireball.");
    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Mana: {mana}");
    }
    public override void Action() => Console.WriteLine("Mage casts a spell!");
}
class Healer : Character
{
    private int healingPower;
    public Healer(string n, int h, int power) : base(n, h)
    {
        healingPower = power;
    }
    public void Heal() => Console.WriteLine("Healing ally...");
    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Healing power: {healingPower}");
    }
    public override void Action() => Console.WriteLine("Healer restores health!");
}

class Lab7_Inheritance
{
    public static void Run()
    {
        Warrior warrior = new Warrior("Arthur", 100, 35);
        Mage mage = new Mage("Merlin", 80, 60);
        warrior.ShowInfo();
        warrior.Attack();
        mage.ShowInfo();
        mage.CastSpell();

        // Виклик через посилання базового типу
        Console.WriteLine("Base reference:");
        Character c = warrior;
        c.Action();

        // Поліморфний виклик у циклі
        Console.WriteLine("Polymorphism:");
        Character[] characters = { warrior, mage };
        foreach (Character item in characters)
            item.Action();

        // Додаткове завдання
        Healer healer = new Healer("Luna", 90, 25);
        healer.ShowInfo();
        healer.Heal();
        healer.Action();
    }
}

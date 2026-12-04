using System;

class Vehicle
{
    public virtual void Move() => Console.WriteLine("Vehicle is moving.");
}

class Car : Vehicle
{
    public int EnginePower { get; set; }
    public override void Move()
    {
        base.Move();
        Console.WriteLine($"Car is driving. Engine power: {EnginePower} hp");
    }
}

class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }
    public override void Move()
    {
        base.Move();
        Console.WriteLine($"Bicycle is moving. Number of gears: {NumberOfGears}");
    }
}

class Lab7_SelfStudy
{
    public static void Run()
    {
        // Масив об’єктів базового типу
        Vehicle[] vehicles = {
            new Car { EnginePower = 150 },
            new Bicycle { NumberOfGears = 21 }
        };
        foreach (Vehicle vehicle in vehicles)
            vehicle.Move();
    }
}

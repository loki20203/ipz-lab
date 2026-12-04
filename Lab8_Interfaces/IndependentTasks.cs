using System;
using System.Globalization;

interface IInteractable { void Interact(); }

class Door : IInteractable
{
    public void Interact() => Console.WriteLine("Door opened!");
}
class Chest : IInteractable
{
    public void Interact() => Console.WriteLine("Chest opened!");
}
class NPC : IInteractable
{
    public void Interact() => Console.WriteLine("NPC interaction started.");
    public void Talk() => Console.WriteLine("NPC: Hello, traveler!");
}

// Спільний абстрактний тип для геометричних фігур
abstract class Shape { public abstract double GetArea(); }
class Circle : Shape
{
    private double radius;
    public Circle(double radius) { this.radius = radius; }
    public override double GetArea() => Math.PI * radius * radius;
}
class Rectangle : Shape
{
    private double width, height;
    public Rectangle(double w, double h) { width = w; height = h; }
    public override double GetArea() => width * height;
}

class Lab8_SelfStudy
{
    public static void Run()
    {
        NPC npc = new NPC();
        IInteractable[] objects = { new Door(), new Chest(), npc };
        foreach (IInteractable item in objects)
            item.Interact();
        npc.Talk();

        Shape[] shapes = { new Circle(3), new Rectangle(4, 5) };
        foreach (Shape shape in shapes)
        {
            string area = shape.GetArea().ToString("F2",
                CultureInfo.InvariantCulture);
            Console.WriteLine(shape.GetType().Name + " area: " + area);
        }
    }
}

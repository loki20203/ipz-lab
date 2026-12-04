using System;
using System.Globalization;

class Student
{
    // Приватні поля класу
    private string name;
    private int age;
    private double grade;

    // Властивості для доступу до полів
    public string Name { get { return name; } set { name = value; } }
    public int Age { get { return age; } set { age = value; } }
    public double Grade { get { return grade; } set { grade = value; } }

    // Конструктори
    public Student() : this("", 0, 0) { }
    public Student(string n, int a, double g)
    {
        Name = n;
        Age = a;
        Grade = g;
    }

    public void ShowInfo()
    {
        Console.WriteLine("Student: " + Name + ", Grade: " + Grade);
    }
}

class Rectangle
{
    private double width, height;
    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    // Площа прямокутника
    public double CalculateArea() { return width * height; }
}
class Lab6_Classes
{
    public static void Run()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        // Створення та ініціалізація через властивості
        Student s1 = new Student();
        s1.Name = "Anna"; s1.Age = 20; s1.Grade = 85;
        Console.WriteLine($"Name: {s1.Name}, Age: {s1.Age}, Grade: {s1.Grade}");
        s1.ShowInfo();

        Student s2 = new Student("Bohdan", 21, 92);
        Student s3 = new Student("Ira", 19, 88);
        s2.ShowInfo(); s3.ShowInfo();

        // Зміна даних через get/set
        s1.Age = 21; s1.Grade = 90;
        Console.WriteLine($"Updated: {s1.Name}, Age: {s1.Age}, Grade: {s1.Grade}");
        Student[] students = { s1, s2, s3 };
        Console.WriteLine("--- Student list ---");
        foreach (Student s in students) s.ShowInfo();

        Rectangle r1 = new Rectangle(4, 5);
        Rectangle r2 = new Rectangle(3, 6);
        Console.WriteLine("Rectangle 1 area: " + r1.CalculateArea());
        Console.WriteLine("Rectangle 2 area: " + r2.CalculateArea());
    }
}

using System;
using System.Globalization;

class Lab5_Methods
{
    public static void Run()
    {
        // Виклик методів та виведення результатів
        Hello();
        GreetUser("Anna");
        GreetUser("Bohdan");
        GreetUser("Ira");
        int product = Multiply(6, 7);
        Console.WriteLine("Multiply(6, 7) = " + product);

        Square(8, out int squared);
        Console.WriteLine("Square(8) = " + squared);
        int value = 10;
        Increase(ref value);
        Console.WriteLine("After ref: " + value);

        int[] numbers = { 2, 5, 8, 11, 18 };
        Console.WriteLine("Sum of even elements = " + SumEven(numbers));
        Console.WriteLine("Minimum = " + MinOfThree(4, 8, 12));
        Console.WriteLine("Maximum = " + MaxOfThree(4, 8, 12));
        double average = AverageOfThree(4, 8, 12);
        Console.WriteLine("Average = " + average.ToString("F1",
            CultureInfo.InvariantCulture));
    }

    // Метод без параметрів
    static void Hello()
    {
        Console.WriteLine("Hello, World!");
    }

    // Метод із рядковим параметром
    static void GreetUser(string name)
    {
        Console.WriteLine("Hello, " + name + "!");
    }

    // Метод, який повертає добуток
    static int Multiply(int a, int b)
    {
        return a * b;
    }
    // Повернення результату через out
    static void Square(int value, out int result)
    {
        result = value * value;
    }
    // Зміна початкової змінної через ref
    static void Increase(ref int value)
    {
        value += 5;
    }
    // Сума парних елементів масиву
    static int SumEven(int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
            if (n % 2 == 0) sum += n;
        return sum;
    }
    // Мінімум трьох чисел
    static int MinOfThree(int a, int b, int c)
    {
        return Math.Min(a, Math.Min(b, c));
    }
    // Максимум трьох чисел
    static int MaxOfThree(int a, int b, int c)
    {
        return Math.Max(a, Math.Max(b, c));
    }
    // Середнє арифметичне трьох чисел
    static double AverageOfThree(int a, int b, int c)
    {
        return ((double)a + b + c) / 3;
    }
}

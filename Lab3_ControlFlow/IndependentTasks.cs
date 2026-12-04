using System;

class Lab3_Independent
{
    public static void Run()
    {
        // 1. Визначення парності числа.
        Console.Write("Enter an integer: ");
        int number = int.Parse(Console.ReadLine());
        if (number % 2 == 0) Console.WriteLine("Even number");
        else Console.WriteLine("Odd number");

        // 2. Обчислення суми від 1 до N.
        Console.Write("Enter N (positive): ");
        int n = int.Parse(Console.ReadLine());
        long sum = 0;
        for (int i = 1; i <= n; i++) sum += i;
        Console.WriteLine($"Sum from 1 to {n}: {sum}");

        // 3. Визначення пори року за номером місяця.
        Console.Write("Enter month (1-12): ");
        int month = int.Parse(Console.ReadLine());
        switch (month)
        {
            case 12: case 1: case 2:
                Console.WriteLine("Season: Winter"); break;
            case 3: case 4: case 5:
                Console.WriteLine("Season: Spring"); break;
            case 6: case 7: case 8:
                Console.WriteLine("Season: Summer"); break;
            case 9: case 10: case 11:
                Console.WriteLine("Season: Autumn"); break;
            default: Console.WriteLine("Invalid month"); break;
        }

        // 4. Таблиця множення на 5.
        Console.WriteLine("\nMultiplication table for 5:");
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"5 x {i} = {5 * i}");
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;

class Lab4_Arrays
{
    public static void Run()
    {
        // Масив цілих чисел і статистика
        int[] numbers = { 12, 7, 25, 8, 18 };
        int sum = 0, max = numbers[0];
        Console.WriteLine("--- Array ---");
        Console.Write("Numbers:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(" " + numbers[i]);
            sum += numbers[i];
            if (numbers[i] > max) max = numbers[i];
        }
        Console.WriteLine();
        double average = (double)sum / numbers.Length;
        Console.WriteLine($"Sum = {sum}; Average = {average}; Max = {max}");

        // Перебір масиву рядків
        string[] names = { "Anna", "Bohdan", "Ira" };
        foreach (string name in names)
            Console.WriteLine("Hello, " + name);

        // Створення динамічного списку цін
        Console.WriteLine("\n--- List ---");
        List<int> prices = new List<int>();
        prices.Add(5);
        prices.Add(20);
        prices.Add(35);
        prices.Add(10);
        Console.WriteLine("Count = " + prices.Count);
        prices.Remove(10);
        Console.WriteLine("After Remove(10): " + string.Join(", ", prices));
        // Пошук і фільтрація
        if (prices.Contains(20)) Console.WriteLine("Value found");
        List<int> results = new List<int>();
        foreach (int price in prices)
            if (price > 10) results.Add(price);
        Console.WriteLine("Results (> 10): " + string.Join(", ", results));

        // Введення п’яти оцінок із перевіркою
        Console.WriteLine("\n--- Student grades ---");
        Console.WriteLine("Enter 5 grades (0-100):");
        List<int> grades = new List<int>();
        int total = 0;
        while (grades.Count < 5)
        {
            string line = Console.ReadLine();
            if (line == null) return;
            foreach (string token in line.Split(' '))
            {
                if (grades.Count == 5) break;
                if (int.TryParse(token, out int g) && g >= 0 && g <= 100)
                { grades.Add(g); total += g; }
            }
        }
        double avg = (double)total / grades.Count;
        string grade = avg >= 85 ? "Excellent" : avg >= 70 ? "Good"
                     : avg >= 60 ? "Satisfactory" : "Fail";
        Console.WriteLine("Average = " + avg.ToString("F1",
            CultureInfo.InvariantCulture) + " - Grade: " + grade);
    }
}

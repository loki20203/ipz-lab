using System;
using System.Collections.Generic;

class Lab4_SelfStudy
{
    public static void Run()
    {
        int[] numbers = { 12, 7, 25, 8, 18 };
        // 1. Пошук найменшого елемента
        int min = numbers[0];
        foreach (int n in numbers)
            if (n < min) min = n;
        Console.WriteLine("Minimum = " + min);

        // 2. Створення та сортування випадкового списку
        Random random = new Random();
        List<int> values = new List<int>();
        for (int i = 0; i < 10; i++) values.Add(random.Next(1, 101));
        Console.WriteLine("Random: " + string.Join(", ", values));
        values.Sort();
        Console.WriteLine("Sorted: " + string.Join(", ", values));

        // 3. Сума парних чисел масиву
        int evenSum = 0;
        foreach (int n in numbers)
            if (n % 2 == 0) evenSum += n;
        Console.WriteLine("Sum of even numbers = " + evenSum);

        // 4. Об’єднання двох списків
        List<int> first = new List<int> { 1, 2, 3 };
        List<int> second = new List<int> { 4, 5, 6 };
        List<int> merged = new List<int>(first);
        merged.AddRange(second);
        Console.WriteLine("Merged: " + string.Join(", ", merged));
    }
}

using System;
class Lab5_SelfStudy {
    public static void Run() {
        Console.WriteLine("Is 17 prime? " + IsPrime(17));
        Console.WriteLine("Is 18 prime? " + IsPrime(18));
        int[] numbers = { 12, 7, 25, 8, 18 };
        Console.WriteLine("Maximum = " + FindMax(numbers));
        Console.WriteLine("Vowels in Hello World = " +
            CountVowels("Hello World"));
        PrintTable(5);
    }
    // 1. Перевірка простоти числа
    static bool IsPrime(int n) {
        if (n < 2) return false;
        for (int i = 2; i <= n / i; i++)
            if (n % i == 0) return false;
        return true;
    }
    // 2. Пошук найбільшого елемента
    static int FindMax(int[] numbers) {
        if (numbers == null || numbers.Length == 0)
            throw new ArgumentException("Array is empty");
        int max = numbers[0];
        foreach (int n in numbers)
            if (n > max) max = n;
        return max;
    }
    // 3. Підрахунок українських та англійських голосних
    static int CountVowels(string text) {
        const string vowels = "aeiouаеєиіїоуюя";
        int count = 0;
        foreach (char c in text.ToLowerInvariant())
            if (vowels.IndexOf(c) >= 0) count++;
        return count;
    }
    // 4. Таблиця множення для заданого числа
    static void PrintTable(int n) {
        Console.WriteLine("Multiplication table for " + n + ":");
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{n} x {i} = {n * i}");
    }
}

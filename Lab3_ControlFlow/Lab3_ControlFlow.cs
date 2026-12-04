using System;

class Lab3_ControlFlow
{
    public static void Run()
    {
        // 1–3. Перевірка умови для різних балів.
        Console.WriteLine("--- Conditions ---");
        int score = 15;
        if (score > 10)
            Console.WriteLine($"Score = {score}: You win!");

        foreach (int value in new int[] { 5, 10, 15 })
        {
            if (value > 10)
                Console.WriteLine($"Score = {value}: You win!");
            else
                Console.WriteLine($"Score = {value}: Not enough points");
        }

        // 4. Вибір рівня складності.
        int level = 2;
        switch (level)
        {
            case 1: Console.WriteLine("Level 1: Easy"); break;
            case 2: Console.WriteLine("Level 2: Medium"); break;
            case 3: Console.WriteLine("Level 3: Hard"); break;
            default: Console.WriteLine("Invalid level"); break;
        }

        // 5. Числа в прямому та зворотному порядку.
        Console.WriteLine("\n--- Loops ---");
        Console.Write("for:");
        for (int i = 1; i <= 5; i++) Console.Write(" " + i);
        Console.WriteLine();
        Console.Write("while:");
        int count = 5;
        while (count >= 1) { Console.Write(" " + count); count--; }
        Console.WriteLine();

        // 6. Введення чисел до появи нуля.
        int number;
        do
        {
            Console.Write("Enter a number (0 to stop): ");
            number = int.Parse(Console.ReadLine());
        } while (number != 0);
        Console.WriteLine("Input finished.");

        // 7. Сума парних чисел від 1 до 50.
        int sum = 0;
        for (int i = 1; i <= 50; i++)
            if (i % 2 == 0) sum += i;
        Console.WriteLine($"Sum of even numbers (1-50): {sum}");
    }
}

using System;

class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public int Mileage { get; private set; }

    // Ініціалізація всіх властивостей автомобіля
    public Car(string brand, int year, int mileage)
    {
        Brand = brand; Year = year; Mileage = mileage;
    }
    public void Drive(int distance)
    {
        if (distance < 0) throw new ArgumentOutOfRangeException(nameof(distance));
        Mileage += distance;
    }
}

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public void DisplayInfo()
    {
        Console.WriteLine($"{Title} | {Author} | {Year}");
    }
}

class Lab6_SelfStudy
{
    public static void Run()
    {
        Car car = new Car("Volkswagen", 2018, 85000);
        Console.WriteLine($"Car: {car.Brand}, Year: {car.Year}, " +
            $"Mileage: {car.Mileage} km");
        car.Drive(120);
        Console.WriteLine("After Drive(120): " + car.Mileage + " km");
        Book[] books = {
            new Book { Title = "The Hobbit",
                Author = "J. R. R. Tolkien", Year = 1937 },
            new Book { Title = "1984",
                Author = "George Orwell", Year = 1949 },
            new Book { Title = "Sapiens",
                Author = "Yuval Noah Harari", Year = 2011 }
        };
        Console.WriteLine("--- Books ---");
        foreach (Book book in books) book.DisplayInfo();
    }
}

using System;
class LabDemo
{
    public static void Run()
    {
        GameManager first = GameManager.Instance;
        new CoinPickup().Collect();
        Console.WriteLine("Score after coin: " + first.score);
        new BonusReward().Award();
        Console.WriteLine("Score after bonus: " + first.score);
        Console.WriteLine("Same GameManager: " +
            object.ReferenceEquals(first, GameManager.Instance));
        new DirectPickup().PickUp();
        var events = new EventManager();
        events.Subscribe(new ItemUI());
        events.Subscribe(new ItemLog());
        new ItemPickup(events).PickUp();
    }
}

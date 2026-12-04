using System;

public class ItemUI : ISubscriber
{
    public void UpdateUI() =>
        Console.WriteLine("[Observer] UI: item picked up");
}
public class ItemLog : ISubscriber
{
    public void UpdateUI() =>
        Console.WriteLine("[Observer] Log: item picked up");
}

public class DirectPickup
{
    public void PickUp()
    {
        // Без Observer: кожен отримувач викликається явно.
        ShowUI();
        WriteLog();
    }
    private void ShowUI() =>
        Console.WriteLine("[Direct] UI: item picked up");
    private void WriteLog() =>
        Console.WriteLine("[Direct] Log: item picked up");
}
public class ItemPickup
{
    private readonly EventManager events;
    public ItemPickup(EventManager e) { events = e; }
    public void PickUp() => events.Notify();
}

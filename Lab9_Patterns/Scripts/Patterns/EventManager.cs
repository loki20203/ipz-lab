using System.Collections.Generic;

public interface ISubscriber { void UpdateUI(); }

public class EventManager
{
    private readonly List<ISubscriber> subscribers =
        new List<ISubscriber>();

    public void Subscribe(ISubscriber s)
    {
        if (!subscribers.Contains(s)) subscribers.Add(s);
    }
    public void Unsubscribe(ISubscriber s) => subscribers.Remove(s);
    public void Notify()
    {
        foreach (ISubscriber s in subscribers.ToArray()) s.UpdateUI();
    }
}

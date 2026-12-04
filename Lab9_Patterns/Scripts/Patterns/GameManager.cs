public sealed class GameManager
{
    private static GameManager instance;
    private GameManager() { }

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
                instance = new GameManager();
            return instance;
        }
    }

    public int score { get; private set; }
    public void AddScore(int value) => score += value;
}

// Два різні скрипти використовують один менеджер.
public class CoinPickup
{
    public void Collect() => GameManager.Instance.AddScore(10);
}
public class BonusReward
{
    public void Award() => GameManager.Instance.AddScore(20);
}

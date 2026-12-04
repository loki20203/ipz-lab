using System;

internal interface IMovementStrategy
{
    string Name { get; }
    float Step(float deltaTime);
}
internal sealed class SlowMovement : IMovementStrategy
{
    public string Name => "Slow";
    public float Step(float deltaTime) => deltaTime;
}
internal sealed class FastMovement : IMovementStrategy
{
    public string Name => "Fast";
    public float Step(float deltaTime) => 3f * deltaTime;
}
internal sealed class DashMovement : IMovementStrategy
{
    private float timer;
    public string Name => "Dash";
    public float Step(float deltaTime)
    {
        float distance = timer < 0.25f ? 8f * deltaTime : 0f;
        timer = (timer + deltaTime) % 1f;
        return distance;
    }
}
internal sealed class EnemyMover
{
    private IMovementStrategy strategy;
    public float Position { get; private set; }
    public EnemyMover(IMovementStrategy initial) => strategy = initial;
    public void SetStrategy(IMovementStrategy next) => strategy = next;
    public void Move(float dt) => Position += strategy.Step(dt);
    public void Show() => Console.WriteLine(FormattableString.Invariant($"{strategy.Name}: position={Position:0.00}"));
}
internal static class IndependentTasks
{
    public static void Run()
    {
        var slow = new EnemyMover(new SlowMovement());
        var fast = new EnemyMover(new FastMovement());
        var dash = new EnemyMover(new DashMovement());
        // Four equal frames per second; no graphics or Unity API in this demo.
        foreach (var enemy in new[] { slow, fast, dash })
        {
            for (int i = 0; i < 4; i++) enemy.Move(0.25f);
            enemy.Show();
        }
        slow.SetStrategy(new FastMovement());
        for (int i = 0; i < 4; i++) slow.Move(0.25f);
        slow.Show();
        slow.SetStrategy(new DashMovement());
        for (int i = 0; i < 4; i++) slow.Move(0.25f);
        slow.Show();
    }
}

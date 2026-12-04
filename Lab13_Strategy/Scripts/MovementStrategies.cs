using UnityEngine;

public interface IMovementStrategy
{
    string Name { get; }
    void Move(Transform target, float deltaTime);
}

public class SlowMovement : IMovementStrategy
{
    public string Name => "Slow";
    public void Move(Transform target, float deltaTime)
    {
        target.Translate(Vector3.forward * deltaTime, Space.World);
    }
}

public class FastMovement : IMovementStrategy
{
    public string Name => "Fast";
    public void Move(Transform target, float deltaTime)
    {
        target.Translate(Vector3.forward * 3f * deltaTime, Space.World);
    }
}

public class DashMovement : IMovementStrategy
{
    private float timer;
    public string Name => "Dash";
    public void Move(Transform target, float deltaTime)
    {
        // Рух лише під час активної частини ривка.
        if (timer < 0.25f)
            target.Translate(Vector3.forward * 8f * deltaTime, Space.World);
        timer = (timer + deltaTime) % 1f;
    }
}

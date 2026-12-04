using UnityEngine;

public interface ICommand
{
    string Name { get; }
    void Execute();
    void Undo();
}

public class MoveCommand : ICommand
{
    private readonly Transform player;
    private readonly Vector3 direction;
    public string Name => direction.z > 0 ?
        "Move forward" : "Move backward";

    public MoveCommand(Transform player, Vector3 direction)
    {
        this.player = player;
        this.direction = direction;
    }
    public void Execute() => player.position += direction;
    public void Undo() => player.position -= direction;
}

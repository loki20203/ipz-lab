using UnityEngine;

public class DeleteCommand : ICommand
{
    private readonly GameObject target;
    private readonly bool wasActive;
    public string Name => "Delete " + target.name;
    public DeleteCommand(GameObject target)
    {
        this.target = target;
        wasActive = target.activeSelf;
    }
    public void Execute() => target.SetActive(false);
    public void Undo() => target.SetActive(wasActive);
}

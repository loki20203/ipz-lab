using UnityEngine;

public class DrawStrokeCommand : ICommand
{
    private readonly GameObject stroke;
    public string Name => "Draw stroke";
    public DrawStrokeCommand(GameObject stroke) => this.stroke = stroke;
    public void Execute() => stroke.SetActive(true);
    public void Undo() => stroke.SetActive(false);
}

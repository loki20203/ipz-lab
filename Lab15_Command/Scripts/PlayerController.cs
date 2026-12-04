using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public Text positionText, historyText;
    public GameObject historyPanel;
    public CommandInvoker Invoker { get; } = new CommandInvoker();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
            Invoker.ExecuteCommand(new MoveCommand(transform,
                Vector3.forward));
        if (Input.GetKeyDown(KeyCode.S))
            Invoker.ExecuteCommand(new MoveCommand(transform,
                Vector3.back));
        if (Input.GetKeyDown(KeyCode.Z)) Undo();
        if (Input.GetKeyDown(KeyCode.Y)) Redo();
    }
    private void LateUpdate()
    {
        positionText.text = $"Player position: {transform.position:F0}"
            + $"\nHistory: {Invoker.Count}     Redo: {Invoker.RedoCount}";
        historyText.text = "History of actions\n" + Invoker.GetHistory();
    }
    public void Undo() => Invoker.UndoLast();
    public void Redo() => Invoker.RedoLast();
    public void ClearHistory() => Invoker.ClearHistory();
    public void ToggleHistory() =>
        historyPanel.SetActive(!historyPanel.activeSelf);
}

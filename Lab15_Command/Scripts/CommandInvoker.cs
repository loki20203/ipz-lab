using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CommandInvoker
{
    private readonly Stack<ICommand> history = new Stack<ICommand>();
    private readonly Stack<ICommand> redo = new Stack<ICommand>();
    public int Count => history.Count;
    public int RedoCount => redo.Count;

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        history.Push(command);
        redo.Clear();
        Log("Execute: " + command.Name);
    }
    public void UndoLast()
    {
        if (history.Count == 0) return;
        ICommand command = history.Pop();
        command.Undo();
        redo.Push(command);
        Log("Undo: " + command.Name);
    }

    public void RedoLast()
    {
        if (redo.Count == 0) return;
        ICommand command = redo.Pop();
        command.Execute();
        history.Push(command);
        Log("Redo: " + command.Name);
    }
    public void ClearHistory()
    {
        history.Clear();
        redo.Clear();
        Log("History cleared");
    }
    public string GetHistory()
    {
        return history.Count == 0 ? "Empty" : string.Join("\n",
            history.Reverse().Select((c, i) => $"{i + 1}. {c.Name}"));
    }
    private void Log(string message)
    {
        Debug.Log($"{message} | history={Count}, redo={RedoCount}");
    }
}

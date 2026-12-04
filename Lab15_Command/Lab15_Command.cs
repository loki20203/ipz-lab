using System;
using System.Collections.Generic;
using System.Linq;
internal interface ICommand{string Name{get;}void Execute();void Undo();}
internal sealed class Player{public int Position{get;set;}}
internal sealed class MoveCommand:ICommand{private readonly Player player;private readonly int step;public string Name=>step>0?"Move forward":"Move backward";public MoveCommand(Player p,int direction){player=p;step=direction;}public void Execute()=>player.Position+=step;public void Undo()=>player.Position-=step;}
internal sealed class CommandInvoker{private readonly Stack<ICommand> history=new(),redo=new();public void ExecuteCommand(ICommand c){c.Execute();history.Push(c);redo.Clear();Log("Execute: "+c.Name);}public void UndoLast(){if(history.TryPop(out var c)){c.Undo();redo.Push(c);Log("Undo: "+c.Name);}}public void RedoLast(){if(redo.TryPop(out var c)){c.Execute();history.Push(c);Log("Redo: "+c.Name);}}public void ClearHistory(){history.Clear();redo.Clear();Log("History cleared");}public string GetHistory()=>history.Count==0?"Empty":string.Join("\n",history.Reverse().Select((c,i)=>$"{i+1}. {c.Name}"));private void Log(string s)=>Console.WriteLine($"{s} | history={history.Count}, redo={redo.Count}");}
internal static class LabDemo{public static void Run(){var p=new Player();var inv=new CommandInvoker();inv.ExecuteCommand(new MoveCommand(p,1));inv.ExecuteCommand(new MoveCommand(p,1));inv.UndoLast();Console.WriteLine("Position: "+p.Position);inv.RedoLast();Console.WriteLine("Position: "+p.Position);Console.WriteLine(inv.GetHistory());inv.ClearHistory();}}

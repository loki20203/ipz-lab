using System;
internal interface IState{void Enter();void Update();void Exit();}
internal abstract class PlayerState:IState{protected abstract string Name{get;}public void Enter()=>Console.WriteLine("Player: Enter "+Name);public abstract void Update();public void Exit()=>Console.WriteLine("Player: Exit "+Name);}
internal sealed class IdleState:PlayerState{protected override string Name=>"Idle";public override void Update()=>Console.WriteLine("Waiting...");}
internal sealed class RunState:PlayerState{protected override string Name=>"Run";public override void Update()=>Console.WriteLine("Running forward");}
internal sealed class JumpState:PlayerState{protected override string Name=>"Jump";public override void Update()=>Console.WriteLine("Jumping");}
internal sealed class Player{private IState? currentState;public void SetState(IState next){currentState?.Exit();currentState=next;next.Enter();}public void Update()=>currentState?.Update();}
internal static class LabDemo{public static void Run(){var p=new Player();foreach(var s in new IState[]{new IdleState(),new RunState(),new JumpState(),new IdleState()}){p.SetState(s);p.Update();}}}

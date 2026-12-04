using UnityEngine;

public class PatrolState : IState
{
    private readonly EnemyFSM e;
    private Vector3 target;
    public PatrolState(EnemyFSM enemy) { e = enemy; }
    public void Enter()
    {
        target = e.Origin + Vector3.right * 1.5f;
        e.SetAnimation("Patrol", true);
    }
    public void Update()
    {
        if (e.Distance <= e.attackRange)
        { e.SetState(new AttackState(e)); return; }
        if (e.Distance <= e.chaseRange)
        { e.SetState(new ChaseState(e)); return; }
        e.transform.position = Vector3.MoveTowards(e.transform.position,
            target, e.patrolSpeed * Time.deltaTime);
        if (Vector3.Distance(e.transform.position, target) < 0.01f)
            target = target == e.Origin ? e.Origin + Vector3.right * 1.5f
                                        : e.Origin;
    }
    public void Exit() => e.SetAnimation("Patrol", false);
}

public class ChaseState : IState
{
    private readonly EnemyFSM e;
    public ChaseState(EnemyFSM enemy) { e = enemy; }
    public void Enter() => e.SetAnimation("Chase", true);
    public void Update()
    {
        if (e.Distance <= e.attackRange)
        { e.SetState(new AttackState(e)); return; }
        if (e.Distance > e.chaseRange)
        { e.SetState(new PatrolState(e)); return; }
        Vector3 target = e.player.position;
        target.y = e.transform.position.y;
        e.transform.position = Vector3.MoveTowards(e.transform.position,
            target, e.chaseSpeed * Time.deltaTime);
    }
    public void Exit() => e.SetAnimation("Chase", false);
}

public class AttackState : IState
{
    private readonly EnemyFSM e;
    public AttackState(EnemyFSM enemy) { e = enemy; }
    public void Enter() => e.SetAnimation("Attack", true);
    public void Update()
    {
        if (e.Distance > e.chaseRange) e.SetState(new PatrolState(e));
        else if (e.Distance > e.attackRange) e.SetState(new ChaseState(e));
    }
    public void Exit() => e.SetAnimation("Attack", false);
}

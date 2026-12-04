using UnityEngine;

public class IdleState : IState
{
    private readonly Player player;
    public IdleState(Player p) { player = p; }

    public void Enter()
    {
        player.StateName = "Idle";
        Debug.Log("Player: Enter Idle");
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            player.SetState(new JumpState(player));
        else if (Input.GetKey(KeyCode.W))
            player.SetState(new RunState(player));
    }
    public void Exit() => Debug.Log("Player: Exit Idle");
}

public class RunState : IState
{
    private readonly Player player;
    public RunState(Player p) { player = p; }

    public void Enter()
    {
        player.StateName = "Run";
        Debug.Log("Player: Enter Run");
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            player.SetState(new JumpState(player));
        else if (!Input.GetKey(KeyCode.W))
            player.SetState(new IdleState(player));
        else
            player.RunForward();
    }
    public void Exit() => Debug.Log("Player: Exit Run");
}
public class JumpState : IState
{
    private readonly Player player;
    private float elapsed, groundY;
    public JumpState(Player p) { player = p; }

    public void Enter()
    {
        player.StateName = "Jump";
        elapsed = 0f;
        groundY = player.transform.position.y;
        Debug.Log("Player: Enter Jump");
    }
    public void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / player.jumpDuration);
        Vector3 pos = player.transform.position;
        pos.y = groundY + 4f * player.jumpHeight * t * (1f - t);
        player.transform.position = pos;
        if (t >= 1f)
        {
            if (Input.GetKey(KeyCode.W))
                player.SetState(new RunState(player));
            else
                player.SetState(new IdleState(player));
        }
    }
    public void Exit()
    {
        Vector3 pos = player.transform.position;
        pos.y = groundY;
        player.transform.position = pos;
        Debug.Log("Player: Exit Jump");
    }
}

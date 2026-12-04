using UnityEngine;

public class EnemyFSM : MonoBehaviour
{
    public Transform player;
    public Animator animator;
    public float chaseRange = 6f, attackRange = 2f;
    public float patrolSpeed = 1f, chaseSpeed = 3f;
    public string StateName { get; private set; }
    public Vector3 Origin { get; private set; }
    private IState currentState;

    public float Distance
    {
        get
        {
            Vector3 delta = player.position - transform.position;
            delta.y = 0f;
            return delta.magnitude;
        }
    }
    void Start()
    {
        Origin = transform.position;
        SetState(new PatrolState(this));
    }
    void Update() => currentState?.Update();
    public void SetState(IState next)
    {
        currentState?.Exit();
        currentState = next;
        currentState.Enter();
    }
    public void SetAnimation(string state, bool active)
    {
        if (animator != null) animator.SetBool(state, active);
        if (active) StateName = state;
        Debug.Log("Enemy: " + (active ? "Enter " : "Exit ") + state);
    }
    void OnGUI()
    {
        GUI.Box(new Rect(15, 90, 280, 60), "Enemy state: " +
            StateName + "\nDistance: " + Distance.ToString("F1") + " m");
    }
}

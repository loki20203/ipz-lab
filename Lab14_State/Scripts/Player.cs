using UnityEngine;

public class Player : MonoBehaviour
{
    private IState currentState;
    public float runSpeed = 4f;
    public float jumpHeight = 1.2f;
    public float jumpDuration = 0.8f;
    public string StateName { get; set; }

    void Start() => SetState(new IdleState(this));
    void Update() => currentState?.Update();

    public void SetState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void RunForward()
    {
        transform.Translate(Vector3.right * runSpeed * Time.deltaTime,
                            Space.World);
    }

    void OnGUI()
    {
        GUI.Box(new Rect(15, 15, 280, 65),
            "Player state: " + StateName +
            "\nW: Run   Space: Jump   Release W: Idle");
    }
}

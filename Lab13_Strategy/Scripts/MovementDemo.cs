using UnityEngine;

public class MovementDemo : MonoBehaviour
{
    [SerializeField] private EnemyMover slow, fast, dash;
    private void Start()
    {
        slow.SetStrategy(new SlowMovement());
        fast.SetStrategy(new FastMovement());
        dash.SetStrategy(new DashMovement());
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha5))
            slow.SetStrategy(new SlowMovement());
        if (Input.GetKeyDown(KeyCode.Alpha6))
            slow.SetStrategy(new FastMovement());
        if (Input.GetKeyDown(KeyCode.Alpha7))
            slow.SetStrategy(new DashMovement());
    }
    private void OnGUI()
    {
        GUI.Box(new Rect(20, 125, 350, 70),
            "EnemySlow: " + slow.CurrentMovement);
        GUI.Label(new Rect(30, 155, 330, 25), "5 Slow  6 Fast  7 Dash");
    }
}

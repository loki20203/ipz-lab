using UnityEngine;

[RequireComponent(typeof(Player))]
public class AttackInput : MonoBehaviour
{
    private Player player;
    private void Start()
    {
        player = GetComponent<Player>();
        player.SetStrategy(new MeleeAttack());
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) Select(new MeleeAttack());
        if (Input.GetKeyDown(KeyCode.Alpha2)) Select(new RangedAttack());
        if (Input.GetKeyDown(KeyCode.Alpha3)) Select(new MagicAttack());
        if (Input.GetKeyDown(KeyCode.Alpha4)) Select(new IceAttack());
        if (Input.GetKeyDown(KeyCode.Space)) player.Attack();
    }
    private void Select(IAttackStrategy strategy)
    {
        player.SetStrategy(strategy);
        player.Attack();
    }
    private void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 350, 95), "Attack: " + player.CurrentAttack);
        GUI.Label(new Rect(30, 55, 330, 25), "1 Melee  2 Ranged  3 Magic");
        GUI.Label(new Rect(30, 80, 330, 25), "4 Ice   Space: Attack");
    }
}

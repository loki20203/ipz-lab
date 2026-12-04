using UnityEngine;
using UnityEngine.UI;

public class ArmorDemo : MonoBehaviour
{
    public Text statusText;
    private int hp = 100;
    private bool shield = true, regen = true;
    private IArmor armor;

    void Start() => RebuildArmor();

    private void RebuildArmor()
    {
        armor = new BasicArmor();
        if (shield) armor = new MagicShieldDecorator(armor);
        if (regen) armor = new RegenerationDecorator(armor);
        Debug.Log("Armor: Shield " + Flag(shield)
                  + ", Regen " + Flag(regen));
        RefreshUI();
    }

    private string Flag(bool active) => active ? "ON" : "OFF";
    private void RefreshUI()
    {
        statusText.text = "HP: " + hp + " / 100\nShield: "
            + Flag(shield) + " | Regen: " + Flag(regen);
    }

    public void ToggleShield()
    {
        shield = !shield;
        RebuildArmor();
    }
    public void ToggleRegen()
    {
        regen = !regen;
        RebuildArmor();
    }
    public void Hit()
    {
        if (hp == 0) return;
        DamageResult r = armor.ReceiveHit(30);
        hp = Mathf.Max(0, hp - r.Damage);
        if (hp > 0) hp = Mathf.Min(100, hp + r.Heal);
        Debug.Log("Damage: " + r.Damage + ", Heal: " + r.Heal
                  + ", HP: " + hp);
        RefreshUI();
    }
}

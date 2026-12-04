using UnityEngine;
using UnityEngine.UI;

public class WeaponDemo : MonoBehaviour
{
    public GameObject fireEffect, iceEffect;
    public Text weaponStatus;
    private IWeapon weapon;

    void Start()
    {
        Select(false, false);
    }

    private void Select(bool fire, bool ice)
    {
        weapon = new BasicWeapon();
        if (fire) weapon = new FireDecorator(weapon);
        if (ice) weapon = new IceDecorator(weapon);
        fireEffect.SetActive(fire);
        iceEffect.SetActive(ice);
        string name = fire ? (ice ? "Fire + Ice" : "Fire")
                           : (ice ? "Ice" : "Basic");
        weaponStatus.text = "Weapon: " + name;
    }

    public void BasicAttack()
    {
        Select(false, false);
        weapon.Attack();
    }
    public void FireAttack()
    {
        Select(true, false);
        weapon.Attack();
    }
    public void ComboAttack()
    {
        Select(true, true);
        weapon.Attack();
    }
}

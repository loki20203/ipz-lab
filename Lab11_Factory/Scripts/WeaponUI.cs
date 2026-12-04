using UnityEngine;
using TMPro;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;
    private IWeapon currentWeapon;

    public void SelectWeapon(string type)
    {
        currentWeapon = WeaponFactory.CreateWeapon(type);
        statusText.text = "Selected: " + currentWeapon.Name + "\n" +
            "Range: " + currentWeapon.Range + " m  |  Effect: " +
            currentWeapon.Effect;
        Debug.Log("Selected: " + currentWeapon.Name);
    }

    public void Attack()
    {
        if (currentWeapon == null)
        {
            Debug.LogWarning("Select a weapon first");
            return;
        }
        currentWeapon.Attack();
    }
}

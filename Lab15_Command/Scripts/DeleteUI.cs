using UnityEngine;

public class DeleteUI : MonoBehaviour
{
    public PlayerController controller;
    public GameObject target;

    public void DeleteSelected()
    {
        if (target != null && target.activeSelf)
            controller.Invoker.ExecuteCommand(new DeleteCommand(target));
    }
}

using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] private float speed = 20f;

    void Start()
    {
        Debug.Log("MyFirstScene: rotation started!");
    }

    void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}

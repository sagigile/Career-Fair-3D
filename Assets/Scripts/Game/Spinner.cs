using UnityEngine;

// Turns the object around and moves it up and down a little, so players notice it.
public class Spinner : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 90f;
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private float bobSpeed = 2f;

    private float baseY;

    private void Start()
    {
        baseY = transform.position.y;
    }

    private void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
        Vector3 position = transform.position;
        position.y = baseY + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = position;
    }
}

using UnityEngine;

// Follows the player from behind and above. Q and E (or the right mouse button and a drag) turn it around the player.
public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private float distance = 9f;
    [SerializeField] private float height = 4.5f;
    [SerializeField] private float turnDegreesPerSecond = 110f;
    [SerializeField] private float mouseDegreesPerPixel = 0.25f;
    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float minHeightAboveGround = 1.5f;

    private float yaw;
    private Vector3 smoothTarget;

    public Transform Target { get; set; }

    public Terrain Ground { get; set; }

    public void SetYaw(float degrees)
    {
        yaw = degrees;
    }

    private void LateUpdate()
    {
        if (Target == null)
        {
            return;
        }

        if (Input.GetKey(KeyCode.Q))
        {
            yaw -= turnDegreesPerSecond * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.E))
        {
            yaw += turnDegreesPerSecond * Time.deltaTime;
        }

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * mouseDegreesPerPixel * 10f;
        }

        smoothTarget = Vector3.Lerp(smoothTarget, Target.position, followSpeed * Time.deltaTime);
        Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 position = smoothTarget + rotation * new Vector3(0f, height, -distance);

        // Never go under the ground.
        if (Ground != null)
        {
            float ground = Ground.SampleHeight(position) + Ground.transform.position.y;
            position.y = Mathf.Max(position.y, ground + minHeightAboveGround);
        }

        transform.position = position;
        transform.LookAt(smoothTarget + Vector3.up * 1.2f);
    }
}

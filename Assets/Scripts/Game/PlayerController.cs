using UnityEngine;

// Moves the player in three dimensions: walk on the terrain (up the hills and down), jump, and fall.
// The direction of the keys is relative to the camera, so "forward" is always away from the camera.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 6.5f;
    [SerializeField] private float jumpHeight = 1.4f;
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float turnSpeed = 12f;

    private CharacterController controller;
    private float verticalSpeed;

    // Set by the bootstrap: the camera that decides what "forward" means, the allowed area, and where to return to.
    public Transform CameraTransform { get; set; }

    public float AreaHalfSize { get; set; } = 1000f;

    public Vector3 RespawnPoint { get; set; }

    // The terrain under the player. If physics ever lets the player sink below its surface (for example
    // in the first frames, before the terrain collider is ready), the player is lifted back onto it.
    public Terrain Ground { get; set; }

    // While false (for example after the round ended) the player does not move.
    public bool CanMove { get; set; } = true;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector3 move = Vector3.zero;
        if (CanMove)
        {
            move = ReadDirection() * walkSpeed;
        }

        if (controller.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -2f; // a small push down keeps the player on the slope
        }

        if (CanMove && controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalSpeed += gravity * Time.deltaTime;
        move.y = verticalSpeed;
        controller.Move(move * Time.deltaTime);

        TurnToward(move);
        StayAboveGround();
        KeepInsideArea();
    }

    private Vector3 ReadDirection()
    {
        float sideways = Input.GetAxisRaw("Horizontal");
        float forward = Input.GetAxisRaw("Vertical");
        if (CameraTransform == null)
        {
            return new Vector3(sideways, 0f, forward).normalized;
        }

        Vector3 cameraForward = Vector3.ProjectOnPlane(CameraTransform.forward, Vector3.up).normalized;
        Vector3 cameraRight = Vector3.ProjectOnPlane(CameraTransform.right, Vector3.up).normalized;
        Vector3 direction = cameraForward * forward + cameraRight * sideways;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void TurnToward(Vector3 move)
    {
        Vector3 flat = new Vector3(move.x, 0f, move.z);
        if (flat.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion target = Quaternion.LookRotation(flat);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
    }

    private void StayAboveGround()
    {
        if (Ground == null)
        {
            return;
        }

        Vector3 position = transform.position;
        float surface = Ground.SampleHeight(position) + Ground.transform.position.y;
        if (position.y < surface)
        {
            Teleport(new Vector3(position.x, surface + 0.05f, position.z));
        }
    }

    // Mountains at the edge of the world are not a wall, so a player who falls off or leaves the area is put back.
    private void KeepInsideArea()
    {
        Vector3 position = transform.position;
        bool outside = Mathf.Abs(position.x) > AreaHalfSize || Mathf.Abs(position.z) > AreaHalfSize || position.y < -10f;
        if (outside)
        {
            Teleport(RespawnPoint);
        }
    }

    public void Teleport(Vector3 position)
    {
        controller.enabled = false; // a CharacterController ignores direct position changes while it is enabled
        transform.position = position;
        controller.enabled = true;
        verticalSpeed = 0f;
    }
}

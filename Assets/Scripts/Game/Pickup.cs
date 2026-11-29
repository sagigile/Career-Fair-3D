using System;
using UnityEngine;

// Something the player takes by walking up to it (a project, or the job board). It checks the distance
// to the player every frame and raises an event once, when the player is close enough.
public class Pickup : MonoBehaviour
{
    private Transform player;
    private float radius;
    private bool repeat;

    // Raised when the player is within the radius. A repeating pickup raises it every frame while the player stays.
    public event Action Reached;

    public void Setup(Transform playerTransform, float reachRadius, bool repeating)
    {
        player = playerTransform;
        radius = reachRadius;
        repeat = repeating;
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        if (offset.magnitude > radius)
        {
            return;
        }

        Reached?.Invoke();
        if (!repeat)
        {
            Destroy(gameObject);
        }
    }
}

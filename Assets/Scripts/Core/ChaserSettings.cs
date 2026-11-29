using UnityEngine;

// The numbers of the chasers (the "distractions"). Tune them in the Inspector of the GameBootstrap object.
[System.Serializable]
public class ChaserSettings
{
    [Tooltip("Metres. The chaser notices the player closer than this.")]
    public float sightRadius = 14f;

    [Tooltip("Metres. The chaser gives up when the player is farther than this.")]
    public float loseRadius = 22f;

    [Tooltip("Metres. Closer than this means the player is caught.")]
    public float catchRadius = 1.6f;

    public float patrolSpeed = 3f;
    public float chaseSpeed = 5.2f;
    public float searchSeconds = 4f;
    public float cooldownSeconds = 3f;

    [Tooltip("How often a chasing distraction plans a new path to the player, in seconds.")]
    public float repathSeconds = 0.5f;

    [Tooltip("Seconds taken off the clock when the player is caught.")]
    public float timePenalty = 10f;
}

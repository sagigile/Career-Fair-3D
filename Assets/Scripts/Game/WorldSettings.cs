using UnityEngine;

// The numbers of the world. Tune them in the Inspector of the GameBootstrap object.
[System.Serializable]
public class WorldSettings
{
    [Tooltip("Metres. The terrain is a square of this size.")]
    public float worldSize = 120f;

    [Tooltip("Metres. The height of the highest mountain.")]
    public float terrainHeight = 16f;

    [Tooltip("Must be 2^n + 1 (129, 257, ...).")]
    public int heightmapResolution = 257;

    [Tooltip("The navigation grid has this many squares on each side.")]
    public int gridCells = 60;

    [Tooltip("Degrees. Ground steeper than this is blocked for the path finder.")]
    public float maxSlope = 30f;

    [Header("Land shape")]
    public float noiseFrequency = 3f;
    public int noiseOctaves = 4;

    [Range(0.05f, 0.4f), Tooltip("The part of the world (from each edge) that rises into mountains.")]
    public float mountainRing = 0.2f;

    [Header("Round")]
    public float roundSeconds = 180f;
}

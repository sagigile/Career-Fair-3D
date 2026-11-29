using UnityEngine;

// Converts between navigation-grid squares and world positions (x and z, in metres).
// The world is a square of worldSize metres, centred on (0, 0). The grid has cells x cells squares.
public class WorldMapper
{
    private readonly float worldSize;
    private readonly int cells;

    public WorldMapper(float worldSize, int cells)
    {
        this.worldSize = worldSize;
        this.cells = cells;
    }

    public float CellSize => worldSize / cells;

    // The middle of a square, with y = 0 (the caller adds the terrain height).
    public Vector3 ToWorld(GridPos pos)
    {
        return new Vector3(
            -worldSize / 2f + (pos.x + 0.5f) * CellSize,
            0f,
            -worldSize / 2f + (pos.y + 0.5f) * CellSize);
    }

    // The square under a world position. It is clamped to the grid, so a point outside gives the nearest edge square.
    public GridPos ToGrid(Vector3 world)
    {
        int x = Mathf.FloorToInt((world.x + worldSize / 2f) / CellSize);
        int y = Mathf.FloorToInt((world.z + worldSize / 2f) / CellSize);
        return new GridPos(Mathf.Clamp(x, 0, cells - 1), Mathf.Clamp(y, 0, cells - 1));
    }
}

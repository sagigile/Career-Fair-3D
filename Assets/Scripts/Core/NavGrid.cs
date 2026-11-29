using System;
using System.Collections.Generic;

// The walkable map of the world: a grid of squares. Each square is walkable or blocked, and has a cost
// (steeper squares cost more, so paths prefer flat ground). It does not use Unity objects, so it can be tested.
public class NavGrid
{
    private readonly bool[,] walkable;
    private readonly float[,] cost;

    public NavGrid(int width, int height)
    {
        if (width < 1 || height < 1)
        {
            throw new ArgumentException("The grid needs at least one square.");
        }

        Width = width;
        Height = height;
        walkable = new bool[width, height];
        cost = new float[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                walkable[x, y] = true;
                cost[x, y] = 1f;
            }
        }
    }

    public int Width { get; }

    public int Height { get; }

    public bool IsInside(GridPos pos)
    {
        return pos.x >= 0 && pos.y >= 0 && pos.x < Width && pos.y < Height;
    }

    public bool IsWalkable(GridPos pos)
    {
        return IsInside(pos) && walkable[pos.x, pos.y];
    }

    public float Cost(GridPos pos)
    {
        return cost[pos.x, pos.y];
    }

    public void SetWalkable(GridPos pos, bool value)
    {
        walkable[pos.x, pos.y] = value;
    }

    public void SetCost(GridPos pos, float value)
    {
        cost[pos.x, pos.y] = value;
    }

    // Builds the grid from a height map (values 0..1, indexed [row, column], like a Unity TerrainData).
    // A square is blocked when the ground is steeper than maxSlopeDegrees. worldSize and heightScale are in metres.
    public static NavGrid FromHeights(float[,] heights, float worldSize, float heightScale, int cells, float maxSlopeDegrees)
    {
        var grid = new NavGrid(cells, cells);
        int resolution = heights.GetLength(0);
        float cellSize = worldSize / cells;

        for (int x = 0; x < cells; x++)
        {
            for (int y = 0; y < cells; y++)
            {
                float slope = SlopeDegrees(heights, resolution, worldSize, heightScale, cellSize, x, y);
                var pos = new GridPos(x, y);
                grid.SetWalkable(pos, slope <= maxSlopeDegrees);

                // Up to double cost on the steepest walkable ground.
                grid.SetCost(pos, 1f + Math.Min(1f, slope / maxSlopeDegrees));
            }
        }

        return grid;
    }

    public IEnumerable<GridPos> Neighbours(GridPos pos)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                var next = new GridPos(pos.x + dx, pos.y + dy);
                if (!IsWalkable(next))
                {
                    continue;
                }

                // No cutting corners: a diagonal step needs both squares beside it to be free.
                bool diagonal = dx != 0 && dy != 0;
                if (diagonal && (!IsWalkable(new GridPos(pos.x + dx, pos.y)) || !IsWalkable(new GridPos(pos.x, pos.y + dy))))
                {
                    continue;
                }

                yield return next;
            }
        }
    }

    // Every square that can be reached from "from" (breadth-first search).
    public HashSet<GridPos> ReachableFrom(GridPos from)
    {
        var seen = new HashSet<GridPos>();
        if (!IsWalkable(from))
        {
            return seen;
        }

        var queue = new Queue<GridPos>();
        queue.Enqueue(from);
        seen.Add(from);
        while (queue.Count > 0)
        {
            GridPos current = queue.Dequeue();
            foreach (GridPos next in Neighbours(current))
            {
                if (seen.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return seen;
    }

    private static float SlopeDegrees(float[,] heights, int resolution, float worldSize, float heightScale, float cellSize, int cellX, int cellY)
    {
        // Compare the heights at the two sides of the square, in both directions, and take the steeper one.
        int x0 = SampleIndex(cellX, 0, resolution, worldSize, cellSize);
        int x1 = SampleIndex(cellX, 1, resolution, worldSize, cellSize);
        int y0 = SampleIndex(cellY, 0, resolution, worldSize, cellSize);
        int y1 = SampleIndex(cellY, 1, resolution, worldSize, cellSize);
        int midX = (x0 + x1) / 2;
        int midY = (y0 + y1) / 2;

        float riseX = Math.Abs(heights[midY, x1] - heights[midY, x0]) * heightScale;
        float riseY = Math.Abs(heights[y1, midX] - heights[y0, midX]) * heightScale;
        float rise = Math.Max(riseX, riseY);
        return (float)(Math.Atan2(rise, cellSize) * 180.0 / Math.PI);
    }

    // The height sample at the left (side 0) or right (side 1) edge of a square.
    private static int SampleIndex(int cell, int side, int resolution, float worldSize, float cellSize)
    {
        float meters = (cell + side) * cellSize;
        int index = (int)Math.Round(meters / worldSize * (resolution - 1));
        return Math.Max(0, Math.Min(resolution - 1, index));
    }
}

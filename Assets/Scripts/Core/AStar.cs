using System;
using System.Collections.Generic;

// A* path finding on a NavGrid. It finds the cheapest path, moving in eight directions.
// How it works: every square gets g = the real cost so far, and f = g + h, where h is a guess of the
// cost left (the "octile" distance, which never over-estimates, so the path is the cheapest one).
// The square with the smallest f is always expanded first, and the guess steers the search toward the goal.
public static class AStar
{
    private const float DiagonalCost = 1.41421356f;

    // The squares from start to goal (both included), or null when there is no path.
    public static List<GridPos> FindPath(NavGrid grid, GridPos start, GridPos goal)
    {
        if (!grid.IsWalkable(start) || !grid.IsWalkable(goal))
        {
            return null;
        }

        var open = new MinHeap<GridPos>();
        var cameFrom = new Dictionary<GridPos, GridPos>();
        var costSoFar = new Dictionary<GridPos, float> { [start] = 0f };
        var closed = new HashSet<GridPos>();
        open.Push(start, Heuristic(start, goal));

        while (open.Count > 0)
        {
            GridPos current = open.Pop();
            if (current.Equals(goal))
            {
                return Rebuild(cameFrom, start, goal);
            }

            // A square can be in the heap more than once (with an old, worse priority). Skip the stale copies.
            if (!closed.Add(current))
            {
                continue;
            }

            foreach (GridPos next in grid.Neighbours(current))
            {
                float step = (next.x != current.x && next.y != current.y) ? DiagonalCost : 1f;
                float newCost = costSoFar[current] + step * grid.Cost(next);
                if (!costSoFar.TryGetValue(next, out float oldCost) || newCost < oldCost)
                {
                    costSoFar[next] = newCost;
                    cameFrom[next] = current;
                    open.Push(next, newCost + Heuristic(next, goal));
                }
            }
        }

        return null;
    }

    // The total cost of a path, as the search counted it. Used by the tests.
    public static float PathCost(NavGrid grid, List<GridPos> path)
    {
        float total = 0f;
        for (int i = 1; i < path.Count; i++)
        {
            bool diagonal = path[i].x != path[i - 1].x && path[i].y != path[i - 1].y;
            total += (diagonal ? DiagonalCost : 1f) * grid.Cost(path[i]);
        }

        return total;
    }

    // Octile distance: the cost of the best path on an empty grid with every square costing 1.
    private static float Heuristic(GridPos a, GridPos b)
    {
        int dx = Math.Abs(a.x - b.x);
        int dy = Math.Abs(a.y - b.y);
        return Math.Max(dx, dy) + (DiagonalCost - 1f) * Math.Min(dx, dy);
    }

    private static List<GridPos> Rebuild(Dictionary<GridPos, GridPos> cameFrom, GridPos start, GridPos goal)
    {
        var path = new List<GridPos> { goal };
        GridPos current = goal;
        while (!current.Equals(start))
        {
            current = cameFrom[current];
            path.Add(current);
        }

        path.Reverse();
        return path;
    }
}

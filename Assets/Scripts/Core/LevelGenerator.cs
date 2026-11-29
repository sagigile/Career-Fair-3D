using System;
using System.Collections.Generic;

// Makes a random level for a walkable map. The same seed gives the same level.
// Steps: (1) the start is the walkable square nearest to the middle; (2) obstacles (trees and booths) are
// placed at random, but only where they do not cut the world in pieces; (3) the job board, the projects and
// the patrol routes are placed on squares the player can reach; (4) every target is checked with A*.
public static class LevelGenerator
{
    private const int MaxAttempts = 400;

    // Changes the grid: the obstacles become blocked squares.
    public static LevelPlan Generate(NavGrid grid, int seed, LevelSettings settings)
    {
        var random = new Random(seed);
        var plan = new LevelPlan { Seed = seed };

        plan.Start = NearestWalkable(grid, new GridPos(grid.Width / 2, grid.Height / 2));
        PlaceObstacles(grid, plan, random, settings);

        // Only squares that the player can really walk to are used for the targets.
        var reachable = new List<GridPos>(grid.ReachableFrom(plan.Start));
        reachable.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y)); // fixed order, so the seed decides

        plan.Board = Pick(reachable, random, pos => GridPos.Distance(pos, plan.Start) >= settings.minBoardDistance);
        for (int i = 0; i < settings.projectCount; i++)
        {
            GridPos project = Pick(reachable, random, pos =>
                GridPos.Distance(pos, plan.Start) > settings.safeRadius
                && GridPos.Distance(pos, plan.Board) > settings.safeRadius
                && AwayFrom(pos, plan.Projects, settings.minProjectDistance));
            plan.Projects.Add(project);
        }

        for (int i = 0; i < settings.chaserCount; i++)
        {
            var route = new List<GridPos>();
            for (int w = 0; w < settings.waypointsPerRoute; w++)
            {
                route.Add(Pick(reachable, random, pos => GridPos.Distance(pos, plan.Start) > settings.safeRadius * 2));
            }

            plan.PatrolRoutes.Add(route);
        }

        Verify(grid, plan);
        return plan;
    }

    public static GridPos NearestWalkable(NavGrid grid, GridPos around)
    {
        for (int radius = 0; radius < Math.Max(grid.Width, grid.Height); radius++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    var pos = new GridPos(around.x + dx, around.y + dy);
                    if (grid.IsWalkable(pos))
                    {
                        return pos;
                    }
                }
            }
        }

        throw new InvalidOperationException("The grid has no walkable square.");
    }

    private static void PlaceObstacles(NavGrid grid, LevelPlan plan, Random random, LevelSettings settings)
    {
        HashSet<GridPos> reachable = grid.ReachableFrom(plan.Start);
        int reachableCount = reachable.Count;
        int placed = 0;
        int attempts = 0;
        while (placed < settings.obstacleCount && attempts++ < MaxAttempts)
        {
            var pos = new GridPos(random.Next(grid.Width), random.Next(grid.Height));
            if (!reachable.Contains(pos) || !grid.IsWalkable(pos) || GridPos.Distance(pos, plan.Start) <= settings.safeRadius)
            {
                continue;
            }

            // Try it. Keep it only if exactly this one square disappears from the reachable world,
            // which means that no other square was cut off.
            grid.SetWalkable(pos, false);
            if (grid.ReachableFrom(plan.Start).Count != reachableCount - 1)
            {
                grid.SetWalkable(pos, true);
                continue;
            }

            reachableCount--;
            plan.Obstacles.Add(pos);
            placed++;
        }
    }

    // A random square that passes the test. If none does, the best choice is the farthest square, so a small map still works.
    private static GridPos Pick(List<GridPos> squares, Random random, Func<GridPos, bool> test)
    {
        for (int attempt = 0; attempt < MaxAttempts; attempt++)
        {
            GridPos pos = squares[random.Next(squares.Count)];
            if (test(pos))
            {
                return pos;
            }
        }

        foreach (GridPos pos in squares)
        {
            if (test(pos))
            {
                return pos;
            }
        }

        return squares[random.Next(squares.Count)];
    }

    private static bool AwayFrom(GridPos pos, List<GridPos> others, int distance)
    {
        foreach (GridPos other in others)
        {
            if (GridPos.Distance(pos, other) < distance)
            {
                return false;
            }
        }

        return true;
    }

    // Every target must be reachable from the start, and every route square from the next one on the route.
    private static void Verify(NavGrid grid, LevelPlan plan)
    {
        var targets = new List<GridPos>(plan.Projects) { plan.Board };
        foreach (GridPos target in targets)
        {
            if (AStar.FindPath(grid, plan.Start, target) == null)
            {
                throw new InvalidOperationException("The generator made a target that cannot be reached: " + target);
            }
        }

        foreach (List<GridPos> route in plan.PatrolRoutes)
        {
            for (int i = 0; i < route.Count; i++)
            {
                GridPos next = route[(i + 1) % route.Count];
                if (AStar.FindPath(grid, route[i], next) == null)
                {
                    throw new InvalidOperationException("A patrol route has two squares that are not connected.");
                }
            }
        }
    }
}

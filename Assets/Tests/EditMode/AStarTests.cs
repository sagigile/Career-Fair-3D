using System.Collections.Generic;
using NUnit.Framework;

public class AStarTests
{
    [Test]
    public void Finds_a_straight_path_on_an_empty_grid()
    {
        var grid = new NavGrid(10, 10);

        List<GridPos> path = AStar.FindPath(grid, new GridPos(0, 0), new GridPos(5, 0));

        Assert.AreEqual(6, path.Count);
        Assert.AreEqual(new GridPos(0, 0), path[0]);
        Assert.AreEqual(new GridPos(5, 0), path[path.Count - 1]);
    }

    [Test]
    public void Uses_diagonal_steps()
    {
        var grid = new NavGrid(10, 10);

        List<GridPos> path = AStar.FindPath(grid, new GridPos(0, 0), new GridPos(4, 4));

        Assert.AreEqual(5, path.Count);
    }

    [Test]
    public void Start_equals_goal_gives_a_path_of_one_square()
    {
        var grid = new NavGrid(5, 5);

        Assert.AreEqual(1, AStar.FindPath(grid, new GridPos(2, 2), new GridPos(2, 2)).Count);
    }

    [Test]
    public void Goes_around_a_wall()
    {
        var grid = new NavGrid(7, 7);
        for (int y = 0; y < 6; y++)
        {
            grid.SetWalkable(new GridPos(3, y), false); // a wall with a gap at the top (y = 6)
        }

        List<GridPos> path = AStar.FindPath(grid, new GridPos(0, 0), new GridPos(6, 0));

        Assert.IsNotNull(path);
        Assert.IsTrue(path.Contains(new GridPos(3, 6)), "the only way is through the gap");
        foreach (GridPos pos in path)
        {
            Assert.IsTrue(grid.IsWalkable(pos));
        }
    }

    [Test]
    public void Returns_null_when_there_is_no_way()
    {
        var grid = new NavGrid(7, 7);
        for (int y = 0; y < 7; y++)
        {
            grid.SetWalkable(new GridPos(3, y), false); // a complete wall
        }

        Assert.IsNull(AStar.FindPath(grid, new GridPos(0, 0), new GridPos(6, 0)));
    }

    [Test]
    public void Returns_null_when_the_goal_is_blocked()
    {
        var grid = new NavGrid(5, 5);
        grid.SetWalkable(new GridPos(4, 4), false);

        Assert.IsNull(AStar.FindPath(grid, new GridPos(0, 0), new GridPos(4, 4)));
    }

    [Test]
    public void Does_not_cut_corners_between_two_walls()
    {
        var grid = new NavGrid(3, 3);
        grid.SetWalkable(new GridPos(1, 0), false);
        grid.SetWalkable(new GridPos(0, 1), false);

        // (0,0) touches (1,1) only diagonally, between two blocked squares. That step is not allowed.
        Assert.IsNull(AStar.FindPath(grid, new GridPos(0, 0), new GridPos(1, 1)));
    }

    [Test]
    public void Prefers_cheap_ground_over_a_shorter_expensive_way()
    {
        var grid = new NavGrid(5, 3);
        for (int x = 1; x <= 3; x++)
        {
            grid.SetCost(new GridPos(x, 1), 10f); // a steep hill in the middle row
        }

        List<GridPos> path = AStar.FindPath(grid, new GridPos(0, 1), new GridPos(4, 1));

        Assert.IsFalse(path.Contains(new GridPos(2, 1)), "the path should go around the hill");
    }

    [Test]
    public void The_path_is_the_cheapest_one_found_by_brute_force()
    {
        // On a grid with random walls, A* must cost exactly as much as plain Dijkstra search.
        var random = new System.Random(3);
        for (int round = 0; round < 25; round++)
        {
            var grid = new NavGrid(12, 12);
            for (int i = 0; i < 30; i++)
            {
                var wall = new GridPos(random.Next(12), random.Next(12));
                if (!wall.Equals(new GridPos(0, 0)) && !wall.Equals(new GridPos(11, 11)))
                {
                    grid.SetWalkable(wall, false);
                }

                grid.SetCost(new GridPos(random.Next(12), random.Next(12)), 1f + (float)random.NextDouble() * 3f);
            }

            List<GridPos> path = AStar.FindPath(grid, new GridPos(0, 0), new GridPos(11, 11));
            float best = Dijkstra(grid, new GridPos(0, 0), new GridPos(11, 11));

            if (best < 0f)
            {
                Assert.IsNull(path);
            }
            else
            {
                Assert.AreEqual(best, AStar.PathCost(grid, path), 0.001f);
            }
        }
    }

    // A slow, simple reference: the cost of the cheapest path, or -1 when there is none.
    private static float Dijkstra(NavGrid grid, GridPos start, GridPos goal)
    {
        var distance = new Dictionary<GridPos, float> { [start] = 0f };
        var done = new HashSet<GridPos>();
        while (true)
        {
            GridPos? best = null;
            foreach (KeyValuePair<GridPos, float> entry in distance)
            {
                if (!done.Contains(entry.Key) && (best == null || entry.Value < distance[best.Value]))
                {
                    best = entry.Key;
                }
            }

            if (best == null)
            {
                return distance.TryGetValue(goal, out float found) ? found : -1f;
            }

            done.Add(best.Value);
            foreach (GridPos next in grid.Neighbours(best.Value))
            {
                bool diagonal = next.x != best.Value.x && next.y != best.Value.y;
                float cost = distance[best.Value] + (diagonal ? 1.41421356f : 1f) * grid.Cost(next);
                if (!distance.TryGetValue(next, out float old) || cost < old)
                {
                    distance[next] = cost;
                }
            }
        }
    }
}

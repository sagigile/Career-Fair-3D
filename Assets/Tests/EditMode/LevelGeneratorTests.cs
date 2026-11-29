using System.Collections.Generic;
using NUnit.Framework;

public class LevelGeneratorTests
{
    private static NavGrid OpenGrid()
    {
        return new NavGrid(50, 50);
    }

    [Test]
    public void The_same_seed_gives_the_same_level()
    {
        LevelPlan a = LevelGenerator.Generate(OpenGrid(), 123, new LevelSettings());
        LevelPlan b = LevelGenerator.Generate(OpenGrid(), 123, new LevelSettings());

        Assert.AreEqual(a.Start, b.Start);
        Assert.AreEqual(a.Board, b.Board);
        CollectionAssert.AreEqual(a.Projects, b.Projects);
        CollectionAssert.AreEqual(a.Obstacles, b.Obstacles);
    }

    [Test]
    public void Different_seeds_give_different_levels()
    {
        LevelPlan a = LevelGenerator.Generate(OpenGrid(), 1, new LevelSettings());
        LevelPlan b = LevelGenerator.Generate(OpenGrid(), 2, new LevelSettings());

        CollectionAssert.AreNotEqual(a.Projects, b.Projects);
    }

    [Test]
    public void The_level_has_the_requested_number_of_things()
    {
        var settings = new LevelSettings { projectCount = 6, chaserCount = 2, waypointsPerRoute = 4, obstacleCount = 40 };

        LevelPlan plan = LevelGenerator.Generate(OpenGrid(), 5, settings);

        Assert.AreEqual(6, plan.Projects.Count);
        Assert.AreEqual(2, plan.PatrolRoutes.Count);
        Assert.AreEqual(4, plan.PatrolRoutes[0].Count);
        Assert.AreEqual(40, plan.Obstacles.Count);
    }

    [Test]
    public void Every_target_can_be_reached_from_the_start_for_many_seeds()
    {
        for (int seed = 1; seed <= 40; seed++)
        {
            NavGrid grid = OpenGrid();
            LevelPlan plan = LevelGenerator.Generate(grid, seed, new LevelSettings());

            Assert.IsNotNull(AStar.FindPath(grid, plan.Start, plan.Board), "board, seed " + seed);
            foreach (GridPos project in plan.Projects)
            {
                Assert.IsNotNull(AStar.FindPath(grid, plan.Start, project), "project, seed " + seed);
            }
        }
    }

    [Test]
    public void Obstacles_are_blocked_and_never_on_a_target()
    {
        NavGrid grid = OpenGrid();

        LevelPlan plan = LevelGenerator.Generate(grid, 9, new LevelSettings());

        foreach (GridPos obstacle in plan.Obstacles)
        {
            Assert.IsFalse(grid.IsWalkable(obstacle));
            Assert.AreNotEqual(plan.Board, obstacle);
            CollectionAssert.DoesNotContain(plan.Projects, obstacle);
        }
    }

    [Test]
    public void Obstacles_never_cut_the_world_in_pieces()
    {
        NavGrid grid = OpenGrid();
        int before = grid.Width * grid.Height;

        LevelPlan plan = LevelGenerator.Generate(grid, 11, new LevelSettings { obstacleCount = 300 });

        Assert.AreEqual(before - plan.Obstacles.Count, grid.ReachableFrom(plan.Start).Count);
    }

    [Test]
    public void Nothing_is_placed_next_to_the_start()
    {
        var settings = new LevelSettings();

        LevelPlan plan = LevelGenerator.Generate(OpenGrid(), 4, settings);

        foreach (GridPos obstacle in plan.Obstacles)
        {
            Assert.Greater(GridPos.Distance(obstacle, plan.Start), settings.safeRadius);
        }

        foreach (GridPos project in plan.Projects)
        {
            Assert.Greater(GridPos.Distance(project, plan.Start), settings.safeRadius);
        }
    }

    [Test]
    public void The_board_is_far_from_the_start()
    {
        var settings = new LevelSettings();

        LevelPlan plan = LevelGenerator.Generate(OpenGrid(), 8, settings);

        Assert.GreaterOrEqual(GridPos.Distance(plan.Board, plan.Start), settings.minBoardDistance);
    }

    [Test]
    public void The_start_is_a_walkable_square_even_when_the_middle_is_blocked()
    {
        var grid = OpenGrid();
        grid.SetWalkable(new GridPos(25, 25), false);

        GridPos start = LevelGenerator.NearestWalkable(grid, new GridPos(25, 25));

        Assert.IsTrue(grid.IsWalkable(start));
        Assert.LessOrEqual(GridPos.Distance(start, new GridPos(25, 25)), 1.5f);
    }

    [Test]
    public void Works_on_a_real_height_map()
    {
        float[,] heights = HeightMap.Generate(129, 42, 3f, 4, 0.2f);
        NavGrid grid = NavGrid.FromHeights(heights, 120f, 16f, 60, 30f);

        LevelPlan plan = LevelGenerator.Generate(grid, 42, new LevelSettings());

        Assert.IsNotNull(AStar.FindPath(grid, plan.Start, plan.Board));
        var targets = new List<GridPos>(plan.Projects);
        foreach (GridPos target in targets)
        {
            Assert.IsTrue(grid.IsWalkable(target));
        }
    }
}

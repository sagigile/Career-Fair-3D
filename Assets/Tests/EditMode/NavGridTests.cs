using System;
using NUnit.Framework;

public class NavGridTests
{
    [Test]
    public void A_new_grid_is_all_walkable()
    {
        var grid = new NavGrid(4, 3);

        Assert.AreEqual(4, grid.Width);
        Assert.AreEqual(3, grid.Height);
        Assert.IsTrue(grid.IsWalkable(new GridPos(3, 2)));
    }

    [Test]
    public void Squares_outside_are_not_walkable()
    {
        var grid = new NavGrid(4, 4);

        Assert.IsFalse(grid.IsWalkable(new GridPos(-1, 0)));
        Assert.IsFalse(grid.IsWalkable(new GridPos(0, 4)));
    }

    [Test]
    public void An_empty_grid_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new NavGrid(0, 5));
    }

    [Test]
    public void Flat_ground_is_all_walkable()
    {
        var heights = new float[65, 65]; // all zero

        NavGrid grid = NavGrid.FromHeights(heights, 100f, 20f, 20, 30f);

        Assert.AreEqual(400, grid.ReachableFrom(new GridPos(0, 0)).Count);
    }

    [Test]
    public void A_steep_cliff_is_blocked()
    {
        // The left half is low, the right half is 1.0 high: a vertical step in the middle.
        var heights = new float[65, 65];
        for (int row = 0; row < 65; row++)
        {
            for (int column = 32; column < 65; column++)
            {
                heights[row, column] = 1f;
            }
        }

        NavGrid grid = NavGrid.FromHeights(heights, 100f, 20f, 20, 30f);

        Assert.IsTrue(grid.IsWalkable(new GridPos(2, 10)));
        Assert.IsTrue(grid.IsWalkable(new GridPos(17, 10)));
        Assert.IsFalse(grid.IsWalkable(new GridPos(9, 10)), "the square at the foot of the cliff must be blocked");
    }

    [Test]
    public void Gentle_slopes_cost_more_than_flat_ground()
    {
        // A slope that rises 4 m over 100 m: gentle, so it is walkable, but not free.
        var heights = new float[65, 65];
        for (int row = 0; row < 65; row++)
        {
            for (int column = 0; column < 65; column++)
            {
                heights[row, column] = column / 64f * 0.2f;
            }
        }

        NavGrid grid = NavGrid.FromHeights(heights, 100f, 20f, 20, 30f);

        Assert.IsTrue(grid.IsWalkable(new GridPos(10, 10)));
        Assert.Greater(grid.Cost(new GridPos(10, 10)), 1f);
    }

    [Test]
    public void Reachable_squares_stop_at_walls()
    {
        var grid = new NavGrid(5, 5);
        for (int y = 0; y < 5; y++)
        {
            grid.SetWalkable(new GridPos(2, y), false);
        }

        Assert.AreEqual(10, grid.ReachableFrom(new GridPos(0, 0)).Count);
    }

    [Test]
    public void Neighbours_of_a_corner_square_are_three()
    {
        var grid = new NavGrid(5, 5);

        Assert.AreEqual(3, new System.Collections.Generic.List<GridPos>(grid.Neighbours(new GridPos(0, 0))).Count);
    }
}

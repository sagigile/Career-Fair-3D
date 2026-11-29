using NUnit.Framework;
using UnityEngine;

public class WorldMapperTests
{
    [Test]
    public void The_middle_of_the_first_square_is_near_the_corner()
    {
        var mapper = new WorldMapper(100f, 50); // squares of 2 m

        Vector3 world = mapper.ToWorld(new GridPos(0, 0));

        Assert.AreEqual(-49f, world.x, 0.0001f);
        Assert.AreEqual(-49f, world.z, 0.0001f);
    }

    [Test]
    public void Going_to_the_world_and_back_gives_the_same_square()
    {
        var mapper = new WorldMapper(120f, 60);

        for (int x = 0; x < 60; x += 7)
        {
            for (int y = 0; y < 60; y += 11)
            {
                var pos = new GridPos(x, y);
                Assert.AreEqual(pos, mapper.ToGrid(mapper.ToWorld(pos)));
            }
        }
    }

    [Test]
    public void Points_outside_are_clamped_to_the_edge()
    {
        var mapper = new WorldMapper(100f, 50);

        Assert.AreEqual(new GridPos(0, 49), mapper.ToGrid(new Vector3(-500f, 0f, 500f)));
    }

    [Test]
    public void The_cell_size_is_the_world_size_divided_by_the_cells()
    {
        Assert.AreEqual(2f, new WorldMapper(100f, 50).CellSize, 0.0001f);
    }
}

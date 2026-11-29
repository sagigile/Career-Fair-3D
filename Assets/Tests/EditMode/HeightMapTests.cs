using NUnit.Framework;

public class HeightMapTests
{
    [Test]
    public void The_same_seed_gives_the_same_land()
    {
        float[,] a = HeightMap.Generate(65, 5, 3f, 4, 0.2f);
        float[,] b = HeightMap.Generate(65, 5, 3f, 4, 0.2f);

        Assert.AreEqual(a[10, 20], b[10, 20]);
        Assert.AreEqual(a[64, 64], b[64, 64]);
    }

    [Test]
    public void Different_seeds_give_different_land()
    {
        float[,] a = HeightMap.Generate(65, 5, 3f, 4, 0.2f);
        float[,] b = HeightMap.Generate(65, 6, 3f, 4, 0.2f);

        Assert.AreNotEqual(a[32, 32], b[32, 32]);
    }

    [Test]
    public void All_heights_are_between_0_and_1_and_both_ends_are_used()
    {
        float[,] heights = HeightMap.Generate(65, 9, 3f, 4, 0.2f);

        float lowest = float.MaxValue;
        float highest = float.MinValue;
        foreach (float height in heights)
        {
            Assert.That(height, Is.InRange(0f, 1f));
            lowest = System.Math.Min(lowest, height);
            highest = System.Math.Max(highest, height);
        }

        Assert.AreEqual(0f, lowest, 0.0001f);
        Assert.AreEqual(1f, highest, 0.0001f);
    }

    [Test]
    public void The_edge_is_higher_than_the_middle()
    {
        float edgeTotal = 0f;
        float middleTotal = 0f;
        for (int seed = 1; seed <= 10; seed++)
        {
            float[,] heights = HeightMap.Generate(65, seed, 3f, 4, 0.2f);
            edgeTotal += heights[0, 32] + heights[64, 32] + heights[32, 0] + heights[32, 64];
            middleTotal += heights[32, 32] * 4f;
        }

        Assert.Greater(edgeTotal, middleTotal);
    }

    [Test]
    public void The_size_is_as_requested()
    {
        float[,] heights = HeightMap.Generate(33, 1, 3f, 2, 0.2f);

        Assert.AreEqual(33, heights.GetLength(0));
        Assert.AreEqual(33, heights.GetLength(1));
    }
}

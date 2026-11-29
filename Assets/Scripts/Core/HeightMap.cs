using System;

// Makes the shape of the land: hills from layers of Perlin noise, with high mountains around the edge
// that act as a natural wall. The same seed always gives the same land.
public static class HeightMap
{
    // Returns heights from 0 to 1, indexed [row, column]. resolution is 2^n + 1, as Unity terrains need.
    public static float[,] Generate(int resolution, int seed, float frequency, int octaves, float edgeWidth)
    {
        var heights = new float[resolution, resolution];
        var random = new Random(seed);
        float offsetX = (float)random.NextDouble() * 1000f;
        float offsetY = (float)random.NextDouble() * 1000f;

        float highest = float.MinValue;
        float lowest = float.MaxValue;
        for (int row = 0; row < resolution; row++)
        {
            for (int column = 0; column < resolution; column++)
            {
                float u = column / (float)(resolution - 1);
                float v = row / (float)(resolution - 1);
                float height = FractalNoise(u * frequency + offsetX, v * frequency + offsetY, octaves);

                // Toward the edge the land rises (a ring of mountains).
                float edge = Math.Min(Math.Min(u, 1f - u), Math.Min(v, 1f - v));
                float ring = edge >= edgeWidth ? 0f : 1f - edge / edgeWidth;
                height += ring * ring * 2f;

                heights[row, column] = height;
                highest = Math.Max(highest, height);
                lowest = Math.Min(lowest, height);
            }
        }

        // Stretch to exactly 0..1.
        float range = Math.Max(0.0001f, highest - lowest);
        for (int row = 0; row < resolution; row++)
        {
            for (int column = 0; column < resolution; column++)
            {
                heights[row, column] = (heights[row, column] - lowest) / range;
            }
        }

        return heights;
    }

    private static float FractalNoise(float x, float y, int octaves)
    {
        float total = 0f;
        float amplitude = 1f;
        float frequency = 1f;
        for (int i = 0; i < octaves; i++)
        {
            total += UnityEngine.Mathf.PerlinNoise(x * frequency, y * frequency) * amplitude;
            amplitude *= 0.5f;
            frequency *= 2f;
        }

        return total;
    }
}

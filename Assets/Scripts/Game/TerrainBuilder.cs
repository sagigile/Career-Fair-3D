using UnityEngine;

// Turns a height map into a Unity Terrain: the shape, the colours (grass on flat ground, rock on steep
// ground, sand low down) and the collider. The textures are made in code, so the game needs no art files.
public static class TerrainBuilder
{
    private const int AlphamapResolution = 256;
    private const float RockStartDegrees = 22f;
    private const float RockBlendDegrees = 12f;
    private const float SandHeight = 0.18f;
    private const float SandBlend = 0.06f;

    public static Terrain Build(float[,] heights, WorldSettings world, Material terrainMaterial)
    {
        var data = new TerrainData();
        data.heightmapResolution = heights.GetLength(0); // set first: changing it resets the size
        data.size = new Vector3(world.worldSize, world.terrainHeight, world.worldSize);
        data.SetHeights(0, 0, heights);
        data.terrainLayers = new[]
        {
            MakeLayer(new Color(0.22f, 0.5f, 0.2f), new Color(0.32f, 0.62f, 0.25f)),   // 0 grass
            MakeLayer(new Color(0.42f, 0.4f, 0.38f), new Color(0.6f, 0.57f, 0.52f)),   // 1 rock
            MakeLayer(new Color(0.75f, 0.68f, 0.45f), new Color(0.85f, 0.78f, 0.55f)), // 2 sand
        };
        Paint(data, world);

        GameObject go = Terrain.CreateTerrainGameObject(data);
        go.name = "Terrain";
        go.transform.position = new Vector3(-world.worldSize / 2f, 0f, -world.worldSize / 2f);

        var terrain = go.GetComponent<Terrain>();
        if (terrainMaterial != null)
        {
            terrain.materialTemplate = terrainMaterial;
        }

        return terrain;
    }

    private static void Paint(TerrainData data, WorldSettings world)
    {
        data.alphamapResolution = AlphamapResolution;
        var map = new float[AlphamapResolution, AlphamapResolution, 3];
        for (int y = 0; y < AlphamapResolution; y++)
        {
            for (int x = 0; x < AlphamapResolution; x++)
            {
                float u = x / (AlphamapResolution - 1f);
                float v = y / (AlphamapResolution - 1f);
                float height = data.GetInterpolatedHeight(u, v) / world.terrainHeight;
                float steepness = data.GetSteepness(u, v);

                float rock = Mathf.Clamp01((steepness - RockStartDegrees) / RockBlendDegrees);
                float sand = Mathf.Clamp01((SandHeight - height) / SandBlend) * (1f - rock);
                map[y, x, 0] = 1f - rock - sand;
                map[y, x, 1] = rock;
                map[y, x, 2] = sand;
            }
        }

        data.SetAlphamaps(0, 0, map);
    }

    // A small noisy texture between two colours.
    private static TerrainLayer MakeLayer(Color a, Color b)
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
        texture.wrapMode = TextureWrapMode.Repeat;
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float noise = Mathf.PerlinNoise(x * 0.18f, y * 0.18f) * 0.7f + Random.value * 0.3f;
                pixels[y * size + x] = Color.Lerp(a, b, noise);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        // Without these two flat maps the lit terrain shader falls back to defaults that look like wet metal.
        return new TerrainLayer
        {
            diffuseTexture = texture,
            normalMapTexture = FlatTexture(new Color(0.5f, 0.5f, 1f, 1f)),
            maskMapTexture = FlatTexture(new Color(0f, 1f, 0.5f, 0f)), // metallic, occlusion, height, smoothness
            metallic = 0f,
            smoothness = 0f,
            tileSize = new Vector2(8f, 8f),
        };
    }

    private static Texture2D FlatTexture(Color color)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
        texture.SetPixels(new[] { color, color, color, color });
        texture.Apply();
        return texture;
    }
}

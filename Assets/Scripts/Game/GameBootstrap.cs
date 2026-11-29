using System.Collections.Generic;
using UnityEngine;

// Builds the whole level when the game starts, and builds a new one when the player asks.
// Steps: land (HeightMap) -> terrain -> walkable map (NavGrid) -> level plan (LevelGenerator) -> objects.
// R makes a new random level. Enter plays the same level again.
public class GameBootstrap : MonoBehaviour
{
    private const string LitMaterial = "Materials/Lit";
    private const string TerrainMaterial = "Materials/TerrainLit";
    private const string UnlitMaterial = "Materials/Unlit";
    private const float PickupRadius = 1.8f;
    private const float BoardRadius = 3f;
    private const float PlayerDropHeight = 1f;

    [SerializeField] private WorldSettings world = new WorldSettings();
    [SerializeField] private LevelSettings level = new LevelSettings();
    [SerializeField] private ChaserSettings chasers = new ChaserSettings();

    [SerializeField, Tooltip("0 = a new random level every time.")]
    private int fixedSeed;

    private GameObject worldRoot;
    private GameSession3D session;
    private GameHud hud;
    private ThirdPersonCamera cameraRig;
    private int currentSeed;
    private Material lit;
    private Material terrainMaterial;
    private Material unlit;

    private void Start()
    {
        lit = Resources.Load<Material>(LitMaterial);
        terrainMaterial = Resources.Load<Material>(TerrainMaterial);
        unlit = Resources.Load<Material>(UnlitMaterial);

        MakeSun();

        session = gameObject.AddComponent<GameSession3D>();
        hud = gameObject.AddComponent<GameHud>();
        hud.Setup(session);

        Camera camera = Camera.main;
        camera.orthographic = false; // the default scene camera may be orthographic
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 600f;
        cameraRig = camera.gameObject.AddComponent<ThirdPersonCamera>();

        Build(fixedSeed != 0 ? fixedSeed : NewSeed());
    }

    // The scene has no light of its own, so the game adds a sun and a soft sky colour.
    private static void MakeSun()
    {
        var sun = new GameObject("Sun");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.96f, 0.86f);
        light.intensity = 1.2f;
        light.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.7f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Build(NewSeed());
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            Build(currentSeed);
        }
    }

    private static int NewSeed()
    {
        return Random.Range(1, 100000);
    }

    private void Build(int seed)
    {
        if (worldRoot != null)
        {
            // The terrain data is not destroyed together with the terrain object.
            Terrain old = worldRoot.GetComponentInChildren<Terrain>();
            if (old != null)
            {
                Destroy(old.terrainData);
            }

            Destroy(worldRoot);
        }

        currentSeed = seed;
        worldRoot = new GameObject("World");

        // The land and its walkable map.
        float[,] heights = HeightMap.Generate(world.heightmapResolution, seed, world.noiseFrequency, world.noiseOctaves, world.mountainRing);
        Terrain terrain = TerrainBuilder.Build(heights, world, terrainMaterial);
        terrain.transform.SetParent(worldRoot.transform);
        NavGrid grid = NavGrid.FromHeights(heights, world.worldSize, world.terrainHeight, world.gridCells, world.maxSlope);
        var mapper = new WorldMapper(world.worldSize, world.gridCells);

        // The plan decides where everything is. It blocks the squares of the obstacles in the grid.
        LevelPlan plan = LevelGenerator.Generate(grid, seed, level);

        session.Begin(level.projectCount, world.roundSeconds, seed);
        Transform parent = worldRoot.transform;

        Vector3 Ground(GridPos cell)
        {
            Vector3 point = mapper.ToWorld(cell);
            point.y = terrain.SampleHeight(point) + terrain.transform.position.y;
            return point;
        }

        for (int i = 0; i < plan.Obstacles.Count; i++)
        {
            Vector3 point = Ground(plan.Obstacles[i]);
            if (i % 3 == 0)
            {
                Props.CreateBooth(parent, point, mapper.CellSize, lit);
            }
            else
            {
                Props.CreateTree(parent, point, mapper.CellSize, lit);
            }
        }

        GameObject player = Props.CreatePlayer(Ground(plan.Start) + Vector3.up * PlayerDropHeight, lit);
        player.transform.SetParent(parent);
        var controller = player.AddComponent<PlayerController>();
        controller.CameraTransform = cameraRig.transform;
        controller.Ground = terrain;
        controller.AreaHalfSize = world.worldSize / 2f - mapper.CellSize;
        controller.RespawnPoint = Ground(plan.Start) + Vector3.up * PlayerDropHeight;
        controller.Teleport(controller.RespawnPoint);

        cameraRig.Target = player.transform;
        cameraRig.Ground = terrain;
        Vector3 toBoard = mapper.ToWorld(plan.Board) - mapper.ToWorld(plan.Start);
        cameraRig.SetYaw(Mathf.Atan2(toBoard.x, toBoard.z) * Mathf.Rad2Deg);

        foreach (GridPos cell in plan.Projects)
        {
            GameObject project = Props.CreateProject(parent, Ground(cell), lit);
            var pickup = project.AddComponent<Pickup>();
            pickup.Setup(player.transform, PickupRadius, false);
            pickup.Reached += session.CollectProject;
        }

        GameObject board = Props.CreateBoard(parent, Ground(plan.Board), lit);
        var boardPickup = board.AddComponent<Pickup>();
        boardPickup.Setup(player.transform, BoardRadius, true);
        boardPickup.Reached += session.ReachBoard;

        foreach (List<GridPos> route in plan.PatrolRoutes)
        {
            GameObject body = Props.CreateChaser(parent, Ground(route[0]), lit);
            body.AddComponent<Chaser>().Setup(chasers, grid, mapper, terrain, player.transform, route, session);
        }

        var hint = new GameObject("Route Hint").AddComponent<RouteHint>();
        hint.transform.SetParent(parent);
        hint.Setup(grid, mapper, terrain, player.transform, plan.Board, unlit);
    }

    private void LateUpdate()
    {
        // The player stops when the round is over.
        if (worldRoot == null || session.Rules == null)
        {
            return;
        }

        PlayerController controller = worldRoot.GetComponentInChildren<PlayerController>();
        if (controller != null)
        {
            controller.CanMove = session.Rules.Status == GameStatus.Playing;
        }
    }
}

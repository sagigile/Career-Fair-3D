using System.Collections.Generic;
using UnityEngine;

// Shows the A* path from the player to the job board as a line on the ground. Hold H to see it.
// It is the same path finder that the distractions use, so players can see what it does.
[RequireComponent(typeof(LineRenderer))]
public class RouteHint : MonoBehaviour
{
    private const float LiftAboveGround = 0.6f;
    private const float RefreshSeconds = 0.25f;

    private LineRenderer line;
    private NavGrid grid;
    private WorldMapper mapper;
    private Terrain ground;
    private Transform player;
    private GridPos board;
    private float timer;

    public void Setup(NavGrid navGrid, WorldMapper worldMapper, Terrain terrain, Transform playerTransform, GridPos boardCell, Material material)
    {
        grid = navGrid;
        mapper = worldMapper;
        ground = terrain;
        player = playerTransform;
        board = boardCell;

        line = GetComponent<LineRenderer>();
        line.material = material;
        line.startColor = new Color(1f, 0.9f, 0.2f);
        line.endColor = new Color(1f, 0.9f, 0.2f);
        line.startWidth = 0.35f;
        line.endWidth = 0.35f;
        line.positionCount = 0;
    }

    private void Update()
    {
        if (grid == null)
        {
            return;
        }

        if (!Input.GetKey(KeyCode.H))
        {
            line.positionCount = 0;
            timer = 0f;
            return;
        }

        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return;
        }

        timer = RefreshSeconds;
        GridPos start = LevelGenerator.NearestWalkable(grid, mapper.ToGrid(player.position));
        List<GridPos> path = AStar.FindPath(grid, start, board);
        if (path == null)
        {
            line.positionCount = 0;
            return;
        }

        line.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 point = mapper.ToWorld(path[i]);
            point.y = ground.SampleHeight(point) + ground.transform.position.y + LiftAboveGround;
            line.SetPosition(i, point);
        }
    }
}

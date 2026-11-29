using System.Collections.Generic;
using UnityEngine;

// A distraction that walks around and chases the player. It uses a state machine for what it does
// (Patrol, Chase, Search, Cooldown), ChaserBrain for deciding when to change state, and A* to find its way.
public class Chaser : MonoBehaviour
{
    private const float WaypointReachedDistance = 0.4f;
    private const float HoverHeight = 0.1f;

    private readonly StateMachine<ChaserState> machine = new StateMachine<ChaserState>();
    private readonly List<Vector3> path = new List<Vector3>();

    private ChaserSettings settings;
    private NavGrid grid;
    private WorldMapper mapper;
    private Terrain ground;
    private Transform player;
    private List<GridPos> route;
    private GameSession3D session;
    private Renderer bodyRenderer;
    private int routeIndex;
    private int pathIndex;
    private float repathTimer;
    private Color normalColor;

    public ChaserState State => machine.Current;

    public void Setup(ChaserSettings chaserSettings, NavGrid navGrid, WorldMapper worldMapper, Terrain terrain,
                      Transform playerTransform, List<GridPos> patrolRoute, GameSession3D gameSession)
    {
        settings = chaserSettings;
        grid = navGrid;
        mapper = worldMapper;
        ground = terrain;
        player = playerTransform;
        route = patrolRoute;
        session = gameSession;

        bodyRenderer = GetComponentInChildren<Renderer>();
        normalColor = bodyRenderer.material.color;

        machine.Add(ChaserState.Patrol, new DelegateState(EnterPatrol, TickPatrol));
        machine.Add(ChaserState.Chase, new DelegateState(EnterChase, TickChase));
        machine.Add(ChaserState.Search, new DelegateState(EnterSearch, TickSearch));
        machine.Add(ChaserState.Cooldown, new DelegateState(EnterCooldown, null, ExitCooldown));
        machine.Changed += OnStateChanged;
        machine.Start(ChaserState.Patrol);
    }

    private void Update()
    {
        if (machine == null || !machine.HasState || session.Rules.Status != GameStatus.Playing)
        {
            return;
        }

        ChaserState next = ChaserBrain.Next(machine.Current, FlatDistanceToPlayer(), machine.TimeInState, settings);
        machine.ChangeTo(next);
        machine.Tick(Time.deltaTime);
    }

    private float FlatDistanceToPlayer()
    {
        Vector3 offset = player.position - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    // ---------- the states ----------

    private void EnterPatrol()
    {
        PlanTo(route[routeIndex]);
    }

    private void TickPatrol(float deltaTime)
    {
        if (Follow(settings.patrolSpeed, deltaTime))
        {
            routeIndex = (routeIndex + 1) % route.Count;
            PlanTo(route[routeIndex]);
        }
    }

    private void EnterChase()
    {
        repathTimer = 0f;
    }

    private void TickChase(float deltaTime)
    {
        // The player moves, so the path to the player is planned again from time to time.
        repathTimer -= deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = settings.repathSeconds;
            PlanTo(mapper.ToGrid(player.position));
        }

        Follow(settings.chaseSpeed, deltaTime);
    }

    private void EnterSearch()
    {
        // Go to the square where the player was last seen. The brain ends the search after a while.
        PlanTo(mapper.ToGrid(player.position));
    }

    private void TickSearch(float deltaTime)
    {
        Follow(settings.patrolSpeed, deltaTime);
    }

    private void EnterCooldown()
    {
        path.Clear();
        SetColor(Color.gray);
    }

    private void ExitCooldown()
    {
        SetColor(normalColor);
    }

    private void OnStateChanged(ChaserState oldState, ChaserState newState)
    {
        if (oldState == ChaserState.Chase && newState == ChaserState.Cooldown)
        {
            session.PenalizeCaught(settings.timePenalty);
        }
    }

    // ---------- movement ----------

    private void PlanTo(GridPos goal)
    {
        GridPos start = LevelGenerator.NearestWalkable(grid, mapper.ToGrid(transform.position));
        GridPos target = LevelGenerator.NearestWalkable(grid, goal);
        List<GridPos> cells = AStar.FindPath(grid, start, target);

        path.Clear();
        pathIndex = 0;
        if (cells == null)
        {
            return;
        }

        foreach (GridPos cell in cells)
        {
            path.Add(mapper.ToWorld(cell));
        }
    }

    // Moves toward the next square of the path. Returns true when the path is finished.
    private bool Follow(float speed, float deltaTime)
    {
        if (pathIndex >= path.Count)
        {
            return true;
        }

        Vector3 target = path[pathIndex];
        Vector3 position = transform.position;
        Vector3 flatOffset = new Vector3(target.x - position.x, 0f, target.z - position.z);
        if (flatOffset.magnitude <= WaypointReachedDistance)
        {
            pathIndex++;
            return pathIndex >= path.Count;
        }

        Vector3 step = flatOffset.normalized * speed * deltaTime;
        position.x += step.x;
        position.z += step.z;
        position.y = ground.SampleHeight(position) + ground.transform.position.y + HoverHeight;
        transform.position = position;
        return false;
    }

    private void SetColor(Color color)
    {
        bodyRenderer.material.color = color;
    }
}

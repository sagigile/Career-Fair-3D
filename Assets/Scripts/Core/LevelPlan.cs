using System.Collections.Generic;

// What a generated level contains, as grid squares. The game turns it into objects.
public class LevelPlan
{
    public int Seed;
    public GridPos Start;
    public GridPos Board;
    public List<GridPos> Projects = new List<GridPos>();
    public List<GridPos> Obstacles = new List<GridPos>();

    // For every chaser, the squares it walks between.
    public List<List<GridPos>> PatrolRoutes = new List<List<GridPos>>();
}

// How many things the generator puts in the level.
[System.Serializable]
public class LevelSettings
{
    public int projectCount = 5;
    public int chaserCount = 3;
    public int waypointsPerRoute = 3;
    public int obstacleCount = 70;

    [UnityEngine.Tooltip("Squares. Projects stay at least this far from each other.")]
    public int minProjectDistance = 8;

    [UnityEngine.Tooltip("Squares. The job board is at least this far from the start.")]
    public int minBoardDistance = 20;

    [UnityEngine.Tooltip("Squares around the start where nothing is placed.")]
    public int safeRadius = 4;
}

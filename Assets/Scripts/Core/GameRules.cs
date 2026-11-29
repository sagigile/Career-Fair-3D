using System;

public enum GameStatus
{
    Playing,
    Won,
    Lost,
}

// The rules of one round, without any Unity object: collect all the projects, then reach the job board
// before the time runs out. Being caught by a distraction costs time.
public class GameRules
{
    public GameRules(int projectsNeeded, float seconds)
    {
        ProjectsNeeded = projectsNeeded;
        TimeLeft = seconds;
    }

    public int ProjectsNeeded { get; }

    public int Projects { get; private set; }

    public float TimeLeft { get; private set; }

    public GameStatus Status { get; private set; } = GameStatus.Playing;

    public bool HasAllProjects => Projects >= ProjectsNeeded;

    public void Tick(float deltaTime)
    {
        if (Status != GameStatus.Playing)
        {
            return;
        }

        TimeLeft = Math.Max(0f, TimeLeft - deltaTime);
        if (TimeLeft <= 0f)
        {
            Status = GameStatus.Lost;
        }
    }

    public void CollectProject()
    {
        if (Status == GameStatus.Playing)
        {
            Projects++;
        }
    }

    public void Penalize(float seconds)
    {
        Tick(seconds);
    }

    // The player reached the job board. It works only when all the projects are collected.
    public bool TryFinish()
    {
        if (Status != GameStatus.Playing || !HasAllProjects)
        {
            return false;
        }

        Status = GameStatus.Won;
        return true;
    }
}

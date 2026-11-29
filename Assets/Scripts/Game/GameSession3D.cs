using UnityEngine;

// Connects the rules of the round (GameRules) to the game: it advances the clock and keeps the message
// that the player sees. Everything else asks it, or tells it what happened.
public class GameSession3D : MonoBehaviour
{
    private const float MessageSeconds = 3f;

    private float messageTimer;

    public GameRules Rules { get; private set; }

    public string Message { get; private set; } = "";

    public int Seed { get; private set; }

    public void Begin(int projectsNeeded, float seconds, int seed)
    {
        Rules = new GameRules(projectsNeeded, seconds);
        Seed = seed;
        Say("Collect " + projectsNeeded + " projects, then reach the job board.");
    }

    private void Update()
    {
        if (Rules == null)
        {
            return;
        }

        Rules.Tick(Time.deltaTime);
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f)
            {
                Message = "";
            }
        }
    }

    public void CollectProject()
    {
        Rules.CollectProject();
        Say(Rules.HasAllProjects
            ? "All projects collected! Go to the job board."
            : "Project " + Rules.Projects + " of " + Rules.ProjectsNeeded + ".");
    }

    public void PenalizeCaught(float seconds)
    {
        Rules.Penalize(seconds);
        Say("A distraction caught you! -" + Mathf.RoundToInt(seconds) + " seconds.");
    }

    public void ReachBoard()
    {
        if (Rules.Status != GameStatus.Playing)
        {
            return;
        }

        if (!Rules.TryFinish())
        {
            Say("You need " + (Rules.ProjectsNeeded - Rules.Projects) + " more project(s) first.");
        }
    }

    private void Say(string text)
    {
        Message = text;
        messageTimer = MessageSeconds;
    }
}

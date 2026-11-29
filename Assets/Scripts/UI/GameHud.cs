using UnityEngine;
using UnityEngine.UI;

// The text on the screen: time, projects, the level seed, messages, the controls, and the end screen.
// It only reads the GameSession3D. The game never calls it.
public class GameHud : MonoBehaviour
{
    private GameSession3D session;
    private Text statusText;
    private Text messageText;
    private Text endText;
    private GameObject endPanel;
    private int shownSeconds = -1;

    public void Setup(GameSession3D gameSession)
    {
        session = gameSession;

        Canvas canvas = UIBuilder.CreateCanvas("HUD", 0);
        Transform t = canvas.transform;
        statusText = UIBuilder.CreateText(t, "", 42, new Vector2(0, 480), new Vector2(1500, 60));
        messageText = UIBuilder.CreateText(t, "", 40, new Vector2(0, 380), new Vector2(1600, 120));
        messageText.color = new Color(1f, 0.85f, 0.3f);
        UIBuilder.CreateText(
            t, "WASD move   Space jump   Q / E turn camera   Hold H: show the route to the job board   R: new level",
            28, new Vector2(0, -500), new Vector2(1800, 50));

        RectTransform panel = UIBuilder.CreatePanel(t, new Color(0f, 0f, 0f, 0.8f), new Vector2(1200, 500), Vector2.zero);
        endPanel = panel.gameObject;
        endText = UIBuilder.CreateText(panel, "", 60, Vector2.zero, new Vector2(1100, 420));
        endPanel.SetActive(false);
    }

    private void Update()
    {
        if (session == null || session.Rules == null)
        {
            return;
        }

        GameRules rules = session.Rules;
        int seconds = Mathf.CeilToInt(rules.TimeLeft);
        if (seconds != shownSeconds)
        {
            shownSeconds = seconds;
        }

        statusText.text = "Time " + (shownSeconds / 60) + ":" + (shownSeconds % 60).ToString("00")
                          + "     Projects " + rules.Projects + " / " + rules.ProjectsNeeded
                          + "     Level " + session.Seed;
        messageText.text = session.Message;

        bool ended = rules.Status != GameStatus.Playing;
        endPanel.SetActive(ended);
        if (ended)
        {
            endText.text = (rules.Status == GameStatus.Won ? "You got the job!" : "Time is up")
                           + "\n\nR: new level\nEnter: try this level again";
        }
    }
}

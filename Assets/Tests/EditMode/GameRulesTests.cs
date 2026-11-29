using NUnit.Framework;

public class GameRulesTests
{
    [Test]
    public void A_new_round_is_playing()
    {
        var rules = new GameRules(3, 60f);

        Assert.AreEqual(GameStatus.Playing, rules.Status);
        Assert.AreEqual(60f, rules.TimeLeft);
        Assert.AreEqual(0, rules.Projects);
    }

    [Test]
    public void Time_counts_down_and_the_round_is_lost_at_zero()
    {
        var rules = new GameRules(3, 10f);

        rules.Tick(4f);
        Assert.AreEqual(6f, rules.TimeLeft, 0.0001f);
        Assert.AreEqual(GameStatus.Playing, rules.Status);

        rules.Tick(7f);
        Assert.AreEqual(0f, rules.TimeLeft);
        Assert.AreEqual(GameStatus.Lost, rules.Status);
    }

    [Test]
    public void The_board_does_not_work_before_all_projects_are_collected()
    {
        var rules = new GameRules(2, 60f);
        rules.CollectProject();

        Assert.IsFalse(rules.TryFinish());
        Assert.AreEqual(GameStatus.Playing, rules.Status);
    }

    [Test]
    public void The_board_wins_after_all_projects_are_collected()
    {
        var rules = new GameRules(2, 60f);
        rules.CollectProject();
        rules.CollectProject();

        Assert.IsTrue(rules.TryFinish());
        Assert.AreEqual(GameStatus.Won, rules.Status);
    }

    [Test]
    public void A_penalty_takes_time_and_can_end_the_round()
    {
        var rules = new GameRules(1, 15f);

        rules.Penalize(10f);
        Assert.AreEqual(5f, rules.TimeLeft, 0.0001f);

        rules.Penalize(10f);
        Assert.AreEqual(GameStatus.Lost, rules.Status);
    }

    [Test]
    public void Nothing_changes_after_the_round_ended()
    {
        var rules = new GameRules(1, 5f);
        rules.Tick(10f);

        rules.CollectProject();
        rules.Tick(1f);

        Assert.AreEqual(0, rules.Projects);
        Assert.IsFalse(rules.TryFinish());
        Assert.AreEqual(GameStatus.Lost, rules.Status);
    }
}

using NUnit.Framework;

public class ChaserBrainTests
{
    private static readonly ChaserSettings Settings = new ChaserSettings
    {
        sightRadius = 10f,
        loseRadius = 20f,
        catchRadius = 1.5f,
        searchSeconds = 4f,
        cooldownSeconds = 3f,
    };

    [Test]
    public void Patrol_stays_patrol_when_the_player_is_far()
    {
        Assert.AreEqual(ChaserState.Patrol, ChaserBrain.Next(ChaserState.Patrol, 30f, 5f, Settings));
    }

    [Test]
    public void Patrol_becomes_chase_when_the_player_comes_close()
    {
        Assert.AreEqual(ChaserState.Chase, ChaserBrain.Next(ChaserState.Patrol, 9f, 1f, Settings));
        Assert.AreEqual(ChaserState.Chase, ChaserBrain.Next(ChaserState.Patrol, 10f, 1f, Settings));
    }

    [Test]
    public void Chase_becomes_cooldown_when_the_player_is_caught()
    {
        Assert.AreEqual(ChaserState.Cooldown, ChaserBrain.Next(ChaserState.Chase, 1.2f, 1f, Settings));
    }

    [Test]
    public void Chase_continues_between_the_catch_and_the_lose_distance()
    {
        Assert.AreEqual(ChaserState.Chase, ChaserBrain.Next(ChaserState.Chase, 15f, 1f, Settings));
    }

    [Test]
    public void Chase_becomes_search_when_the_player_gets_away()
    {
        Assert.AreEqual(ChaserState.Search, ChaserBrain.Next(ChaserState.Chase, 25f, 1f, Settings));
    }

    [Test]
    public void Search_goes_back_to_chase_when_the_player_shows_up_again()
    {
        Assert.AreEqual(ChaserState.Chase, ChaserBrain.Next(ChaserState.Search, 8f, 1f, Settings));
    }

    [Test]
    public void Search_ends_after_its_time()
    {
        Assert.AreEqual(ChaserState.Search, ChaserBrain.Next(ChaserState.Search, 30f, 3.9f, Settings));
        Assert.AreEqual(ChaserState.Patrol, ChaserBrain.Next(ChaserState.Search, 30f, 4f, Settings));
    }

    [Test]
    public void Cooldown_ends_after_its_time_even_if_the_player_is_close()
    {
        Assert.AreEqual(ChaserState.Cooldown, ChaserBrain.Next(ChaserState.Cooldown, 1f, 2.9f, Settings));
        Assert.AreEqual(ChaserState.Patrol, ChaserBrain.Next(ChaserState.Cooldown, 1f, 3f, Settings));
    }
}

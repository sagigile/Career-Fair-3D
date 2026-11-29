// The states of a distraction that chases the player.
public enum ChaserState
{
    Patrol,
    Chase,
    Search,
    Cooldown,
}

// The decision rules of the chaser, as one pure function: which state comes next?
// The numbers are tuned in the Inspector (ChaserSettings), so the rules contain no constants.
//   Patrol   -> Chase    when the player comes within "sightRadius"
//   Chase    -> Cooldown when it catches the player (distance <= catchRadius)
//   Chase    -> Search   when the player gets farther than "loseRadius"
//   Search   -> Chase    when the player comes within "sightRadius" again
//   Search   -> Patrol   after "searchSeconds" without finding the player
//   Cooldown -> Patrol   after "cooldownSeconds"
public static class ChaserBrain
{
    public static ChaserState Next(ChaserState state, float distanceToPlayer, float secondsInState, ChaserSettings settings)
    {
        switch (state)
        {
            case ChaserState.Patrol:
                return distanceToPlayer <= settings.sightRadius ? ChaserState.Chase : state;

            case ChaserState.Chase:
                if (distanceToPlayer <= settings.catchRadius)
                {
                    return ChaserState.Cooldown;
                }

                return distanceToPlayer > settings.loseRadius ? ChaserState.Search : state;

            case ChaserState.Search:
                if (distanceToPlayer <= settings.sightRadius)
                {
                    return ChaserState.Chase;
                }

                return secondsInState >= settings.searchSeconds ? ChaserState.Patrol : state;

            case ChaserState.Cooldown:
                return secondsInState >= settings.cooldownSeconds ? ChaserState.Patrol : state;

            default:
                return state;
        }
    }
}

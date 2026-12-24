public static class ModeKommand
{
    [Kommand("mode")]
    private static void Mode(KommandContext context)
    {
        EnemySpawner spawner = EnemySpawner.Instance;
        if (spawner == null)
        {
            context.Error("The scene has no EnemySpawner.");
            return;
        }

        if (!context.TryGet(ModeParameters.Mode, out string modeName))
        {
            context.Reply(spawner.Mode == SpawnMode.Rounds ? $"Mode is rounds (round {spawner.Round})." : "Mode is infinite.");
            return;
        }

        switch (modeName.ToLowerInvariant())
        {
            case "infinite":
                spawner.SetMode(SpawnMode.Infinite);
                context.Reply("Mode set to infinite.");
                break;
            case "rounds":
                if (!context.TryGet(ModeParameters.Round, out int round)) round = 1;
                if (round < 1 || round > spawner.RoundCount)
                {
                    context.Error($"Round must be between 1 and {spawner.RoundCount}.");
                    return;
                }

                spawner.SetMode(SpawnMode.Rounds, round);
                context.Reply($"Mode set to rounds (round {round}).");
                break;
            default:
                context.Error($"Unknown mode '{modeName}'. Available: infinite, rounds");
                break;
        }
    }
}

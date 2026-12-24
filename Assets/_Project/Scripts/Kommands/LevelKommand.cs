public static class LevelKommand
{
    [Kommand("level")]
    private static void Level(KommandContext context)
    {
        if (context.Executor == null || !context.Executor.TryGetComponent(out PlayerLevel playerLevel))
        {
            context.Error("The executor has no PlayerLevel.");
            return;
        }

        if (!context.TryGet(LevelParameters.Level, out int level))
        {
            context.Reply($"Level is {playerLevel.Level} ({playerLevel.Xp} of {playerLevel.XpToNextLevel} XP).");
            return;
        }

        if (level < 1 || level > PlayerLevel.MAX_LEVEL)
        {
            context.Error($"Level must be between 1 and {PlayerLevel.MAX_LEVEL}.");
            return;
        }

        playerLevel.SetLevel(level);
        context.Reply($"Level set to {level}.");
    }
}

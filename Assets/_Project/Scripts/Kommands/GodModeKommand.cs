public static class GodModeKommand
{
    [Kommand("godmode")]
    private static void GodMode(KommandContext context)
    {
        if (context.Executor == null
            || !context.Executor.TryGetComponent(out PlayerHealth playerHealth)
            || !context.Executor.TryGetComponent(out PlayerAmmo playerAmmo))
        {
            context.Error("The executor has no PlayerHealth or no PlayerAmmo.");
            return;
        }

        if (!context.TryGet(GodModeParameters.Enabled, out bool enabled))
        {
            context.Reply($"God mode is {(playerHealth.IsInvincible ? "on" : "off")}.");
            return;
        }

        playerHealth.IsInvincible = enabled;
        playerAmmo.IsInfinite = enabled;
        context.Reply($"God mode {(enabled ? "on" : "off")}.");
    }
}

public static class DoomKommand
{
    [Kommand("doom")]
    private static void Doom(KommandContext context)
    {
        if (context.Executor == null || !context.Executor.TryGetComponent(out PlayerDoomMode doomMode))
        {
            context.Error("The executor has no PlayerDoomMode.");
            return;
        }

        if (!context.TryGet(DoomParameters.Enabled, out bool enabled))
        {
            context.Reply($"Doom mode is {(doomMode.IsActive ? "on" : "off")}.");
            return;
        }

        doomMode.SetActive(enabled);
        context.Reply($"Doom mode {(enabled ? "on" : "off")}.");
    }
}

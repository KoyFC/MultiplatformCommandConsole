public static class AuraKommand
{
    [Kommand("aura")]
    private static void Aura(KommandContext context)
    {
        if (context.Executor == null || !context.Executor.TryGetComponent(out PlayerAura aura))
        {
            context.Error("The executor has no PlayerAura.");
            return;
        }

        if (!context.TryGet(AuraParameters.Enabled, out bool enabled))
        {
            context.Reply($"Aura mode is {(aura.IsActive ? "on" : "off")}.");
            return;
        }

        aura.SetActive(enabled);
        context.Reply($"Aura mode {(enabled ? "on" : "off")}.");
        if (enabled) context.CloseOutput();
    }
}

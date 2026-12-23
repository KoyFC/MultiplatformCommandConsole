public static class AmmoKommand
{
    [Kommand("ammo")]
    private static void Ammo(KommandContext context)
    {
        if (context.Executor == null || !context.Executor.TryGetComponent(out PlayerAmmo playerAmmo))
        {
            context.Error("The executor has no PlayerAmmo.");
            return;
        }

        if (!context.TryGet(AmmoParameters.Amount, out int amount))
        {
            context.Reply($"Ammo is {playerAmmo.Ammo} of {playerAmmo.MaxAmmo}.");
            return;
        }

        if (amount < 0 || amount > playerAmmo.MaxAmmo)
        {
            context.Error($"Ammo must be between 0 and {playerAmmo.MaxAmmo}.");
            return;
        }

        playerAmmo.SetAmmo(amount);
        context.Reply($"Ammo set to {amount}.");
    }
}

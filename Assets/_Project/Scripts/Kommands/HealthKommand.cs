public static class HealthKommand
{
    [Kommand("hp")]
    private static void Health(KommandContext context)
    {
        if (context.Executor == null || !context.Executor.TryGetComponent(out PlayerHealth playerHealth))
        {
            context.Error("The executor has no PlayerHealth.");
            return;
        }

        if (!context.TryGet(HealthParameters.Amount, out int amount))
        {
            context.Reply($"Health is {playerHealth.Health} of {playerHealth.MaxHealth}.");
            return;
        }

        if (amount < 0 || amount > playerHealth.MaxHealth)
        {
            context.Error($"Health must be between 0 and {playerHealth.MaxHealth}.");
            return;
        }

        playerHealth.SetHealth(amount);
        context.Reply($"Health set to {amount}.");
    }
}

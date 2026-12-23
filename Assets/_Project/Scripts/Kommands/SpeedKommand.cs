using UnityEngine;

public static class SpeedKommand
{
    private const float MAX_SPEED = 100f;

    [Kommand("speed")]
    private static void Speed(KommandContext context)
    {
        if (context.Executor == null || !context.Executor.TryGetComponent(out PlayerMovement playerMovement))
        {
            context.Error("The executor has no PlayerMovement.");
            return;
        }

        if (!context.TryGet(SpeedParameters.Speed, out float speed))
        {
            context.Reply($"Speed is {playerMovement.MoveSpeed}.");
            return;
        }

        if (speed < 0f || speed > MAX_SPEED)
        {
            context.Error($"Speed must be between 0 and {MAX_SPEED}.");
            return;
        }

        playerMovement.MoveSpeed = speed;
        context.Reply($"Speed set to {speed}.");
    }
}

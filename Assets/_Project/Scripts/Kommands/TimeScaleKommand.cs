using UnityEngine;

public static class TimeScaleKommand
{
    private const float MAX_TIME_SCALE = 100f;

    [Kommand("timescale")]
    private static void TimeScale(KommandContext context)
    {
        GamePause pause = GamePause.Instance;
        if (pause == null)
        {
            context.Error("The scene has no GamePause.");
            return;
        }

        if (!context.TryGet(TimeScaleParameters.Scale, out float scale))
        {
            context.Reply($"Time scale is {pause.TimeScale}.");
            return;
        }

        if (scale < 0f || scale > MAX_TIME_SCALE)
        {
            context.Error($"Time scale must be between 0 and {MAX_TIME_SCALE}.");
            return;
        }

        pause.TimeScale = scale;
        context.Reply($"Time scale set to {scale}.");
    }
}

using UnityEngine;

public static class TimeScaleKommand
{
    private const float MAX_TIME_SCALE = 100f;

    [Kommand("timescale")]
    private static void TimeScale(KommandContext context)
    {
        if (!context.TryGet(TimeScaleParameters.Scale, out float scale))
        {
            context.Reply($"Time scale is {Time.timeScale}.");
            return;
        }

        if (scale < 0f || scale > MAX_TIME_SCALE)
        {
            context.Error($"Time scale must be between 0 and {MAX_TIME_SCALE}.");
            return;
        }

        Time.timeScale = scale;
        context.Reply($"Time scale set to {scale}.");
    }
}

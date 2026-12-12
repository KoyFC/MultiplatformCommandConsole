public static class ClearKommand
{
    [Kommand("clear")]
    private static void Clear(KommandContext context)
    {
        context.ClearOutput();
    }
}

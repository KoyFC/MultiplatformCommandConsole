public static class EchoKommand
{
    [Kommand("echo")]
    private static void Echo(KommandContext context)
    {
        context.Reply(context.Get<string>(EchoParameters.Message));
    }
}

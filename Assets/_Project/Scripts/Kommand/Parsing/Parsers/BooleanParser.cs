using System.Collections.Generic;

public sealed class BooleanParser : IArgumentParser, IArgumentSuggester
{
    private static readonly string[] SUGGESTIONS = { "true", "false", "on", "off" };

    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        string token = tokens.Dequeue();
        value = null;
        errorMessage = null;

        switch (token.ToLowerInvariant())
        {
            case "on":
            case "true":
            case "1":
                value = true;
                return true;
            case "off":
            case "false":
            case "0":
                value = false;
                return true;
            default:
                errorMessage = $"'{token}' is not a valid Boolean";
                return false;
        }
    }

    public IEnumerable<string> GetSuggestions(KommandExecutor kommandExecutor)
    {
        return SUGGESTIONS;
    }
}

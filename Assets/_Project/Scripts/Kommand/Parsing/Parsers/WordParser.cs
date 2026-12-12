using System.Collections.Generic;

public sealed class WordParser : IArgumentParser
{
    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        value = tokens.Dequeue();
        errorMessage = null;
        return true;
    }
}

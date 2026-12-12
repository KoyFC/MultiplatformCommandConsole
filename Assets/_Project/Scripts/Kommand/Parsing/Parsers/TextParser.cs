using System.Collections.Generic;

// Consumes the rest of the line, so Text must be the last parameter
// TODO: Allow a quoted Text before other parameters (the tokenizer would have to mark quoted tokens)
public sealed class TextParser : IArgumentParser
{
    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        value = string.Join(" ", tokens);
        tokens.Clear();
        errorMessage = null;
        return true;
    }
}

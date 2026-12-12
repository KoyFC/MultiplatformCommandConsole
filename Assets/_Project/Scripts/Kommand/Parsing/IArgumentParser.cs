using System.Collections.Generic;

public interface IArgumentParser
{
    // Consumes as many tokens as it needs. There is always at least one token.
    bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage);
}

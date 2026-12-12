using System.Collections.Generic;
using System.Globalization;

public sealed class IntegerParser : IArgumentParser
{
    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        string token = tokens.Dequeue();
        bool success = int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result);

        value = result;
        errorMessage = success ? null : $"'{token}' is not a valid Integer";
        return success;
    }
}

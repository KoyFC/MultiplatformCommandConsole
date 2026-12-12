using System.Collections.Generic;
using System.Globalization;

public sealed class FloatParser : IArgumentParser
{
    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        string token = tokens.Dequeue();
        bool success = float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out float result);

        value = result;
        errorMessage = success ? null : $"'{token}' is not a valid Float";
        return success;
    }
}

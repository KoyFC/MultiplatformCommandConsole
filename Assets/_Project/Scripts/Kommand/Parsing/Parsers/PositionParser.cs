using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Three coordinates: 10 (absolute), ~ or ~5 / ~-2 (relative). Gives a KommandPosition, resolved later by the command
public sealed class PositionParser : IArgumentParser
{
    public const int COORDINATE_COUNT = 3;

    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        value = null;

        if (tokens.Count < COORDINATE_COUNT)
        {
            tokens.Clear();
            errorMessage = $"Expected {COORDINATE_COUNT} coordinates (x y z)";
            return false;
        }

        Vector3 values = Vector3.zero;
        bool[] isRelative = new bool[COORDINATE_COUNT];

        for (int axis = 0; axis < COORDINATE_COUNT; axis++)
        {
            string token = tokens.Dequeue();
            isRelative[axis] = token.StartsWith("~");
            string number = isRelative[axis] ? token.Substring(1) : token;

            if (number.Length == 0 && isRelative[axis]) continue;

            if (!float.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out float coordinate))
            {
                errorMessage = $"'{token}' is not a valid coordinate";
                return false;
            }

            values[axis] = coordinate;
        }

        value = new KommandPosition(values, isRelative[0], isRelative[1], isRelative[2]);
        errorMessage = null;
        return true;
    }
}

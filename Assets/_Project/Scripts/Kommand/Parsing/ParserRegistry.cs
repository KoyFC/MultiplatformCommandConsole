using System.Collections.Generic;

public static class ParserRegistry
{
    private static readonly Dictionary<KommandParameterType, IArgumentParser> s_Parsers = new Dictionary<KommandParameterType, IArgumentParser>
    {
        { KommandParameterType.Integer, new IntegerParser() },
        { KommandParameterType.Float, new FloatParser() },
        { KommandParameterType.Boolean, new BooleanParser() },
        { KommandParameterType.Word, new WordParser() },
        { KommandParameterType.Text, new TextParser() },
        { KommandParameterType.Position, new PositionParser() },
        { KommandParameterType.Target, new TargetParser() },
        { KommandParameterType.Command, new CommandParser() },
    };

    public static void Register(KommandParameterType parameterType, IArgumentParser parser)
    {
        s_Parsers[parameterType] = parser;
    }

    public static IArgumentParser GetParser(KommandParameterType parameterType)
    {
        return s_Parsers.TryGetValue(parameterType, out IArgumentParser parser) ? parser : null;
    }
}

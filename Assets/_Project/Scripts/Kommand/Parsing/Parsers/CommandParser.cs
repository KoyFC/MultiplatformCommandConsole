using System.Collections.Generic;
using System.Linq;

// The name or alias of a command, parsed to its definition
public sealed class CommandParser : IArgumentParser, IArgumentSuggester
{
    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        string token = tokens.Dequeue();
        bool success = context.TryGetDefinition(token, out KommandDefinitionSO definition);

        value = definition;
        errorMessage = success ? null : $"Unknown command '{token}'";
        return success;
    }

    public IEnumerable<string> GetSuggestions(KommandExecutor kommandExecutor)
    {
        return kommandExecutor.Definitions.SelectMany(definition => definition.GetAllNames()).OrderBy(name => name);
    }
}

using System.Linq;

public static class HelpKommand
{
    private const string INDENT = "    ";

    [Kommand("help")]
    private static void Help(KommandContext context)
    {
        if (!context.TryGet("command", out string name))
        {
            foreach (KommandDefinitionSO definition in context.Definitions)
            {
                context.Reply(string.IsNullOrEmpty(definition.Description) ? definition.GetUsage() : $"{definition.GetUsage()} - {definition.Description}");

                if (definition.Aliases.Any())
                    context.Reply($"{INDENT}Aliases: {string.Join(", ", definition.Aliases)}");
            }

            return;
        }

        if (!context.TryGetDefinition(name, out KommandDefinitionSO command))
        {
            context.Error($"Unknown command '{name}'.");
            return;
        }

        if (!string.IsNullOrEmpty(command.Description))
            context.Reply(command.Description);

        context.Reply($"Usage: {command.GetUsage()}");

        if (command.Aliases.Any())
            context.Reply($"Aliases: {string.Join(", ", command.Aliases)}");
    }
}

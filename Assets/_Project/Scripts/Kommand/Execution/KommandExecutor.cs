using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class KommandExecutor
{
    private readonly Dictionary<string, KommandDefinitionSO> m_DefinitionsByName = new Dictionary<string, KommandDefinitionSO>();
    private readonly Dictionary<string, Action<KommandContext>> m_HandlersById;

    public KommandExecutor(IReadOnlyList<KommandDefinitionSO> definitions)
    {
        m_HandlersById = KommandLinker.LinkHandlers(out List<KommandLinkError> linkErrors);

        foreach (KommandLinkError linkError in linkErrors)
            KommandLog.HandlerError(linkError.Message, linkError.Method);

        foreach (KommandDefinitionSO definition in definitions)
        {
            if (IsUsable(definition))
                RegisterNames(definition);
        }

        LogHandlersWithoutDefinition(definitions);
    }

    public IEnumerable<KommandDefinitionSO> Definitions => m_DefinitionsByName.Values.Distinct().OrderBy(definition => definition.PrimaryName);

    public bool TryGetDefinition(string name, out KommandDefinitionSO definition)
    {
        return m_DefinitionsByName.TryGetValue(name.ToLowerInvariant(), out definition);
    }

    // The values autocomplete offers for a parameter type, if its parser has any
    public IEnumerable<string> GetSuggestions(KommandParameterType parameterType)
    {
        return ParserRegistry.GetParser(parameterType) is IArgumentSuggester suggester
            ? suggester.GetSuggestions(this)
            : Enumerable.Empty<string>();
    }

    public void Execute(string input, GameObject executor, IKommandOutput output)
    {
        if (!KommandTokenizer.TryTokenize(input, out Queue<string> tokens, out string syntaxError))
        {
            output?.WriteError(syntaxError);
            return;
        }

        if (tokens.Count == 0) return;

        string invokedName = tokens.Dequeue().ToLowerInvariant();

        if (!m_DefinitionsByName.TryGetValue(invokedName, out KommandDefinitionSO definition))
        {
            output?.WriteError($"Unknown command '{invokedName}'. Type 'help' to see all commands.");
            return;
        }

        KommandContext context = new KommandContext(this, definition, invokedName, input, executor, output);

        if (!TryParseArguments(tokens, context, out string argumentError))
        {
            context.Error(argumentError);
            return;
        }

        try
        {
            m_HandlersById[definition.PrimaryName](context);
        }
        catch (Exception exception)
        {
            context.Error($"Command '{definition.PrimaryName}' failed: {exception.Message}");
            Debug.LogException(exception);
        }
    }

    #region Setup
    private bool IsUsable(KommandDefinitionSO definition)
    {
        if (definition == null) return false;

        if (string.IsNullOrEmpty(definition.PrimaryName))
        {
            Debug.LogError($"{definition.name} has no primary name.", definition);
            return false;
        }

        if (!m_HandlersById.ContainsKey(definition.PrimaryName))
        {
            Debug.LogError($"Command '{definition.PrimaryName}' has no [Kommand(\"{definition.PrimaryName}\")] handler.", definition);
            return false;
        }

        return true;
    }

    private void RegisterNames(KommandDefinitionSO definition)
    {
        foreach (string name in definition.GetAllNames())
        {
            if (string.IsNullOrEmpty(name)) continue;

            if (!m_DefinitionsByName.TryGetValue(name, out KommandDefinitionSO owner))
                m_DefinitionsByName.Add(name, definition);
            else if (owner != definition)
                Debug.LogError($"'{name}' is used by {owner.name} and {definition.name}.", definition);
        }
    }

    private void LogHandlersWithoutDefinition(IReadOnlyList<KommandDefinitionSO> definitions)
    {
        HashSet<string> definedIds = definitions.Where(definition => definition != null).Select(definition => definition.PrimaryName).ToHashSet();

        foreach (KeyValuePair<string, Action<KommandContext>> handler in m_HandlersById)
        {
            if (!definedIds.Contains(handler.Key))
                KommandLog.HandlerError($"[Kommand(\"{handler.Key}\")] on {handler.Value.Method.DeclaringType.Name}.{handler.Value.Method.Name} has no Kommand definition.", handler.Value.Method);
        }
    }
    #endregion

    #region Parsing
    private static bool TryParseArguments(Queue<string> tokens, KommandContext context, out string errorMessage)
    {
        KommandDefinitionSO definition = context.Definition;

        foreach (KommandParameter parameter in definition.Parameters)
        {
            Queue<string> parameterTokens = tokens.Count > 0 ? tokens : GetDefaultValueTokens(parameter);

            if (parameterTokens.Count == 0)
            {
                if (parameter.IsOptional) continue;

                errorMessage = $"Missing argument '{parameter.Name}'. Usage: {definition.GetUsage()}";
                return false;
            }

            if (!TryParseArgument(parameter, parameterTokens, context, out errorMessage))
                return false;
        }

        if (tokens.Count > 0)
        {
            errorMessage = $"Too many arguments. Usage: {definition.GetUsage()}";
            return false;
        }

        errorMessage = null;
        return true;
    }

    private static bool TryParseArgument(KommandParameter parameter, Queue<string> tokens, KommandContext context, out string errorMessage)
    {
        IArgumentParser parser = ParserRegistry.GetParser(parameter.Type);

        if (parser == null)
        {
            errorMessage = $"There is no parser for {parameter.Type} parameters.";
            return false;
        }

        if (!parser.TryParse(tokens, context, out object value, out string parseError))
        {
            errorMessage = $"{parseError} for '{parameter.Name}'.";
            return false;
        }

        context.SetArgument(parameter.Name, value);
        errorMessage = null;
        return true;
    }

    private static Queue<string> GetDefaultValueTokens(KommandParameter parameter)
    {
        KommandTokenizer.TryTokenize(parameter.DefaultValue ?? string.Empty, out Queue<string> defaultTokens, out _);
        return defaultTokens;
    }
    #endregion
}

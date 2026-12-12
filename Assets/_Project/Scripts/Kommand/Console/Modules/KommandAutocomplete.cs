using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class KommandAutocomplete : KommandConsoleModule
{
    // Child of the input field's text, so it scrolls with it, with the same font and alignment
    [SerializeField] private TMP_Text m_SuggestionText;

    private List<string> m_CommandNames = new List<string>();
    private readonly List<string> m_Matches = new List<string>();
    private int m_MatchIndex;
    private string m_LastCompletedInput;
    private string m_LastSuggestedInput;

    public event Action<string> OnInputCompleted;

    public override string OptionalNote => "Remove or disable it to turn Tab completion and the grey suggestions off.";

    private void Start()
    {
        m_CommandNames = Console.Definitions
            .SelectMany(definition => definition.GetAllNames())
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
    }

    private void OnDisable()
    {
        m_LastSuggestedInput = null;
        SetSuggestion(string.Empty);
    }

    private void LateUpdate()
    {
        if (!Console.IsOpen) return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            CompleteCommandName();

        ShowSuggestion();
    }

    // Pressing Tab again right after a completion goes to the next match
    private void CompleteCommandName()
    {
        string input = Console.InputText;
        bool isCycling = input == m_LastCompletedInput && m_Matches.Count > 0;

        if (isCycling)
        {
            m_MatchIndex = (m_MatchIndex + 1) % m_Matches.Count;
        }
        else
        {
            if (input.Any(char.IsWhiteSpace)) return;

            string lowerInput = input.ToLowerInvariant();

            m_Matches.Clear();
            m_Matches.AddRange(m_CommandNames.Where(name => name.StartsWith(lowerInput, StringComparison.Ordinal)));
            if (m_Matches.Count == 0) return;

            // A name that is already complete skips to the next match
            m_MatchIndex = m_Matches[0] == lowerInput ? 1 % m_Matches.Count : 0;
        }

        m_LastCompletedInput = m_Matches[m_MatchIndex];
        OnInputCompleted?.Invoke(m_LastCompletedInput);
    }

    private void ShowSuggestion()
    {
        string input = Console.InputText;
        if (input == m_LastSuggestedInput) return;

        m_LastSuggestedInput = input;
        string suggestion = GetSuggestion(input);

        // The typed part is invisible so the suggestion starts right where the input ends
        SetSuggestion(suggestion.Length == 0 ? string.Empty : $"<color=#00000000>{KommandRichText.Escape(input)}</color>{KommandRichText.Escape(suggestion)}");
    }

    // "ec" suggests "ho", and "echo" or "echo " suggest its parameters
    private string GetSuggestion(string input)
    {
        if (input.Length == 0) return string.Empty;
        if (!KommandTokenizer.TryTokenize(input, out Queue<string> tokens, out _) || tokens.Count == 0) return string.Empty;

        string name = tokens.Dequeue();
        bool isTypingName = tokens.Count == 0 && !char.IsWhiteSpace(input[input.Length - 1]);

        if (!Console.TryGetDefinition(name, out KommandDefinitionSO definition))
        {
            if (!isTypingName) return string.Empty;

            string lowerName = name.ToLowerInvariant();
            string match = m_CommandNames.FirstOrDefault(commandName => commandName.StartsWith(lowerName, StringComparison.Ordinal));
            return match != null ? match.Substring(name.Length) : string.Empty;
        }

        string parameters = GetRemainingParameters(definition, tokens.Count);
        if (parameters.Length == 0) return string.Empty;

        return char.IsWhiteSpace(input[input.Length - 1]) ? parameters : $" {parameters}";
    }

    // The parameters after the arguments already typed. A Text parameter takes the rest of the input
    private static string GetRemainingParameters(KommandDefinitionSO definition, int argumentCount)
    {
        List<string> remaining = new List<string>();

        for (int index = 0; index < definition.Parameters.Count; index++)
        {
            KommandParameter parameter = definition.Parameters[index];

            if (index < argumentCount)
            {
                if (parameter.Type == KommandParameterType.Text) break;
                continue;
            }

            remaining.Add(parameter.GetUsage());
        }

        return string.Join(" ", remaining);
    }

    private void SetSuggestion(string text)
    {
        if (m_SuggestionText != null)
            m_SuggestionText.text = text;
    }
}

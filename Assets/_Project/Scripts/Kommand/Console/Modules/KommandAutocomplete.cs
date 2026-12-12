using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Runs before the history, so it knows whether Up and Down belong to the matches list this frame
[DefaultExecutionOrder(-10)]
public sealed class KommandAutocomplete : KommandConsoleModule
{
    // Child of the input field's text, so it scrolls with it, with the same font and alignment
    [SerializeField] private TMP_Text m_SuggestionText;

    [Header("Matches List")]
    [SerializeField] private GameObject m_MatchesPanel;
    [SerializeField] private TMP_Text m_MatchesText;
    [SerializeField, Min(1)] private int m_MaxVisibleMatches = 10;
    [SerializeField] private Color m_MatchColor = Color.darkGray;
    [SerializeField] private Color m_SelectedMatchColor = Color.softYellow;

    private List<string> m_CommandNames = new List<string>();
    private readonly List<string> m_Matches = new List<string>();
    private int m_MatchIndex;
    private int m_WordStart; // Where the word being completed starts in the input
    private string m_LastCompletedInput;
    private string m_LastRefreshedInput;
    private bool m_IsRedrawPending;

    public bool IsShowingMatches { get; private set; }

    public event Action<string> OnInputCompleted;

    public override string OptionalNote => "Remove or disable it to turn Tab completion and the suggestions off.";

    private void Start()
    {
        m_CommandNames = Console.Definitions
            .SelectMany(definition => definition.GetAllNames())
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
    }

    private void OnDisable()
    {
        m_LastRefreshedInput = null;
        m_LastCompletedInput = null;
        m_Matches.Clear();
        ShowSuggestion(string.Empty, string.Empty);
        ShowMatches(string.Empty);
    }

    private void LateUpdate()
    {
        if (!Console.IsOpen) return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            CompleteWord();
        else if (keyboard != null && IsShowingMatches)
            SelectMatchOnArrows(keyboard);

        Refresh();
    }

    // Inserts the selected match. Pressing Tab again right after a completion selects the next one
    private void CompleteWord()
    {
        if (m_Matches.Count == 0) return;

        if (IsCycling(Console.InputText))
            m_MatchIndex = (m_MatchIndex + 1) % m_Matches.Count;

        m_LastCompletedInput = GetCompletedInput();
        OnInputCompleted?.Invoke(m_LastCompletedInput);
    }

    // Inserts the selected match followed by a space, so the list closes and the next parameters show up
    public void AcceptSelectedMatch()
    {
        if (m_Matches.Count == 0) return;

        m_LastCompletedInput = null;
        OnInputCompleted?.Invoke($"{GetCompletedInput()} ");
    }

    // Moves the selection without changing the text, unless a match was already inserted with Tab.
    // Runs after TMP, which moves the caret to the start on Up, so the console can put it back at the end
    private void SelectMatchOnArrows(Keyboard keyboard)
    {
        if (!keyboard.upArrowKey.isPressed && !keyboard.downArrowKey.isPressed) return;

        int step = 0;
        if (keyboard.upArrowKey.wasPressedThisFrame) step = -1;
        else if (keyboard.downArrowKey.wasPressedThisFrame) step = 1;

        string input = Console.InputText;

        if (step != 0)
        {
            bool isCycling = IsCycling(input);
            m_MatchIndex = (m_MatchIndex + step + m_Matches.Count) % m_Matches.Count;

            if (isCycling)
                input = m_LastCompletedInput = GetCompletedInput();

            m_IsRedrawPending = true;
        }

        OnInputCompleted?.Invoke(input);
    }

    private string GetCompletedInput()
    {
        return Console.InputText.Substring(0, m_WordStart) + m_Matches[m_MatchIndex];
    }

    private bool IsCycling(string input)
    {
        return input == m_LastCompletedInput && m_Matches.Count > 0;
    }

    private void Refresh()
    {
        string input = Console.InputText;

        if (input != m_LastRefreshedInput)
        {
            m_LastRefreshedInput = input;

            // While cycling, the matches stay the ones of the word typed before the first Tab
            if (!IsCycling(input))
                FindMatches(input);

            m_IsRedrawPending = true;
        }

        if (!m_IsRedrawPending) return;

        m_IsRedrawPending = false;
        ShowSuggestion(input, GetSuggestion(input));
        ShowMatches(input);
    }

    // The options for the word being typed that start with it. An empty word matches every option, so Tab can list them all
    private void FindMatches(string input)
    {
        m_Matches.Clear();
        m_MatchIndex = 0;
        m_WordStart = GetWordStart(input);

        if (!TryGetOptions(input.Substring(0, m_WordStart), out IEnumerable<string> options)) return;

        string word = input.Substring(m_WordStart);
        m_Matches.AddRange(options.Where(option => option.StartsWith(word, StringComparison.OrdinalIgnoreCase)));

        // A word that is already complete selects the next match
        if (m_Matches.Count > 0 && string.Equals(m_Matches[0], word, StringComparison.OrdinalIgnoreCase))
            m_MatchIndex = 1 % m_Matches.Count;
    }

    private static int GetWordStart(string input)
    {
        int wordStart = input.Length;

        while (wordStart > 0 && !char.IsWhiteSpace(input[wordStart - 1]))
            wordStart--;

        return wordStart;
    }

    // Command names for the first word, then the suggestions of the parameter the word belongs to
    private bool TryGetOptions(string textBeforeWord, out IEnumerable<string> options)
    {
        options = null;

        if (!KommandTokenizer.TryTokenize(textBeforeWord, out Queue<string> tokens, out _)) return false;

        if (tokens.Count == 0)
        {
            options = m_CommandNames;
            return true;
        }

        if (!Console.TryGetDefinition(tokens.Dequeue(), out KommandDefinitionSO definition)) return false;
        if (!TryGetParameterAt(definition, tokens.Count, out KommandParameter parameter)) return false;

        options = Console.GetSuggestions(parameter.Type);
        return true;
    }

    // The parameter that the token at this index belongs to. A Position takes three tokens and a Text the rest
    private static bool TryGetParameterAt(KommandDefinitionSO definition, int tokenIndex, out KommandParameter parameter)
    {
        int tokensLeft = tokenIndex;

        foreach (KommandParameter candidate in definition.Parameters)
        {
            int parameterTokens = GetTokenCount(candidate);

            if (tokensLeft < parameterTokens)
            {
                parameter = candidate;
                return true;
            }

            tokensLeft -= parameterTokens;
        }

        parameter = default;
        return false;
    }

    private static int GetTokenCount(KommandParameter parameter)
    {
        switch (parameter.Type)
        {
            case KommandParameterType.Position: return PositionParser.COORDINATE_COUNT;
            case KommandParameterType.Text: return int.MaxValue;
            default: return 1;
        }
    }

    // "ec" suggests the rest of the selected match, and "echo" or "echo " suggest its parameters
    private string GetSuggestion(string input)
    {
        if (input.Length == 0) return string.Empty;

        string word = input.Substring(m_WordStart);

        // An empty word keeps showing the parameters, while the list shows its options
        if (word.Length > 0 && m_Matches.Count > 0 && !IsCycling(input) && m_Matches[m_MatchIndex].Length > word.Length)
            return m_Matches[m_MatchIndex].Substring(word.Length);

        if (!KommandTokenizer.TryTokenize(input, out Queue<string> tokens, out _) || tokens.Count == 0) return string.Empty;

        string name = tokens.Dequeue();
        if (!Console.TryGetDefinition(name, out KommandDefinitionSO definition)) return string.Empty;

        string parameters = GetRemainingParameters(definition, tokens.Count);
        if (parameters.Length == 0) return string.Empty;

        return char.IsWhiteSpace(input[input.Length - 1]) ? parameters : $" {parameters}";
    }

    // The parameters after the tokens already typed. A Text parameter takes the rest of the input,
    // a Position takes three tokens and is not suggested again while its coordinates are being typed
    private static string GetRemainingParameters(KommandDefinitionSO definition, int tokenCount)
    {
        List<string> remaining = new List<string>();
        int tokensLeft = tokenCount;

        foreach (KommandParameter parameter in definition.Parameters)
        {
            if (tokensLeft == 0)
            {
                remaining.Add(parameter.GetUsage());
                continue;
            }

            if (parameter.Type == KommandParameterType.Text) break;

            tokensLeft = Mathf.Max(0, tokensLeft - GetTokenCount(parameter));
        }

        return string.Join(" ", remaining);
    }

    // The typed part is invisible so the suggestion starts right where the input ends
    private void ShowSuggestion(string input, string suggestion)
    {
        if (m_SuggestionText == null) return;

        m_SuggestionText.text = suggestion.Length == 0
            ? string.Empty
            : $"<color=#00000000>{KommandRichText.Escape(input)}</color>{KommandRichText.Escape(suggestion)}";
    }

    // One match is already shown by the grey suggestion, so the list only appears with two or more.
    // Arguments show their options as soon as the space is typed, but an empty input waits for Tab
    private void ShowMatches(string input)
    {
        IsShowingMatches = m_Matches.Count > 1 && input.Length > 0;
        if (m_MatchesPanel == null || m_MatchesText == null) return;

        m_MatchesPanel.SetActive(IsShowingMatches);
        if (!IsShowingMatches) return;

        // Scrolls so the selected match is always visible
        int firstVisible = Mathf.Max(0, m_MatchIndex - m_MaxVisibleMatches + 1);
        int lastVisible = Mathf.Min(m_Matches.Count, firstVisible + m_MaxVisibleMatches);
        List<string> lines = new List<string>();

        for (int index = firstVisible; index < lastVisible; index++)
        {
            Color color = index == m_MatchIndex ? m_SelectedMatchColor : m_MatchColor;
            lines.Add($"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{KommandRichText.Escape(m_Matches[index])}</color>");
        }

        m_MatchesText.text = string.Join("\n", lines);
    }
}

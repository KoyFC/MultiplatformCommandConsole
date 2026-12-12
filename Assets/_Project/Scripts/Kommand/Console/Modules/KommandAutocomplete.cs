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
            CompleteCommandName();
        else if (keyboard != null && IsShowingMatches)
            SelectMatchOnArrows(keyboard);

        Refresh();
    }

    // Inserts the selected match. Pressing Tab again right after a completion selects the next one
    private void CompleteCommandName()
    {
        if (m_Matches.Count == 0) return;

        if (IsCycling(Console.InputText))
            m_MatchIndex = (m_MatchIndex + 1) % m_Matches.Count;

        m_LastCompletedInput = m_Matches[m_MatchIndex];
        OnInputCompleted?.Invoke(m_LastCompletedInput);
    }

    // Inserts the selected match followed by a space, so the list closes and the parameters show up
    public void AcceptSelectedMatch()
    {
        if (m_Matches.Count == 0) return;

        m_LastCompletedInput = null;
        OnInputCompleted?.Invoke($"{m_Matches[m_MatchIndex]} ");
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
                input = m_LastCompletedInput = m_Matches[m_MatchIndex];

            m_IsRedrawPending = true;
        }

        OnInputCompleted?.Invoke(input);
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

            // While cycling, the matches stay the ones of the text typed before the first Tab
            if (!IsCycling(input))
                FindMatches(input);

            m_IsRedrawPending = true;
        }

        if (!m_IsRedrawPending) return;

        m_IsRedrawPending = false;
        ShowSuggestion(input, GetSuggestion(input));
        ShowMatches(input);
    }

    // Only while typing the command name. An empty input matches every command, so Tab can list them all
    private void FindMatches(string input)
    {
        m_Matches.Clear();
        m_MatchIndex = 0;

        if (input.Any(char.IsWhiteSpace)) return;

        string lowerInput = input.ToLowerInvariant();
        m_Matches.AddRange(m_CommandNames.Where(name => name.StartsWith(lowerInput, StringComparison.Ordinal)));

        // A name that is already complete selects the next match
        if (m_Matches.Count > 0 && m_Matches[0] == lowerInput)
            m_MatchIndex = 1 % m_Matches.Count;
    }

    // "ec" suggests the rest of the selected match, and "echo" or "echo " suggest its parameters
    private string GetSuggestion(string input)
    {
        if (input.Length == 0) return string.Empty;

        if (m_Matches.Count > 0 && !IsCycling(input) && m_Matches[m_MatchIndex].Length > input.Length)
            return m_Matches[m_MatchIndex].Substring(input.Length);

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

            int parameterTokens = parameter.Type == KommandParameterType.Position ? PositionParser.COORDINATE_COUNT : 1;
            tokensLeft = Mathf.Max(0, tokensLeft - parameterTokens);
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
    // An empty input matches everything, so the list waits for the first character or Tab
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

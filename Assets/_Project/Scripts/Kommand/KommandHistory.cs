using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Optional: remove it to turn the command history off
[RequireComponent(typeof(KommandConsole))]
public sealed class KommandHistory : MonoBehaviour
{
    [SerializeField, Min(1)] private int m_MaxEntries = 100;

    private readonly List<string> m_Entries = new List<string>();
    private KommandConsole m_KommandConsole;
    private int m_BrowseIndex;
    private string m_UnsubmittedInput = string.Empty;

    public event Action<string> OnInputRecalled;

    private void Awake()
    {
        m_KommandConsole = GetComponent<KommandConsole>();
    }

    private void OnEnable()
    {
        m_KommandConsole.OnInputSubmitted += AddToHistory;
        KommandConsole.OnOpenChanged += OnConsoleOpenChanged;
    }

    private void OnDisable()
    {
        m_KommandConsole.OnInputSubmitted -= AddToHistory;
        KommandConsole.OnOpenChanged -= OnConsoleOpenChanged;
    }

    // Runs after TMP, which moves the caret to the start on Up, so the console can put it back at the end
    private void LateUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (!m_KommandConsole.IsOpen || keyboard == null) return;
        if (!keyboard.upArrowKey.isPressed && !keyboard.downArrowKey.isPressed) return;

        int step = 0;
        if (keyboard.upArrowKey.wasPressedThisFrame) step = -1;
        else if (keyboard.downArrowKey.wasPressedThisFrame) step = 1;

        OnInputRecalled?.Invoke(BrowseHistory(step, m_KommandConsole.InputText));
    }

    private void AddToHistory(string input)
    {
        bool isRepeated = m_Entries.Count > 0 && m_Entries[m_Entries.Count - 1] == input;

        if (!string.IsNullOrWhiteSpace(input) && !isRepeated)
        {
            m_Entries.Add(input);

            if (m_Entries.Count > m_MaxEntries)
                m_Entries.RemoveAt(0);
        }

        ResetHistoryBrowsing();
    }

    // The index past the last entry is the text that was being typed before browsing
    private string BrowseHistory(int step, string currentInput)
    {
        int index = Mathf.Clamp(m_BrowseIndex + step, 0, m_Entries.Count);
        if (index == m_BrowseIndex) return currentInput;

        if (m_BrowseIndex == m_Entries.Count)
            m_UnsubmittedInput = currentInput;

        m_BrowseIndex = index;
        return index == m_Entries.Count ? m_UnsubmittedInput : m_Entries[index];
    }

    private void OnConsoleOpenChanged(bool open)
    {
        ResetHistoryBrowsing();
    }

    private void ResetHistoryBrowsing()
    {
        m_BrowseIndex = m_Entries.Count;
        m_UnsubmittedInput = string.Empty;
    }
}

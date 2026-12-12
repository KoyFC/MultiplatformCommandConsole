using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Optional: remove it to turn Ctrl+Backspace word deletion off
// Runs after the other console scripts, so it records the text they leave at the end of the frame
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(KommandConsole))]
public sealed class KommandWordDeletion : MonoBehaviour
{
    private KommandConsole m_KommandConsole;

    // Input field state at the end of the last frame
    private string m_LastText = string.Empty;
    private int m_LastCaret;
    private bool m_LastHadSelection;

    public event Action<string, int> OnWordDeleted;

    private void Awake()
    {
        m_KommandConsole = GetComponent<KommandConsole>();
    }

    // TMP only deletes one character per backspace (also when the key repeats), so each one is redone from the last frame's text
    private void LateUpdate()
    {
        if (!m_KommandConsole.IsOpen) return;

        Keyboard keyboard = Keyboard.current;
        bool deletedWithCtrl = keyboard != null && keyboard.ctrlKey.isPressed && keyboard.backspaceKey.isPressed && m_KommandConsole.InputText.Length < m_LastText.Length;

        if (deletedWithCtrl && !m_LastHadSelection)
        {
            int wordStart = m_LastCaret;

            while (wordStart > 0 && m_LastText[wordStart - 1] == ' ')
                wordStart--;

            while (wordStart > 0 && m_LastText[wordStart - 1] != ' ')
                wordStart--;

            OnWordDeleted?.Invoke(m_LastText.Remove(wordStart, m_LastCaret - wordStart), wordStart);
        }

        m_LastText = m_KommandConsole.InputText;
        m_LastCaret = m_KommandConsole.InputCaret;
        m_LastHadSelection = m_KommandConsole.InputHasSelection;
    }
}

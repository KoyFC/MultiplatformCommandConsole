using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Runs after the other console scripts, so it records the text they leave at the end of the frame
[DefaultExecutionOrder(100)]
public sealed class KommandWordDeletion : KommandConsoleModule
{
    // Input field state at the end of the last frame
    private string m_LastText = string.Empty;
    private int m_LastCaret;
    private bool m_LastHadSelection;

    public event Action<string, int> OnWordDeleted;

    public override string OptionalNote => "Remove or disable it to turn Ctrl+Backspace word deletion off.";

    // TMP only deletes one character per backspace (also when the key repeats), so each one is redone from the last frame's text
    private void LateUpdate()
    {
        if (!Console.IsOpen) return;

        Keyboard keyboard = Keyboard.current;
        bool deletedWithCtrl = keyboard != null && keyboard.ctrlKey.isPressed && keyboard.backspaceKey.isPressed && Console.InputText.Length < m_LastText.Length;

        if (deletedWithCtrl && !m_LastHadSelection)
        {
            int wordStart = m_LastCaret;

            while (wordStart > 0 && m_LastText[wordStart - 1] == ' ')
                wordStart--;

            while (wordStart > 0 && m_LastText[wordStart - 1] != ' ')
                wordStart--;

            OnWordDeleted?.Invoke(m_LastText.Remove(wordStart, m_LastCaret - wordStart), wordStart);
        }

        m_LastText = Console.InputText;
        m_LastCaret = Console.InputCaret;
        m_LastHadSelection = Console.InputHasSelection;
    }
}

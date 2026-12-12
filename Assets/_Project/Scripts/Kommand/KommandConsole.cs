using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class KommandConsole : MonoBehaviour, IKommandOutput
{
    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TMP_InputField m_InputField;
    [SerializeField] private GameObject m_Executor;
    [SerializeField] private KommandRegistrySO m_Registry;

    [Header("Output")]
    [SerializeField] private TMP_Text m_OutputText;
    [SerializeField] private ScrollRect m_OutputScrollRect;
    [SerializeField, Min(1)] private int m_MaxLines = 200;
    [SerializeField] private Color m_ErrorColor = new Color(1f, 0.35f, 0.35f);

    private readonly Queue<string> m_Lines = new Queue<string>();
    private KommandExecutor m_KommandExecutor;
    private bool m_ScrollToBottomPending;

    // Input field state at the end of the last frame
    private string m_LastText = string.Empty;
    private int m_LastCaret;
    private bool m_LastHadSelection;

    public bool IsOpen => m_Panel.activeSelf;

    public static event Action<bool> OnOpenChanged;

    private void Awake()
    {
        m_KommandExecutor = new KommandExecutor(m_Registry.Definitions);
        m_InputField.onFocusSelectAll = false;
        RefreshOutput();
        SetOpen(false);
    }

    private void OnEnable()
    {
        m_InputField.onSubmit.AddListener(OnSubmit);
    }

    private void OnDisable()
    {
        m_InputField.onSubmit.RemoveListener(OnSubmit);
    }

    // Clicking outside the input field deselects it, so it gets the focus back while the console is open
    private void Update()
    {
        if (!IsOpen || m_InputField.isFocused) return;

        m_InputField.ActivateInputField();
        m_InputField.MoveTextEnd(false);
    }

    private void LateUpdate()
    {
        if (!IsOpen) return;

        DeleteWordOnCtrlBackspace();
        ScrollToBottomIfPending();
    }

    // TMP only deletes one character per backspace (also when the key repeats), so each one is redone from the last frame's text
    private void DeleteWordOnCtrlBackspace()
    {
        Keyboard keyboard = Keyboard.current;
        bool deletedWithCtrl = keyboard != null && keyboard.ctrlKey.isPressed && keyboard.backspaceKey.isPressed && m_InputField.text.Length < m_LastText.Length;

        if (deletedWithCtrl && !m_LastHadSelection)
        {
            int wordStart = m_LastCaret;

            while (wordStart > 0 && m_LastText[wordStart - 1] == ' ')
                wordStart--;

            while (wordStart > 0 && m_LastText[wordStart - 1] != ' ')
                wordStart--;

            m_InputField.text = m_LastText.Remove(wordStart, m_LastCaret - wordStart);
            m_InputField.stringPosition = wordStart;
        }

        m_LastText = m_InputField.text;
        m_LastCaret = m_InputField.stringPosition;
        m_LastHadSelection = m_InputField.selectionStringAnchorPosition != m_InputField.selectionStringFocusPosition;
    }

    // Waits until the end of the frame so the content already has the height of the new lines
    private void ScrollToBottomIfPending()
    {
        if (!m_ScrollToBottomPending || m_OutputScrollRect == null) return;

        LayoutRebuilder.ForceRebuildLayoutImmediate(m_OutputScrollRect.content);
        m_OutputScrollRect.StopMovement();
        m_OutputScrollRect.verticalNormalizedPosition = 0f;
        m_ScrollToBottomPending = false;
    }

    private void OnSubmit(string input)
    {
        // Cleared first so a second submit in the same frame sees an empty field
        m_InputField.text = string.Empty;
        m_InputField.ActivateInputField();

        if (string.IsNullOrWhiteSpace(input)) return;

        WriteLine($"> {input}");
        m_KommandExecutor.Execute(input, m_Executor, this);
    }

    public void SetOpen(bool open)
    {
        m_Panel.SetActive(open);

        if (open)
        {
            m_InputField.text = string.Empty;
            m_InputField.ActivateInputField();
            m_ScrollToBottomPending = true;
        }
        else
            m_InputField.DeactivateInputField();

        OnOpenChanged?.Invoke(open);
    }

    public void WriteLine(string message)
    {
        AddLine(Escape(message));
    }

    public void WriteError(string message)
    {
        AddLine($"<color=#{ColorUtility.ToHtmlStringRGB(m_ErrorColor)}>{Escape(message)}</color>");
    }

    public void Clear()
    {
        m_Lines.Clear();
        RefreshOutput();
    }

    private void AddLine(string line)
    {
        m_Lines.Enqueue(line);

        while (m_Lines.Count > m_MaxLines)
            m_Lines.Dequeue();

        RefreshOutput();
        m_ScrollToBottomPending = true;
    }

    private void RefreshOutput()
    {
        if (m_OutputText != null)
            m_OutputText.text = string.Join("\n", m_Lines);
    }

    // Shows tags typed by the player as plain text, so "echo <b>" can't break the following lines
    private static string Escape(string message)
    {
        return $"<noparse>{message?.Replace("</noparse>", "</noparse​>")}</noparse>";
    }
}

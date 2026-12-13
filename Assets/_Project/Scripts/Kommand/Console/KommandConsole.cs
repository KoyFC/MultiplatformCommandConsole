using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class KommandConsole : MonoBehaviour, IKommandOutput
{
    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TMP_InputField m_InputField;
    [Tooltip("Runs the commands, for @s and ~. If empty, the first KommandEntity marked as player")]
    [SerializeField] private GameObject m_Executor;
    [SerializeField] private KommandRegistrySO m_Registry;

    [Header("Output")]
    [SerializeField] private TMP_Text m_OutputText;
    [SerializeField] private ScrollRect m_OutputScrollRect;
    [SerializeField, Min(1)] private int m_MaxLines = 200;
    [SerializeField] private Color m_ErrorColor = Color.tomato;

    private KommandExecutor m_KommandExecutor;
    private readonly Queue<string> m_Lines = new Queue<string>();
    private bool m_ScrollToBottomPending;

    // Optional modules on the same GameObject
    private KommandHistory m_History;
    private KommandWordDeletion m_WordDeletion;
    private KommandAutocomplete m_Autocomplete;

    public bool IsOpen => m_Panel.activeSelf;

    // Runs the commands, for @s and ~. If none was set (or it was set to null), the first KommandEntity marked as player
    public GameObject Executor
    {
        get => m_Executor != null ? m_Executor : GetFirstPlayer();
        set => m_Executor = value;
    }

    public IEnumerable<KommandDefinitionSO> Definitions => m_KommandExecutor.Definitions;

    // Read by the modules
    public string InputText => m_InputField.text;
    public int InputCaret => m_InputField.stringPosition;
    public bool InputHasSelection => m_InputField.selectionStringAnchorPosition != m_InputField.selectionStringFocusPosition;

    // Up and Down move through the autocomplete matches while they are shown, instead of the history
    public bool IsShowingMatches => m_Autocomplete != null && m_Autocomplete.IsShowingMatches;

    public event Action<string> OnInputSubmitted;
    public static event Action<bool> OnOpenChanged;

    #region Unity Methods
    private void Awake()
    {
        m_KommandExecutor = new KommandExecutor(m_Registry.Definitions);
        m_History = GetComponent<KommandHistory>();
        m_WordDeletion = GetComponent<KommandWordDeletion>();
        m_Autocomplete = GetComponent<KommandAutocomplete>();
        m_InputField.onFocusSelectAll = false;
        m_InputField.richText = false; // Shows what the player types, tags included
        RefreshOutput();
        SetOpen(false);
    }

    private void OnEnable()
    {
        m_InputField.onSubmit.AddListener(OnSubmit);

        if (m_History != null)
            m_History.OnInputRecalled += ReplaceInput;

        if (m_WordDeletion != null)
            m_WordDeletion.OnWordDeleted += ApplyWordDeletion;

        if (m_Autocomplete != null)
            m_Autocomplete.OnInputCompleted += ReplaceInput;
    }

    private void OnDisable()
    {
        m_InputField.onSubmit.RemoveListener(OnSubmit);

        if (m_History != null)
            m_History.OnInputRecalled -= ReplaceInput;

        if (m_WordDeletion != null)
            m_WordDeletion.OnWordDeleted -= ApplyWordDeletion;

        if (m_Autocomplete != null)
            m_Autocomplete.OnInputCompleted -= ReplaceInput;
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

        ScrollToBottomIfPending();
    }
    #endregion

    #region Opening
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
    #endregion

    #region Commands
    private void OnSubmit(string input)
    {
        // Enter picks the selected autocomplete match instead of running the command
        if (IsShowingMatches)
        {
            m_Autocomplete.AcceptSelectedMatch();
            m_InputField.ActivateInputField();
            return;
        }

        // Cleared first so a second submit in the same frame sees an empty field
        m_InputField.text = string.Empty;
        m_InputField.ActivateInputField();

        OnInputSubmitted?.Invoke(input);

        if (string.IsNullOrWhiteSpace(input)) return;

        WriteLine($"> {input}");
        m_KommandExecutor.Execute(input, Executor, this);
    }

    private static GameObject GetFirstPlayer()
    {
        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        return player != null ? player.gameObject : null;
    }

    public bool TryGetDefinition(string name, out KommandDefinitionSO definition)
    {
        return m_KommandExecutor.TryGetDefinition(name, out definition);
    }

    public IEnumerable<string> GetSuggestions(KommandParameterType parameterType)
    {
        return m_KommandExecutor.GetSuggestions(parameterType);
    }
    #endregion

    #region Modules
    private void ReplaceInput(string text)
    {
        m_InputField.text = text;
        m_InputField.MoveTextEnd(false);
    }

    private void ApplyWordDeletion(string text, int caret)
    {
        m_InputField.text = text;
        m_InputField.stringPosition = caret;
    }
    #endregion

    #region Output
    public void WriteLine(string message)
    {
        AddLine(KommandRichText.Escape(message));
    }

    public void WriteError(string message)
    {
        AddLine($"<color=#{ColorUtility.ToHtmlStringRGB(m_ErrorColor)}>{KommandRichText.Escape(message)}</color>");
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

    // Waits until the end of the frame so the content already has the height of the new lines
    private void ScrollToBottomIfPending()
    {
        if (!m_ScrollToBottomPending || m_OutputScrollRect == null) return;

        LayoutRebuilder.ForceRebuildLayoutImmediate(m_OutputScrollRect.content);
        m_OutputScrollRect.StopMovement();
        m_OutputScrollRect.verticalNormalizedPosition = 0f;
        m_ScrollToBottomPending = false;
    }
    #endregion
}

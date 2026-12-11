using System;
using TMPro;
using UnityEngine;

public sealed class KommandConsole : MonoBehaviour
{
    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TMP_InputField m_InputField;

    public bool IsOpen => m_Panel.activeSelf;

    public static event Action<bool> OnOpenChanged;

    private void Awake()
    {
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

    // Placeholder until commands are executed
    private void OnSubmit(string input)
    {
        Debug.Log($"> {input}");
        SetOpen(false);
    }

    public void SetOpen(bool open)
    {
        m_Panel.SetActive(open);

        if (open)
        {
            m_InputField.text = string.Empty;
            m_InputField.ActivateInputField();
        }
        else
            m_InputField.DeactivateInputField();

        OnOpenChanged?.Invoke(open);
    }
}

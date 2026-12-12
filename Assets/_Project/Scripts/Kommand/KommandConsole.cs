using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class KommandConsole : MonoBehaviour
{
    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TMP_InputField m_InputField;
    [SerializeField] private GameObject m_Executor;

    // TODO: Replace with the registry once it finds the definitions automatically
    [SerializeField] private List<KommandDefinitionSO> m_Definitions = new List<KommandDefinitionSO>();

    private KommandExecutor m_KommandExecutor;

    public bool IsOpen => m_Panel.activeSelf;

    public static event Action<bool> OnOpenChanged;

    private void Awake()
    {
        m_KommandExecutor = new KommandExecutor(m_Definitions);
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

    private void OnSubmit(string input)
    {
        // TODO: Write the input and output in the console UI instead of the Unity console
        Debug.Log($"> {input}");
        m_KommandExecutor.Execute(input, m_Executor, Debug.Log, Debug.LogWarning);

        // TODO: Keep the console open once it shows the output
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

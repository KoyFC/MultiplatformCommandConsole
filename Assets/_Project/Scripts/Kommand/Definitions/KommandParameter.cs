using System;
using UnityEngine;

[Serializable]
public struct KommandParameter
{
    [SerializeField] private string m_Name;
    [SerializeField] private KommandParameterType m_Type;
    [SerializeField] private bool m_IsOptional;
    [SerializeField] private string m_DefaultValue;
    [SerializeField] private string m_Description;

    public string Name => m_Name;
    public KommandParameterType Type => m_Type;
    public bool IsOptional => m_IsOptional;
    public string DefaultValue => m_DefaultValue;
    public string Description => m_Description;

    // <name> if required, [name] if optional
    public string GetUsage()
    {
        return m_IsOptional ? $"[{m_Name}]" : $"<{m_Name}>";
    }
}

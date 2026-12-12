using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[CreateAssetMenu(menuName = "Kommand/Kommand Definition", fileName = "NewKommand")]
public sealed class KommandDefinitionSO : ScriptableObject
{
    [SerializeField] private string m_PrimaryName;
    [SerializeField] private List<string> m_Aliases = new List<string>();
    [SerializeField, TextArea] private string m_Description;
    [SerializeField] private List<KommandParameter> m_Parameters = new List<KommandParameter>();

    public string PrimaryName => m_PrimaryName;
    public IEnumerable<string> Aliases => m_Aliases.Where(alias => !string.IsNullOrWhiteSpace(alias)); // Skips the empty entries left in the inspector
    public string Description => m_Description;
    public IReadOnlyList<KommandParameter> Parameters => m_Parameters;

    public IEnumerable<string> GetAllNames()
    {
        yield return m_PrimaryName;

        foreach (string alias in Aliases)
            yield return alias;
    }

    // tp <targets> <destination>
    public string GetUsage()
    {
        StringBuilder usage = new StringBuilder(m_PrimaryName);

        foreach (KommandParameter parameter in m_Parameters)
            usage.Append(parameter.IsOptional ? $" [{parameter.Name}]" : $" <{parameter.Name}>");

        return usage.ToString();
    }

    private void OnValidate()
    {
        m_PrimaryName = m_PrimaryName?.ToLowerInvariant();

        for (int index = 0; index < m_Aliases.Count; index++)
            m_Aliases[index] = m_Aliases[index]?.ToLowerInvariant();
    }
}

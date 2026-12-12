using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Kept up to date by the editor, don't edit it by hand
public sealed class KommandRegistrySO : ScriptableObject
{
    [SerializeField] private List<KommandDefinitionSO> m_Definitions = new List<KommandDefinitionSO>();

    public IReadOnlyList<KommandDefinitionSO> Definitions => m_Definitions;

#if UNITY_EDITOR
    // Returns false when nothing changed, so the asset isn't saved on every import
    public bool TrySetDefinitions(List<KommandDefinitionSO> definitions)
    {
        if (m_Definitions.SequenceEqual(definitions)) return false;

        m_Definitions = definitions;
        return true;
    }
#endif
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawner : Singleton<EnemySpawner>
{
    [SerializeField] private BalloonTypeSO[] m_Types;

    public IEnumerable<string> TypeNames => m_Types.Select(type => type.name.ToLowerInvariant());

    public bool TryGetType(string typeName, out BalloonTypeSO type)
    {
        type = Array.Find(m_Types, candidate => candidate.name.Equals(typeName, StringComparison.OrdinalIgnoreCase));
        return type != null;
    }
}

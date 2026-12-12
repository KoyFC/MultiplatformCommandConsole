using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Kept up to date by the entities themselves, so no selector has to search the scene
public static class KommandEntityRegistry
{
    private static readonly List<KommandEntity> s_Entities = new List<KommandEntity>();

    public static IReadOnlyList<KommandEntity> Entities => s_Entities;
    public static IEnumerable<KommandEntity> Players => s_Entities.Where(entity => entity.IsPlayer);

    public static void Register(KommandEntity entity)
    {
        if (!s_Entities.Contains(entity))
            s_Entities.Add(entity);
    }

    public static void Unregister(KommandEntity entity)
    {
        s_Entities.Remove(entity);
    }

    // Domain reload is disabled, so entries from the last Play Mode session would stay
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearOnPlay()
    {
        s_Entities.Clear();
    }
}

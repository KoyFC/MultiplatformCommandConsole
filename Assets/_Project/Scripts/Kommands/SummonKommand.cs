using UnityEngine;

public static class SummonKommand
{
    [Kommand("summon")]
    private static void Summon(KommandContext context)
    {
        string entityName = context.Get<string>(SummonParameters.Name);
        KommandPosition position = context.Get<KommandPosition>(SummonParameters.Position); // Optional, but always set: its default value in the asset is ~ ~ ~2

        // Unlike tp, ~ is relative to the executor, so it fails without one
        if (!context.TryResolvePosition(position, out Vector3 point)) return;

        GameObject entity = GameObject.CreatePrimitive(PrimitiveType.Cube);
        entity.name = entityName;
        entity.transform.position = point;
        entity.AddComponent<KommandEntity>();
        entity.AddComponent<Breakable>();

        context.Reply($"Summoned {entityName} at {point}.");
    }
}

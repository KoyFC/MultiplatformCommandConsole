using UnityEngine;

public static class BalloonKommand
{
    [Kommand("balloon")]
    private static void Balloon(KommandContext context)
    {
        string typeName = context.Get<string>(BalloonParameters.Type);
        KommandPosition position = context.Get<KommandPosition>(BalloonParameters.Position); // Its default value in the asset is ~ ~ ~5

        EnemySpawner spawner = EnemySpawner.Instance;
        if (spawner == null)
        {
            context.Error("The scene has no EnemySpawner.");
            return;
        }

        if (!spawner.TryGetType(typeName, out BalloonTypeSO type))
        {
            context.Error($"Unknown balloon '{typeName}'. Available: {string.Join(", ", spawner.TypeNames)}");
            return;
        }

        if (!context.TryResolvePosition(position, out Vector3 point)) return;

        type.Spawn(point);
        context.Reply($"Spawned {type.name} at {point}.");
    }
}

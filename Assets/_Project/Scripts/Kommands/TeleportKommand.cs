using System.Collections.Generic;
using UnityEngine;

public static class TeleportKommand
{
    [Kommand("tp")]
    private static void Teleport(KommandContext context)
    {
        IReadOnlyList<GameObject> targets = context.Get<IReadOnlyList<GameObject>>(TeleportParameters.Targets);
        KommandPosition destination = context.Get<KommandPosition>(TeleportParameters.Destination);

        // ~ is relative to each target, so "tp @e ~ ~5 ~" lifts every entity from where it is
        foreach (GameObject target in targets)
            target.transform.position = destination.Resolve(target.transform.position);

        // A CharacterController keeps its old position until the transforms are synced
        Physics.SyncTransforms();

        context.Reply($"Teleported {targets.Count} target(s) to {destination}.");
    }
}

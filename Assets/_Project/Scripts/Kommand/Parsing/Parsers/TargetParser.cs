using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// @s (executor), @p (nearest player), @r (random player), @a (all players), @e (all entities) or an entity name
public sealed class TargetParser : IArgumentParser, IArgumentSuggester
{
    private static readonly string[] SELECTORS = { "@a", "@e", "@p", "@r", "@s" };

    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        string token = tokens.Dequeue();
        List<GameObject> targets = new List<GameObject>();
        value = targets;
        errorMessage = null;

        switch (token)
        {
            case "@s":
                if (context.Executor == null)
                {
                    errorMessage = "@s needs an executor";
                    return false;
                }

                targets.Add(context.Executor);
                return true;

            case "@p":
                KommandEntity nearest = KommandEntityRegistry.Players
                    .OrderBy(player => Vector3.SqrMagnitude(player.transform.position - context.Origin))
                    .FirstOrDefault();

                if (nearest != null)
                    targets.Add(nearest.gameObject);
                break;

            case "@r":
                KommandEntity[] players = KommandEntityRegistry.Players.ToArray();

                if (players.Length > 0)
                    targets.Add(players[Random.Range(0, players.Length)].gameObject);
                break;

            case "@a":
                targets.AddRange(KommandEntityRegistry.Players.Select(player => player.gameObject));
                break;

            case "@e":
                targets.AddRange(KommandEntityRegistry.Entities.Select(entity => entity.gameObject));
                break;

            default:
                if (token.StartsWith("@"))
                {
                    errorMessage = $"Unknown selector '{token}'";
                    return false;
                }

                targets.AddRange(KommandEntityRegistry.Entities.Where(entity => entity.name == token).Select(entity => entity.gameObject));
                break;
        }

        if (targets.Count == 0)
            errorMessage = $"No targets matched '{token}'";

        return targets.Count > 0;
    }

    // The selectors, then the entity names
    public IEnumerable<string> GetSuggestions(KommandExecutor kommandExecutor)
    {
        IEnumerable<string> names = KommandEntityRegistry.Entities.Select(entity => entity.name).Distinct().OrderBy(name => name);
        return SELECTORS.Concat(names);
    }
}

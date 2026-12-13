using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// @s (executor), @p (nearest player), @r (random player), @a (all players), @e (all entities) or an entity name
// Optional filters: @e[tag=Enemy,name!=Zombie]
public sealed class TargetParser : IArgumentParser, IArgumentSuggester
{
    private static readonly string[] SELECTORS = { "@a", "@e", "@p", "@r", "@s" };

    public bool TryParse(Queue<string> tokens, KommandContext context, out object value, out string errorMessage)
    {
        string token = tokens.Dequeue();
        value = null;

        // "@e[tag=Enemy]" is the selector "@e" and the filters "tag=Enemy". The tokenizer already checked the brackets
        string selector = token;
        string filters = string.Empty;
        int bracketIndex = token.IndexOf('[');

        if (bracketIndex >= 0)
        {
            selector = token.Substring(0, bracketIndex);
            filters = token.Substring(bracketIndex + 1).TrimEnd(']');
        }

        if (selector.StartsWith("@") && !SELECTORS.Contains(selector))
        {
            errorMessage = $"Unknown selector '{selector}'";
            return false;
        }

        if (selector == "@s" && context.Executor == null)
        {
            errorMessage = "@s needs an executor";
            return false;
        }

        List<GameObject> targets = GetCandidates(selector, context).ToList();

        foreach (string filter in filters.Split(','))
        {
            if (string.IsNullOrWhiteSpace(filter)) continue;
            if (!TryApplyFilter(filter, targets, out errorMessage)) return false;
        }

        if (targets.Count == 0)
        {
            errorMessage = $"No targets matched '{token}'";
            return false;
        }

        // After the filters, so @p[tag=Enemy] is the nearest player with that tag
        if (selector == "@p")
            targets = new List<GameObject> { GetNearest(targets, context.Origin) };
        else if (selector == "@r")
            targets = new List<GameObject> { targets[Random.Range(0, targets.Count)] };

        value = targets;
        errorMessage = null;
        return true;
    }

    private static IEnumerable<GameObject> GetCandidates(string selector, KommandContext context)
    {
        switch (selector)
        {
            case "@s": return new[] { context.Executor };
            case "@e": return KommandEntityRegistry.Entities.Select(entity => entity.gameObject);
            // @p and @r start with every player and keep one after the filters
            case "@p":
            case "@r":
            case "@a": return KommandEntityRegistry.Players.Select(player => player.gameObject);
            default:
                return KommandEntityRegistry.Entities
                    .Where(entity => entity.name == selector)
                    .Select(entity => entity.gameObject);
        }
    }

    private static GameObject GetNearest(List<GameObject> targets, Vector3 origin)
    {
        return targets.OrderBy(target => Vector3.Distance(target.transform.position, origin)).First();
    }

    // Removes the targets that don't pass the filter
    private static bool TryApplyFilter(string filter, List<GameObject> targets, out string errorMessage)
    {
        // "tag!=Enemy" splits into "tag!" and "Enemy"
        string[] parts = filter.Split('=');
        string key = parts[0].Trim();
        string expected = parts.Length > 1 ? parts[1].Trim() : string.Empty;
        bool isExcluded = key.EndsWith("!");

        if (isExcluded)
            key = key.TrimEnd('!').Trim();

        if (key != "tag" && key != "name")
        {
            errorMessage = $"Unknown filter '{key}'";
            return false;
        }

        if (expected.Length == 0)
        {
            errorMessage = $"Filter '{key}' needs a value";
            return false;
        }

        targets.RemoveAll(target => !PassesFilter(target, key, expected, isExcluded));
        errorMessage = null;
        return true;
    }

    // tag=Enemy passes the targets with that tag and tag!=Enemy the ones without it. The same for name
    private static bool PassesFilter(GameObject target, string key, string expected, bool isExcluded)
    {
        string actual = key == "tag" ? target.tag : target.name;
        return isExcluded ? actual != expected : actual == expected;
    }

    // The selectors, then the entity names
    public IEnumerable<string> GetSuggestions(KommandExecutor kommandExecutor)
    {
        IEnumerable<string> names = KommandEntityRegistry.Entities
            .Select(entity => entity.name)
            .Distinct()
            .OrderBy(name => name);

        return SELECTORS.Concat(names);
    }
}

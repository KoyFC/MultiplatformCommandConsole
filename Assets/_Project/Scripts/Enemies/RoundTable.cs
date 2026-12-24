using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class RoundTable
{
    public struct Group
    {
        public string Type;
        public int Count;
        public float Interval;
        public float Delay; // Seconds from the start of the round
    }

    // One list of groups per round, read from Resources/Rounds.csv
    public static List<List<Group>> Load()
    {
        List<List<Group>> rounds = new List<List<Group>>();
        TextAsset file = Resources.Load<TextAsset>("Rounds");
        if (file == null)
        {
            Debug.LogError("Rounds.csv is missing from Resources.");
            return rounds;
        }

        string[] lines = file.text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0) continue;

            if (!TryParse(line, out int round, out Group group) || round < 1 || round < rounds.Count || round > rounds.Count + 1)
            {
                Debug.LogError($"Rounds.csv line {i + 1} is invalid: {line}");
                continue;
            }

            if (round > rounds.Count) rounds.Add(new List<Group>());
            rounds[round - 1].Add(group);
        }

        return rounds;
    }

    private static bool TryParse(string line, out int round, out Group group)
    {
        round = 0;
        group = new Group();
        string[] fields = line.Split(',');
        if (fields.Length != 5) return false;

        group.Type = fields[1].Trim();
        CultureInfo culture = CultureInfo.InvariantCulture;
        return int.TryParse(fields[0], NumberStyles.Integer, culture, out round)
            && int.TryParse(fields[2], NumberStyles.Integer, culture, out group.Count) && group.Count > 0
            && float.TryParse(fields[3], NumberStyles.Float, culture, out group.Interval) && group.Interval >= 0f
            && float.TryParse(fields[4], NumberStyles.Float, culture, out group.Delay) && group.Delay >= 0f;
    }
}

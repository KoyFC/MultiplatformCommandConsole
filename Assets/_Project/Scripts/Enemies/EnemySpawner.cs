using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public enum SpawnMode { Infinite, Rounds }

public class EnemySpawner : Singleton<EnemySpawner>
{
    private const float MIN_SPAWN_INTERVAL = 0.5f;
    private const float INTERVAL_GROWTH = 0.25f; // Per minute, like the two below
    private const float ALIVE_GROWTH = 4f;
    private const float HEALTH_GROWTH = 0.15f;
    private const int ALIVE_LIMIT = 60;
    private const float ROUND_PAUSE = 3f;
    private const int REPEATED_ROUNDS = 10; // After the last round, the last ones repeat
    private const float LAP_GROWTH = 0.5f;
    private const int SPEED_ROUNDS = 5; // The speed grows each time this many rounds pass
    private const float SPEED_GROWTH = 0.1f;
    private const float MAX_SPEED_MULTIPLIER = 2f;

    private static SpawnMode s_Mode; // Kept when the scene reloads, so dying stays in the same mode

    [SerializeField] private BalloonTypeSO[] m_Types; // From easiest to hardest
    [SerializeField] private float m_SpawnInterval = 4f;
    [SerializeField] private float m_SpawnDistance = 22f;
    [Tooltip("Seconds that each round of infinite mode lasts. Each one unlocks a harder type.")]
    [SerializeField] private float m_UnlockInterval = 40f;
    [SerializeField] private int m_MaxAlive = 20;

    private List<List<RoundTable.Group>> m_Rounds;
    private int m_Round;
    private int m_PendingGroups;
    private float m_ModeStartTime;
    private float m_LapMultiplier = 1f;

    public IEnumerable<string> TypeNames => m_Types.Select(type => type.name.ToLowerInvariant());
    public SpawnMode Mode => s_Mode;
    public float SpeedMultiplier { get; private set; } = 1f;
    public int Round
    {
        get => m_Round;
        private set
        {
            m_Round = value;
            SpeedMultiplier = Mathf.Min(MAX_SPEED_MULTIPLIER, 1f + SPEED_GROWTH * (value / SPEED_ROUNDS));
        }
    }
    public int RoundCount => m_Rounds.Count;
    public float HealthMultiplier => s_Mode == SpawnMode.Infinite ? 1f + HEALTH_GROWTH * Minutes : m_LapMultiplier;
    private float Minutes => (Time.time - m_ModeStartTime) / 60f;

    public event Action OnModeChanged; // Also raised when each round starts
    public event Action OnRoundsCompleted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetMode()
    {
        s_Mode = SpawnMode.Infinite;
    }

    public static void SelectMode(SpawnMode mode)
    {
        s_Mode = mode;
    }

    protected override void Awake()
    {
        base.Awake();
        m_Rounds = RoundTable.Load();
    }

    private void Start()
    {
        // Only infinite mode opens with the balloons placed in the scene
        if (s_Mode == SpawnMode.Rounds) SetMode(s_Mode);
        else StartMode(s_Mode, 1);
    }

    public bool TryGetType(string typeName, out BalloonTypeSO type)
    {
        type = Array.Find(m_Types, candidate => candidate.name.Equals(typeName, StringComparison.OrdinalIgnoreCase));
        return type != null;
    }

    public void SetMode(SpawnMode mode, int round = 1)
    {
        StopAllCoroutines();

        // Released instead of popped, so they give no XP
        // Backwards, releasing one removes it from the list
        for (int i = Balloon.Active.Count - 1; i >= 0; i--)
        {
            PrefabPool.Release(Balloon.Active[i]);
        }

        StartMode(mode, round);
    }

    private void StartMode(SpawnMode mode, int round)
    {
        s_Mode = mode;
        Round = round;
        m_ModeStartTime = Time.time;
        m_LapMultiplier = 1f;
        m_PendingGroups = 0;

        if (mode == SpawnMode.Rounds)
        {
            StartCoroutine(RunRounds());
        }
        else
        {
            StartCoroutine(RunInfinite());
            StartCoroutine(CountInfiniteRounds());
        }

        OnModeChanged?.Invoke();
    }

    private IEnumerator RunInfinite()
    {
        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(MIN_SPAWN_INTERVAL, m_SpawnInterval / (1f + INTERVAL_GROWTH * Minutes)));
            SpawnRandom();
        }
    }

    // These rounds advance with the time, not when all the balloons are popped
    private IEnumerator CountInfiniteRounds()
    {
        while (true)
        {
            yield return new WaitForSeconds(m_UnlockInterval);
            Round++;
            OnModeChanged?.Invoke();
        }
    }

    private IEnumerator RunRounds()
    {
        while (m_Rounds.Count > 0)
        {
            int extraRound = Round - m_Rounds.Count - 1; // Negative until the table runs out
            int index = Round - 1;
            int lap = 0;
            if (extraRound >= 0)
            {
                int repeated = Mathf.Min(REPEATED_ROUNDS, m_Rounds.Count);
                index = m_Rounds.Count - repeated + extraRound % repeated;
                lap = 1 + extraRound / repeated;
            }

            m_LapMultiplier = 1f + LAP_GROWTH * lap;
            OnModeChanged?.Invoke();

            foreach (RoundTable.Group group in m_Rounds[index])
            {
                if (!TryGetType(group.Type, out BalloonTypeSO type))
                {
                    Debug.LogError($"Rounds.csv has an unknown balloon '{group.Type}'.");
                    continue;
                }

                m_PendingGroups++;
                StartCoroutine(SpawnGroup(type, Mathf.CeilToInt(group.Count * m_LapMultiplier), group.Interval, group.Delay));
            }

            yield return new WaitUntil(() => m_PendingGroups == 0 && Balloon.Active.Count == 0);
            if (Round == m_Rounds.Count) OnRoundsCompleted?.Invoke();
            yield return new WaitForSeconds(ROUND_PAUSE);
            Round++;
        }
    }

    private IEnumerator SpawnGroup(BalloonTypeSO type, int count, float interval, float delay)
    {
        yield return new WaitForSeconds(delay);

        for (int i = 0; i < count; i++)
        {
            if (i > 0) yield return new WaitForSeconds(interval);

            // Waits without losing any balloon
            while (Balloon.Active.Count >= ALIVE_LIMIT || !KommandEntityRegistry.Players.Any())
                yield return null;

            Spawn(type);
        }

        m_PendingGroups--;
    }

    private void SpawnRandom()
    {
        int maxAlive = Mathf.Min(ALIVE_LIMIT, m_MaxAlive + (int)(ALIVE_GROWTH * Minutes));
        if (Balloon.Active.Count >= maxAlive) return;

        // The nested roll makes the hardest types the rarest
        int unlocked = Mathf.Min(Round, m_Types.Length);
        Spawn(m_Types[Random.Range(0, Random.Range(1, unlocked + 1))]);
    }

    private void Spawn(BalloonTypeSO type)
    {
        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        if (player == null) return;

        Vector3 offset = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * m_SpawnDistance;
        Vector3 position = player.transform.position + offset;

        // Already at its height, or the biggest ones would rise out of the ground
        position.y = player.GetComponent<Collider>().bounds.min.y + type.Prefab.GetComponent<EnemyChase>().HoverHeight;
        type.Spawn(position);
    }
}

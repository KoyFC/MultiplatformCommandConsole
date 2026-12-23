using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : Singleton<EnemySpawner>
{
    [SerializeField] private BalloonTypeSO[] m_Types; // From easiest to hardest
    [SerializeField] private float m_SpawnInterval = 4f;
    [SerializeField] private float m_SpawnDistance = 22f;
    [SerializeField] private float m_UnlockInterval = 40f;
    [SerializeField] private int m_MaxAlive = 20;

    public IEnumerable<string> TypeNames => m_Types.Select(type => type.name.ToLowerInvariant());

    private void Start()
    {
        InvokeRepeating(nameof(SpawnRandom), m_SpawnInterval, m_SpawnInterval);
    }

    public bool TryGetType(string typeName, out BalloonTypeSO type)
    {
        type = Array.Find(m_Types, candidate => candidate.name.Equals(typeName, StringComparison.OrdinalIgnoreCase));
        return type != null;
    }

    private void SpawnRandom()
    {
        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        if (player == null || FindObjectsByType<Balloon>().Length >= m_MaxAlive) return;

        // The nested roll makes the hardest types the rarest
        int unlocked = Mathf.Min(1 + (int)(Time.timeSinceLevelLoad / m_UnlockInterval), m_Types.Length);
        BalloonTypeSO type = m_Types[Random.Range(0, Random.Range(1, unlocked + 1))];

        Vector3 offset = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * m_SpawnDistance;
        type.Spawn(player.transform.position + offset);
    }
}

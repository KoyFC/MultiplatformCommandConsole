using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Moves all the enemies in a single loop
public class EnemyManager : LazySingleton<EnemyManager>
{
    private readonly List<EnemyChase> m_Enemies = new List<EnemyChase>();
    private Transform m_Camera;
    private Collider m_PlayerCollider;
    private IDamageable m_Player;
    private PlayerParry m_PlayerParry;
    private PlayerAura m_PlayerAura;

    public IReadOnlyList<EnemyChase> Enemies => m_Enemies;

    public void Add(EnemyChase enemy)
    {
        m_Enemies.Add(enemy);
    }

    public void Remove(EnemyChase enemy)
    {
        m_Enemies.Remove(enemy);
    }

    public bool TryGetPlayerBounds(out Bounds bounds)
    {
        if (m_PlayerCollider == null) FindPlayer();

        bounds = m_PlayerCollider != null ? m_PlayerCollider.bounds : default;
        return m_PlayerCollider != null;
    }

    private void FixedUpdate()
    {
        if (!TryGetPlayerBounds(out Bounds player)) return;

        if (m_Camera == null) m_Camera = Camera.main.transform;
        Vector3 cameraUp = m_Camera.up;
        float speedMultiplier = EnemySpawner.Instance != null ? EnemySpawner.Instance.SpeedMultiplier : 1f;

        float barrierRadius = m_PlayerAura != null && m_PlayerAura.IsActive ? m_PlayerAura.BarrierRadius : 0f;

        // Backwards, a parry can pop an enemy, which removes it and adds its children
        for (int i = m_Enemies.Count - 1; i >= 0; i--)
        {
            if (i < m_Enemies.Count) m_Enemies[i].Tick(player, cameraUp, speedMultiplier, barrierRadius, m_Player, m_PlayerParry);
        }
    }

    private void FindPlayer()
    {
        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        if (player == null) return;

        m_PlayerCollider = player.GetComponent<Collider>();
        m_Player = player.GetComponent<IDamageable>();
        m_PlayerParry = player.GetComponent<PlayerParry>();
        m_PlayerAura = player.GetComponent<PlayerAura>();
    }
}

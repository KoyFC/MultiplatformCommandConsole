using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int m_MaxHealth = 100;
    [SerializeField] private float m_InvulnerableTime = 0.5f;

    private float m_VulnerableTime;
    private float m_HurtEndTime;

    public int MaxHealth => m_MaxHealth;
    public int Health { get; private set; }
    public bool IsInvincible { get; set; }
    public bool IsHurt => Health > 0 && Time.time < m_HurtEndTime;
    public event Action OnHealthChanged;
    public event Action OnDied;
    public event Action OnDamaged;

    private void Awake()
    {
        Health = m_MaxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsInvincible || Health <= 0 || Time.time < m_VulnerableTime) return;

        m_VulnerableTime = Time.time + m_InvulnerableTime;
        m_HurtEndTime = m_VulnerableTime;
        SetHealth(Health - amount);
        OnDamaged?.Invoke();
    }

    public void MakeInvulnerable(float seconds)
    {
        m_VulnerableTime = Mathf.Max(m_VulnerableTime, Time.time + seconds);
    }

    public void SetHealth(int health)
    {
        bool wasAlive = Health > 0;
        Health = Mathf.Clamp(health, 0, m_MaxHealth);
        OnHealthChanged?.Invoke();

        if (wasAlive && Health == 0) OnDied?.Invoke();
    }
}

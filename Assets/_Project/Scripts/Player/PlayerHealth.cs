using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int m_MaxHealth = 100;
    [SerializeField] private float m_InvulnerableTime = 0.5f;

    private float m_VulnerableTime;

    public int MaxHealth => m_MaxHealth;
    public int Health { get; private set; }
    public bool IsInvincible { get; set; }
    public event Action OnHealthChanged;

    private void Awake()
    {
        Health = m_MaxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsInvincible || Health <= 0 || Time.time < m_VulnerableTime) return;

        m_VulnerableTime = Time.time + m_InvulnerableTime;
        SetHealth(Health - amount);
    }

    public void SetHealth(int health)
    {
        Health = Mathf.Clamp(health, 0, m_MaxHealth);
        OnHealthChanged?.Invoke();

        if (Health == 0) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

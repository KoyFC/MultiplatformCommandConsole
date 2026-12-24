using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerInputController), typeof(PlayerLevel))]
public class PlayerBoost : MonoBehaviour
{
    [SerializeField] private ParticleSystem m_Particles; // Loops while the boost is active
    [Tooltip("Seconds.")]
    [SerializeField, Min(0.1f)] private float m_Duration = 5f;
    [Tooltip("Seconds that it takes to charge again after it ends.")]
    [SerializeField, Min(0.1f)] private float m_RechargeTime = 20f;

    [Header("While active")]
    [SerializeField, Min(1)] private int m_DamageMultiplier = 2;
    [SerializeField, Min(1f)] private float m_FireRateMultiplier = 1.5f;
    [SerializeField, Min(1f)] private float m_MoveSpeedMultiplier = 1.3f;

    private PlayerInputController m_PlayerInputController;
    private PlayerLevel m_PlayerLevel;
    private bool m_IsActive;

    public float Charge { get; private set; } = 1f; // From 0 to 1, it can only be used when it is full
    public int DamageMultiplier => m_IsActive ? m_DamageMultiplier : 1;
    public float FireRateMultiplier => m_IsActive ? m_FireRateMultiplier : 1f;
    public float MoveSpeedMultiplier => m_IsActive ? m_MoveSpeedMultiplier : 1f;

    public event Action OnChargeChanged;

    private void Awake()
    {
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerLevel = GetComponent<PlayerLevel>();
    }

    private void OnEnable()
    {
        m_PlayerInputController.OnBoostInput += TryBoost;
        m_PlayerLevel.OnLevelUp += Refill;
    }

    private void OnDisable()
    {
        m_PlayerInputController.OnBoostInput -= TryBoost;
        m_PlayerLevel.OnLevelUp -= Refill;

        StopAllCoroutines();
        m_Particles.Stop();
        m_IsActive = false;
        Charge = 1f;
    }

    private void TryBoost()
    {
        if (m_IsActive || Charge < 1f) return;

        StopAllCoroutines(); // The last recharge may still be ending
        StartCoroutine(Boost());
    }

    // If the boost is active, it lasts its whole duration again
    private void Refill()
    {
        Charge = 1f;
        OnChargeChanged?.Invoke();
    }

    private IEnumerator Boost()
    {
        m_IsActive = true;
        m_Particles.Play();
        yield return ChangeCharge(0f, m_Duration);

        m_IsActive = false;
        m_Particles.Stop();
        yield return ChangeCharge(1f, m_RechargeTime);
    }

    private IEnumerator ChangeCharge(float target, float seconds)
    {
        while (Charge != target)
        {
            Charge = Mathf.MoveTowards(Charge, target, Time.deltaTime / seconds);
            OnChargeChanged?.Invoke();
            yield return null;
        }
    }
}

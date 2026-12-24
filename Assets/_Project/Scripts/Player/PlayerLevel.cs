using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public const int MAX_LEVEL = 999;

    [SerializeField, Min(1)] private int m_BaseXpCost = 10;
    [SerializeField, Min(0)] private int m_XpCostPerLevel = 5;
    [SerializeField, Min(0f)] private float m_FireRateStep = 0.1f;
    [Tooltip("Throwing darts is slower than the gun, so it improves faster.")]
    [SerializeField, Min(0f)] private float m_ThrowRateStep = 0.3f;
    [SerializeField, Min(0)] private int m_MaxFireRateSteps = 20;
    [SerializeField, Min(0f)] private float m_RangeStep = 0.05f;
    [SerializeField, Min(0)] private int m_MaxRangeSteps = 40;

    public int Level { get; private set; } = 1;
    public int Xp { get; private set; }
    public int XpToNextLevel => m_BaseXpCost + m_XpCostPerLevel * (Level - 1);

    public int Damage { get; private set; } = 1;
    public float FireRateMultiplier { get; private set; } = 1f;
    public float ThrowRateMultiplier { get; private set; } = 1f;
    public float RangeMultiplier { get; private set; } = 1f;

    public event Action OnChanged;
    public event Action OnLevelUp;

    private void OnEnable()
    {
        Balloon.OnPopped += OnBalloonPopped;
    }

    private void OnDisable()
    {
        Balloon.OnPopped -= OnBalloonPopped;
    }

    public void SetLevel(int level)
    {
        bool isHigher = level > Level;
        Level = Mathf.Clamp(level, 1, MAX_LEVEL);
        Xp = 0;

        UpdateStats();
        OnChanged?.Invoke();
        if (isHigher) OnLevelUp?.Invoke();
    }

    private void OnBalloonPopped(BalloonTypeSO type)
    {
        if (Level >= MAX_LEVEL) return;

        int previousLevel = Level;
        Xp += type.Health;
        while (Level < MAX_LEVEL && Xp >= XpToNextLevel)
        {
            Xp -= XpToNextLevel;
            Level++;
        }

        if (Level == MAX_LEVEL) Xp = 0;
        bool hasLeveledUp = Level > previousLevel;
        if (hasLeveledUp) UpdateStats();

        OnChanged?.Invoke();
        if (hasLeveledUp) OnLevelUp?.Invoke();
    }

    // Even levels improve the damage and odd ones the fire rate, until it reaches its limit. All of them improve the range
    private void UpdateStats()
    {
        int oddLevels = (Level - 1) / 2;
        Damage = 1 + Level / 2 + Mathf.Max(0, oddLevels - m_MaxFireRateSteps);

        int fireRateSteps = Mathf.Min(oddLevels, m_MaxFireRateSteps);
        FireRateMultiplier = 1f + m_FireRateStep * fireRateSteps;
        ThrowRateMultiplier = 1f + m_ThrowRateStep * fireRateSteps;
        RangeMultiplier = 1f + m_RangeStep * Mathf.Min(Level - 1, m_MaxRangeSteps);
    }
}

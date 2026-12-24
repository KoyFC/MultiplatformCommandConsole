using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public const int MAX_LEVEL = 999;

    [SerializeField, Min(1)] private int m_BaseXpCost = 10;
    [SerializeField, Min(0)] private int m_XpCostPerLevel = 5;
    [SerializeField, Min(1)] private int m_LevelsPerDamage = 5;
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

    // The fire rate and the range have a limit, the damage grows forever
    private void UpdateStats()
    {
        Damage = 1 + Level / m_LevelsPerDamage;

        int fireRateSteps = Mathf.Min((Level - 1) / 2, m_MaxFireRateSteps);
        FireRateMultiplier = 1f + m_FireRateStep * fireRateSteps;
        ThrowRateMultiplier = 1f + m_ThrowRateStep * fireRateSteps;
        RangeMultiplier = 1f + m_RangeStep * Mathf.Min(Level - 1, m_MaxRangeSteps);
    }
}

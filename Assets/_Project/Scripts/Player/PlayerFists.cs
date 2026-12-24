using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController), typeof(PlayerDoomMode))]
[RequireComponent(typeof(PlayerLevel), typeof(PlayerBoost))]
public class PlayerFists : MonoBehaviour
{
    [SerializeField] private EnergyWave m_WavePrefab;
    [SerializeField, Min(0.1f)] private float m_PunchInterval = 0.35f;
    [SerializeField, Min(0.1f)] private float m_WaveInterval = 0.8f;
    [SerializeField, Min(1)] private int m_DamageMultiplier = 3;
    [SerializeField, Min(0f)] private float m_SpawnDistance = 0.6f;
    [SerializeField, Min(0f)] private float m_PunchRange = 3f;
    [SerializeField] private LayerMask m_HitLayers;

    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerLevel m_PlayerLevel;
    private PlayerBoost m_PlayerBoost;
    private PlayerGun m_PlayerGun;
    private float m_NextPunchTime;
    private float m_NextWaveTime;
    private bool m_IsRightHand;

    public bool IsSelected { get; private set; }
    public event Action OnSelectionChanged;
    public event Action<bool, bool> OnPunch; // isRightHand, isWave

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerLevel = GetComponent<PlayerLevel>();
        m_PlayerBoost = GetComponent<PlayerBoost>();
        m_PlayerGun = GetComponent<PlayerGun>();
    }

    private void OnEnable()
    {
        m_PlayerInputController.OnPreviousInput += SelectGun;
        m_PlayerInputController.OnNextInput += SelectFists;
    }

    private void OnDisable()
    {
        m_PlayerInputController.OnPreviousInput -= SelectGun;
        m_PlayerInputController.OnNextInput -= SelectFists;
    }

    private void Update()
    {
        if (!m_PlayerDoomMode.IsActive || !IsSelected || !m_PlayerInputController.IsAttackHeld || Time.time < m_NextPunchTime) return;

        Punch();
    }

    private void SelectGun()
    {
        Select(false);
    }

    private void SelectFists()
    {
        Select(true);
    }

    private void Select(bool fists)
    {
        if (!m_PlayerDoomMode.IsActive || IsSelected == fists) return;

        IsSelected = fists;
        OnSelectionChanged?.Invoke();
    }

    private void Punch()
    {
        Collider hit = m_PlayerGun.FindTarget(m_PunchRange, m_HitLayers, IsWithinReach);
        IDamageable target = hit != null ? hit.GetComponentInParent<IDamageable>() : null;
        // The wave has to recharge, but a balloon within reach can always be punched
        if (target == null && Time.time < m_NextWaveTime) return;

        float fireRate = m_PlayerLevel.FireRateMultiplier * m_PlayerBoost.FireRateMultiplier;
        m_NextPunchTime = Time.time + m_PunchInterval / fireRate;
        if (target == null) m_NextWaveTime = Time.time + m_WaveInterval / fireRate;

        int damage = m_PlayerLevel.Damage * m_PlayerBoost.DamageMultiplier * m_DamageMultiplier;
        // A balloon within reach takes the punch itself, otherwise it sends out an energy wave
        if (target != null) target.TakeDamage(damage);
        else LaunchWave(damage);

        m_IsRightHand = !m_IsRightHand;
        ImpactAudio.Play(ImpactSound.Punch);
        OnPunch?.Invoke(m_IsRightHand, target == null);
    }

    // For what already touches the player: it has to be in front, or right on top
    private bool IsWithinReach(Collider target)
    {
        if (target.GetComponentInParent<IDamageable>() == null) return false;

        Vector3 offset = target.bounds.center - transform.position;
        offset.y = 0f;
        return offset.magnitude <= m_CharacterController.radius || Vector3.Dot(offset, transform.forward) > 0f;
    }

    private void LaunchWave(int damage)
    {
        Bounds bounds = m_CharacterController.bounds;
        EnergyWave wave = PrefabPool.Get(m_WavePrefab, bounds.center + transform.forward * m_SpawnDistance, transform.rotation);
        wave.Launch(damage, m_PlayerLevel.RangeMultiplier, bounds.extents.y, m_IsRightHand);
        ImpactAudio.Play(ImpactSound.EnergyWave);
    }
}

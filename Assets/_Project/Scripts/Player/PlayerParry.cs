using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerInputController), typeof(PlayerHealth))]
[RequireComponent(typeof(PlayerLevel), typeof(PlayerBoost))]
[RequireComponent(typeof(PlayerDoomMode), typeof(PlayerFists), typeof(PlayerAura))]
public class PlayerParry : MonoBehaviour
{
    private static readonly int PARRY_HASH = Animator.StringToHash("Parry");
    private static readonly int KICK_HASH = Animator.StringToHash("Kick");
    private const string KICK_LAYER = "Kick";
    private const float KICK_TIME = 0.3f;
    private const float KICK_BLEND_TIME = 0.12f; // The end of the kick, back to what the monkey was doing

    [SerializeField] private Animator m_Animator;
    [SerializeField] private ParticleSystem m_Particles;
    [SerializeField, Min(0f)] private float m_Window = 0.3f;
    [SerializeField, Min(0f)] private float m_Cooldown = 0.8f;
    [SerializeField, Min(1)] private int m_DamageMultiplier = 5;
    [SerializeField, Min(0f)] private float m_PushDistance = 6f;
    [SerializeField, Min(0f)] private float m_InvulnerableTime = 0.5f;
    [Tooltip("In first person the enemies look closer than they are.")]
    [SerializeField, Min(0f)] private float m_DoomReach = 1.5f;

    private PlayerInputController m_PlayerInputController;
    private PlayerHealth m_PlayerHealth;
    private PlayerLevel m_PlayerLevel;
    private PlayerBoost m_PlayerBoost;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerFists m_PlayerFists;
    private PlayerAura m_PlayerAura;
    private float m_WindowEndTime;
    private float m_NextParryTime;
    private Vector3 m_ParticlesPosition;
    private Quaternion m_KickRotation;
    private float m_KickEndTime;
    private int m_KickLayer;

    public bool IsParrying => Time.time < m_WindowEndTime;
    public bool HasConnected { get; private set; } // The last parry already hit something
    public bool IsKicking => Time.time < m_KickEndTime;
    public event Action OnParried;

    private void Awake()
    {
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerHealth = GetComponent<PlayerHealth>();
        m_PlayerLevel = GetComponent<PlayerLevel>();
        m_PlayerBoost = GetComponent<PlayerBoost>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerFists = GetComponent<PlayerFists>();
        m_PlayerAura = GetComponent<PlayerAura>();
        m_ParticlesPosition = m_Particles.transform.localPosition;
    }

    private void Start()
    {
        m_KickLayer = m_Animator.GetLayerIndex(KICK_LAYER);
    }

    private void OnEnable()
    {
        m_PlayerInputController.OnParryInput += StartParry;
        m_PlayerHealth.OnDied += EndKick;
    }

    private void OnDisable()
    {
        m_PlayerInputController.OnParryInput -= StartParry;
        m_PlayerHealth.OnDied -= EndKick;
        StopAllCoroutines();
        m_WindowEndTime = 0f;
        EndKick();
        m_Animator.transform.localRotation = Quaternion.identity;
        if (m_Animator.isActiveAndEnabled) m_Animator.SetLayerWeight(m_KickLayer, 0f);
    }

    // The game freezes on death, the kick would stay on screen
    private void EndKick()
    {
        m_KickEndTime = 0f;
    }

    // After the movement, only the model turns to the enemy it kicks
    private void LateUpdate()
    {
        float weight = Mathf.Clamp01((m_KickEndTime - Time.time) / KICK_BLEND_TIME);
        m_Animator.SetLayerWeight(m_KickLayer, weight);
        m_Animator.transform.rotation = m_PlayerDoomMode.IsActive ? transform.rotation : Quaternion.Slerp(transform.rotation, m_KickRotation, weight);
    }

    private void StartParry()
    {
        if (Time.time < m_NextParryTime || m_PlayerAura.IsActive) return;
        // The gun takes both hands
        if (m_PlayerDoomMode.IsActive && !m_PlayerFists.IsSelected) return;

        HasConnected = false;
        m_WindowEndTime = Time.time + m_Window;
        m_NextParryTime = Time.time + m_Cooldown;
        m_Animator.SetTrigger(PARRY_HASH);
    }

    // How far from touching the player an enemy can be parried
    public float GetReach(Vector3 attackerPosition)
    {
        // Only the first one, the rest are about to be pushed away
        if (!m_PlayerDoomMode.IsActive || !IsParrying || HasConnected) return 0f;

        bool isAhead = Vector3.Dot(attackerPosition - transform.position, transform.forward) > 0f;
        return isAhead ? m_DoomReach : 0f;
    }

    // Called by an enemy right before it hurts the player
    public bool TryParry(IDamageable attacker, Vector3 attackerPosition)
    {
        if (!IsParrying) return false;

        m_NextParryTime = Time.time; // Only a miss has to wait
        HasConnected = true;
        m_PlayerHealth.MakeInvulnerable(m_InvulnerableTime);
        Kick(attackerPosition);
        m_Particles.Play();
        ImpactAudio.Play(ImpactSound.Parry);
        OnParried?.Invoke();

        attacker.TakeDamage(m_PlayerLevel.Damage * m_PlayerBoost.DamageMultiplier * m_DamageMultiplier);
        StartCoroutine(PushEnemies());
        return true;
    }

    private void Kick(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        m_KickRotation = direction == Vector3.zero ? transform.rotation : Quaternion.LookRotation(direction);
        m_KickEndTime = Time.time + KICK_TIME;
        m_Animator.SetLayerWeight(m_KickLayer, 1f);
        m_Animator.Play(KICK_HASH, m_KickLayer, 0f);

        // The sparks come from the foot, which in doom mode is always ahead
        Quaternion footRotation = m_PlayerDoomMode.IsActive ? transform.rotation : m_KickRotation;
        m_Particles.transform.position = transform.position + footRotation * m_ParticlesPosition;
    }

    // Waits for the children of the balloon that was just popped
    private IEnumerator PushEnemies()
    {
        yield return new WaitForFixedUpdate();
        EnemyChase.PushAllAway(transform.position, m_PushDistance);
    }
}

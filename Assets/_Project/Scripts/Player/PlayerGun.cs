using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController), typeof(PlayerDoomMode))]
[RequireComponent(typeof(PlayerAmmo), typeof(PlayerLevel), typeof(PlayerBoost))]
[RequireComponent(typeof(PlayerFists))]
public class PlayerGun : MonoBehaviour
{
    private const float GROUND_CLEARANCE = 0.1f;

    [SerializeField] private float m_FireInterval = 0.1f;
    [SerializeField] private float m_Range = 100f;
    [SerializeField] private float m_ShotRadius = 0.1f;
    [SerializeField] private LayerMask m_HitLayers;

    private readonly Collider[] m_Overlaps = new Collider[8];
    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerAmmo m_PlayerAmmo;
    private PlayerLevel m_PlayerLevel;
    private PlayerBoost m_PlayerBoost;
    private PlayerFists m_PlayerFists;
    private float m_NextShotTime;

    public event Action OnShot;

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerAmmo = GetComponent<PlayerAmmo>();
        m_PlayerLevel = GetComponent<PlayerLevel>();
        m_PlayerBoost = GetComponent<PlayerBoost>();
        m_PlayerFists = GetComponent<PlayerFists>();
    }

    private void Update()
    {
        if (m_PlayerFists.IsSelected) return;
        if (!m_PlayerDoomMode.IsActive || !m_PlayerInputController.IsAttackHeld || Time.time < m_NextShotTime) return;
        if (!m_PlayerAmmo.TryUse()) return;

        m_NextShotTime = Time.time + m_FireInterval / (m_PlayerLevel.FireRateMultiplier * m_PlayerBoost.FireRateMultiplier);
        Shoot();
    }

    private void Shoot()
    {
        Collider target = FindTarget(m_Range, m_HitLayers);
        if (target != null) target.GetComponentInParent<IDamageable>()?.TakeDamage(m_PlayerLevel.Damage * m_PlayerBoost.DamageMultiplier);

        OnShot?.Invoke();
    }

    // The view can't tilt, so it covers everything from the feet to the eyes, like Doom's vertical auto-aim
    public Collider FindTarget(float range, LayerMask layers, Predicate<Collider> canTouch = null)
    {
        // Not the camera position, while it blends into doom mode it is behind the player, who would shoot themselves
        Vector3 top = transform.position;
        top.y = Mathf.Min(Camera.main.transform.position.y, m_CharacterController.bounds.max.y);
        Vector3 bottom = top;
        bottom.y = m_CharacterController.bounds.min.y + m_ShotRadius + GROUND_CLEARANCE;

        // The cast ignores what it already touches at the start, like an enemy on top of the player
        int count = Physics.OverlapCapsuleNonAlloc(bottom, top, m_ShotRadius, m_Overlaps, layers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (canTouch == null || canTouch(m_Overlaps[i])) return m_Overlaps[i];
        }

        bool hasHit = Physics.CapsuleCast(bottom, top, m_ShotRadius, transform.forward, out RaycastHit hit, range, layers, QueryTriggerInteraction.Ignore);
        return hasHit ? hit.collider : null;
    }
}

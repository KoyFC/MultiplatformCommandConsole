using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController), typeof(PlayerDoomMode))]
[RequireComponent(typeof(PlayerAmmo), typeof(PlayerLevel), typeof(PlayerBoost))]
public class PlayerGun : MonoBehaviour
{
    private const float GROUND_CLEARANCE = 0.1f;

    [SerializeField] private float m_FireInterval = 0.1f;
    [SerializeField] private float m_Range = 100f;
    [SerializeField] private float m_ShotRadius = 0.1f;
    [SerializeField] private LayerMask m_HitLayers;

    private readonly Collider[] m_Overlaps = new Collider[1];
    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerAmmo m_PlayerAmmo;
    private PlayerLevel m_PlayerLevel;
    private PlayerBoost m_PlayerBoost;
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
    }

    private void Update()
    {
        if (!m_PlayerDoomMode.IsActive || !m_PlayerInputController.IsAttackHeld || Time.time < m_NextShotTime) return;
        if (!m_PlayerAmmo.TryUse()) return;

        m_NextShotTime = Time.time + m_FireInterval / (m_PlayerLevel.FireRateMultiplier * m_PlayerBoost.FireRateMultiplier);
        Shoot();
    }

    // The view can't tilt, so the shot covers everything from the feet to the eyes, like Doom's vertical auto-aim
    private void Shoot()
    {
        // Not the camera position, while it blends into doom mode it is behind the player, who would shoot themselves
        Vector3 top = transform.position;
        top.y = Mathf.Min(Camera.main.transform.position.y, m_CharacterController.bounds.max.y);
        Vector3 bottom = top;
        bottom.y = m_CharacterController.bounds.min.y + m_ShotRadius + GROUND_CLEARANCE;

        // The cast ignores what it already touches at the start, like an enemy on top of the player
        Collider target = null;
        if (Physics.OverlapCapsuleNonAlloc(bottom, top, m_ShotRadius, m_Overlaps, m_HitLayers, QueryTriggerInteraction.Ignore) > 0)
            target = m_Overlaps[0];
        else if (Physics.CapsuleCast(bottom, top, m_ShotRadius, transform.forward, out RaycastHit hit, m_Range, m_HitLayers, QueryTriggerInteraction.Ignore))
            target = hit.collider;

        if (target != null) target.GetComponentInParent<IDamageable>()?.TakeDamage(m_PlayerLevel.Damage * m_PlayerBoost.DamageMultiplier);

        OnShot?.Invoke();
    }
}

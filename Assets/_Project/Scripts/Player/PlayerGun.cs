using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController), typeof(PlayerDoomMode))]
[RequireComponent(typeof(PlayerAmmo))]
public class PlayerGun : MonoBehaviour
{
    private const float GROUND_CLEARANCE = 0.1f;

    [SerializeField] private float m_FireInterval = 0.1f;
    [SerializeField] private float m_Range = 100f;
    [SerializeField] private float m_ShotRadius = 0.1f;

    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerAmmo m_PlayerAmmo;
    private float m_NextShotTime;

    public event Action OnShot;

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerAmmo = GetComponent<PlayerAmmo>();
    }

    private void Update()
    {
        if (!m_PlayerDoomMode.IsActive || !m_PlayerInputController.IsAttackHeld || Time.time < m_NextShotTime) return;
        if (!m_PlayerAmmo.TryUse()) return;

        m_NextShotTime = Time.time + m_FireInterval;
        Shoot();
    }

    // The view can't tilt, so the shot covers everything from the feet to the eyes, like Doom's vertical auto-aim
    private void Shoot()
    {
        Vector3 top = Camera.main.transform.position;
        Vector3 bottom = top;
        bottom.y = m_CharacterController.bounds.min.y + m_ShotRadius + GROUND_CLEARANCE;

        if (Physics.CapsuleCast(bottom, top, m_ShotRadius, transform.forward, out RaycastHit hit, m_Range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            m_PlayerAmmo.TryKill(hit.collider);

        OnShot?.Invoke();
    }
}

using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float m_Speed = 1f;
    [SerializeField] private int m_Damage = 40;
    [SerializeField] private float m_DamageInterval = 1f;
    [Tooltip("From the center of the enemy to the surface of the player.")]
    [SerializeField] private float m_ContactDistance = 0.75f;
    [SerializeField] private float m_HoverHeight = 0.9f;

    private Rigidbody m_Rigidbody;
    private Collider m_PlayerCollider;
    private IDamageable m_Player;
    private float m_NextDamageTime;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }

    // Not in Awake, the player may not be registered yet
    private void Start()
    {
        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        if (player == null) return;

        m_PlayerCollider = player.GetComponent<Collider>();
        m_Player = player.GetComponent<IDamageable>();
    }

    public void SetStats(float speed, int damage)
    {
        m_Speed = speed;
        m_Damage = damage;
    }

    private void FixedUpdate()
    {
        if (m_PlayerCollider == null) return;

        Bounds player = m_PlayerCollider.bounds;
        Vector3 position = m_Rigidbody.position;
        Vector3 direction = player.center - position;
        direction.y = 0f;
        direction.Normalize();

        // Distance instead of collision events, which a still CharacterController doesn't raise
        bool isTouching = Vector3.Distance(player.ClosestPoint(position), position) <= m_ContactDistance;

        Vector3 velocity = isTouching ? Vector3.zero : direction * m_Speed;
        velocity.y = Mathf.Clamp(player.min.y + m_HoverHeight - position.y, -1f, 1f) * m_Speed;
        m_Rigidbody.linearVelocity = velocity;

        if (direction != Vector3.zero) m_Rigidbody.MoveRotation(Quaternion.LookRotation(direction));

        if (!isTouching || Time.time < m_NextDamageTime) return;
        m_NextDamageTime = Time.time + m_DamageInterval;
        m_Player.TakeDamage(m_Damage);
    }
}

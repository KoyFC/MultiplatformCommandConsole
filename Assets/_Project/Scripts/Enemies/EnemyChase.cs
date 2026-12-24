using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyChase : MonoBehaviour
{
    private const float HEIGHT_TOLERANCE = 0.01f;
    private const float BASE_JUMP_DISTANCE = 6f; // The height and the duration are for this distance

    [SerializeField] private float m_Speed = 1f;
    [SerializeField] private int m_Damage = 40;
    [SerializeField] private float m_DamageInterval = 1f;
    [Tooltip("From the center of the enemy to the surface of the player. Smaller than the model, the collider is only for the shots.")]
    [SerializeField] private float m_ContactDistance = 0.75f;
    [SerializeField] private float m_HoverHeight = 0.9f;
    [Tooltip("Tilts as much as the camera, so its lower part is visible from above.")]
    [SerializeField] private bool m_TiltsWithCamera;

    [Header("Jump back after a hit")]
    [SerializeField, Min(0f)] private float m_JumpDistance = 6f;
    [SerializeField, Min(0f)] private float m_JumpHeight = 1.5f;
    [SerializeField, Min(0.1f)] private float m_JumpDuration = 0.7f;

    public float HoverHeight => m_HoverHeight;
    public Vector3 PlayerPosition => m_PlayerCollider != null ? m_PlayerCollider.bounds.center : transform.position;

    private Rigidbody m_Rigidbody;
    private Transform m_Camera;
    private EnemySpawner m_Spawner;
    private Collider m_PlayerCollider;
    private IDamageable m_Player;
    private IDamageable m_Self;
    private PlayerParry m_PlayerParry;
    private float m_NextDamageTime;
    private float m_JumpEndTime;
    private float m_CurrentJumpDistance;
    private float m_CurrentJumpHeight;
    private float m_CurrentJumpDuration;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Camera = Camera.main.transform;
        m_Self = GetComponent<IDamageable>();
    }

    // A reused enemy could still be in the middle of a jump
    private void OnEnable()
    {
        m_NextDamageTime = 0f;
        m_JumpEndTime = 0f;
    }

    // Not in Awake, the player may not be registered yet
    private void Start()
    {
        m_Spawner = EnemySpawner.Instance;

        KommandEntity player = KommandEntityRegistry.Players.FirstOrDefault();
        if (player == null) return;

        m_PlayerCollider = player.GetComponent<Collider>();
        m_Player = player.GetComponent<IDamageable>();
        m_PlayerParry = player.GetComponent<PlayerParry>();
    }

    public void SetStats(float speed, int damage, float jumpDistance)
    {
        m_Speed = speed;
        m_Damage = damage;
        m_JumpDistance = jumpDistance;
    }

    public static void PushAllAway(Vector3 center, float minDistance)
    {
        foreach (Balloon balloon in Balloon.Active)
        {
            balloon.GetComponent<EnemyChase>().PushAway(center, minDistance);
        }
    }

    // Takes the center, a balloon that was just spawned doesn't know the player yet
    public void PushAway(Vector3 center, float minDistance)
    {
        Vector3 offset = m_Rigidbody.position - center;
        offset.y = 0f;

        float missingDistance = minDistance - offset.magnitude;
        float remainingTime = m_JumpEndTime - Time.time;
        float remainingJump = remainingTime > 0f ? m_CurrentJumpDistance * remainingTime / m_CurrentJumpDuration : 0f;
        if (missingDistance > remainingJump) Jump(missingDistance);
    }

    private void FixedUpdate()
    {
        if (m_PlayerCollider == null) return;

        Bounds player = m_PlayerCollider.bounds;
        Vector3 position = m_Rigidbody.position;
        Vector3 direction = player.center - position;
        direction.y = 0f;
        direction.Normalize();

        if (direction != Vector3.zero) m_Rigidbody.MoveRotation(GetRotation(direction));

        if (Time.time < m_JumpEndTime)
        {
            m_Rigidbody.linearVelocity = GetJumpVelocity(direction);
            return;
        }

        float heightError = player.min.y + m_HoverHeight - position.y;
        bool isAtHeight = Mathf.Abs(heightError) < HEIGHT_TOLERANCE;
        SetPushable(isAtHeight);

        // Distance instead of collision events, which a still CharacterController doesn't raise
        float distance = Vector3.Distance(player.ClosestPoint(position), position) - m_ContactDistance;
        bool isTouching = distance <= 0f;

        float speed = m_Spawner == null ? m_Speed : m_Speed * m_Spawner.SpeedMultiplier;
        Vector3 velocity = isTouching ? Vector3.zero : direction * speed;
        if (!isAtHeight) velocity.y = Mathf.Clamp(heightError / Time.fixedDeltaTime, -m_Speed, m_Speed);
        m_Rigidbody.linearVelocity = velocity;

        float reach = m_PlayerParry != null ? m_PlayerParry.GetReach(position) : 0f;
        if (distance > reach || Time.time < m_NextDamageTime) return;
        m_NextDamageTime = Time.time + m_DamageInterval;
        Jump(m_JumpDistance);
        if (m_PlayerParry != null && m_PlayerParry.TryParry(m_Self, m_Rigidbody.position)) return;
        m_Player.TakeDamage(m_Damage);
    }

    private void Jump(float distance)
    {
        float scale = Mathf.Max(1f, distance / BASE_JUMP_DISTANCE);
        m_CurrentJumpDistance = distance;
        m_CurrentJumpHeight = m_JumpHeight * scale;
        m_CurrentJumpDuration = m_JumpDuration * Mathf.Sqrt(scale);
        m_JumpEndTime = Time.time + m_CurrentJumpDuration;
        SetPushable(false);
    }

    // The enemies only push each other sideways, or in a crowd some would sink into the ground.
    // Nothing blocks the ones that change their height, but bullets still hit them
    private void SetPushable(bool pushable)
    {
        m_Rigidbody.excludeLayers = pushable ? 0 : ~0;
        m_Rigidbody.constraints = pushable
            ? RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY
            : RigidbodyConstraints.FreezeRotation;
    }

    private Quaternion GetRotation(Vector3 direction)
    {
        Quaternion rotation = Quaternion.LookRotation(direction);
        if (!m_TiltsWithCamera) return rotation;

        return Quaternion.FromToRotation(Vector3.up, m_Camera.up) * rotation;
    }

    private Vector3 GetJumpVelocity(Vector3 direction)
    {
        Vector3 velocity = -direction * m_CurrentJumpDistance / m_CurrentJumpDuration;

        // Goes from 1 to -1, up in the first half and down in the second
        float vertical = 2f * (m_JumpEndTime - Time.time) / m_CurrentJumpDuration - 1f;
        velocity.y = vertical * 4f * m_CurrentJumpHeight / m_CurrentJumpDuration;
        return velocity;
    }
}

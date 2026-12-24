using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController), typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerDoomMode), typeof(PlayerLevel), typeof(PlayerBoost))]
public class PlayerAttack : MonoBehaviour
{
    private enum AimSource { Facing, Cursor, Stick }

    private static readonly int THROW_HASH = Animator.StringToHash("Throw");
    private static readonly int THROW_SPEED_HASH = Animator.StringToHash("ThrowSpeed");
    private const float STICK_DEADZONE = 0.5f;
    private const float MIN_AIM_DISTANCE = 1.5f; // Closer, the dart would leave the hand sideways

    [SerializeField] private Animator m_Animator;
    [SerializeField] private DartProjectile m_DartPrefab;
    [SerializeField] private GameObject m_HeldDart; // Only visual, hidden while the thrown one flies

    [Tooltip("Seconds from the start of the animation until the hand lets go of the dart.")]
    [SerializeField] private float m_ReleaseDelay = 0.42f;
    [Tooltip("Seconds from one throw to the next.")]
    [SerializeField] private float m_Cooldown = 0.8f;
    [Tooltip("The dart leaves from the hand, to the side of the player, and crosses the center line at this distance.")]
    [SerializeField] private float m_AimDistance = 5f;

    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;
    private PlayerMovement m_PlayerMovement;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerLevel m_PlayerLevel;
    private PlayerBoost m_PlayerBoost;
    private bool m_IsAttacking;

    private AimSource m_AimSource;
    private Vector3 m_AimDirection;
    private float m_CurrentAimDistance;
    private bool m_IsAiming;

    private bool IsStickPushed => !m_PlayerInputController.IsLookFromPointer
        && m_PlayerInputController.LookInput.sqrMagnitude > STICK_DEADZONE * STICK_DEADZONE;

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerMovement = GetComponent<PlayerMovement>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerLevel = GetComponent<PlayerLevel>();
        m_PlayerBoost = GetComponent<PlayerBoost>();
    }

    private void OnEnable()
    {
        m_PlayerInputController.OnAttackInput += OnAttackInput;
    }

    private void OnDisable()
    {
        m_PlayerInputController.OnAttackInput -= OnAttackInput;

        StopAllCoroutines();
        m_HeldDart.SetActive(true);
        m_IsAttacking = false;
        StopAiming();
    }

    private void Update()
    {
        if (IsStickPushed) TryAttack(AimSource.Stick);
        if (m_PlayerInputController.IsAttackHeld) TryAttack(m_PlayerInputController.IsAttackFromCursor ? AimSource.Cursor : AimSource.Facing);

        if (m_IsAiming) UpdateAim();
    }

    private void OnAttackInput(bool usesCursor)
    {
        TryAttack(usesCursor ? AimSource.Cursor : AimSource.Facing);
    }

    private void TryAttack(AimSource aimSource)
    {
        if (m_IsAttacking || m_PlayerDoomMode.IsActive) return;

        m_AimSource = aimSource;
        m_AimDirection = transform.forward;
        m_CurrentAimDistance = m_AimDistance;
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        m_IsAttacking = true;
        m_IsAiming = true;
        UpdateAim();
        // Read once, so a throw doesn't change its pace halfway through
        float throwRate = m_PlayerLevel.ThrowRateMultiplier * m_PlayerBoost.FireRateMultiplier;
        m_Animator.SetFloat(THROW_SPEED_HASH, throwRate);
        m_Animator.SetTrigger(THROW_HASH);

        yield return new WaitForSeconds(m_ReleaseDelay / throwRate);
        ReleaseDart();
        StopAiming();

        yield return new WaitForSeconds((m_Cooldown - m_ReleaseDelay) / throwRate);
        m_HeldDart.SetActive(true);
        m_IsAttacking = false;
    }

    private void ReleaseDart()
    {
        Vector3 origin = m_HeldDart.transform.position;
        Vector3 direction = transform.position + m_AimDirection * m_CurrentAimDistance - origin;
        direction.y = 0f;

        DartProjectile dart = PrefabPool.Get(m_DartPrefab, origin, Quaternion.LookRotation(direction));
        dart.Launch(m_PlayerLevel.Damage * m_PlayerBoost.DamageMultiplier, m_PlayerLevel.RangeMultiplier);

        m_HeldDart.SetActive(false);
    }

    private void UpdateAim()
    {
        if (m_PlayerDoomMode.IsActive || m_AimSource == AimSource.Facing)
        {
            m_AimDirection = transform.forward;
            m_CurrentAimDistance = m_AimDistance;
            m_PlayerMovement.FacingOverride = null;
            return;
        }

        if (m_AimSource == AimSource.Cursor) AimAtCursor();
        else if (IsStickPushed) AimWithStick();

        m_PlayerMovement.FacingOverride = m_AimDirection;
    }

    private void AimAtCursor()
    {
        // Not at 0, tp can change the player's height
        Plane ground = new Plane(Vector3.up, m_CharacterController.bounds.min);
        Ray ray = Camera.main.ScreenPointToRay(m_PlayerInputController.PointerPosition);
        if (!ground.Raycast(ray, out float distance)) return;

        Vector3 offset = ray.GetPoint(distance) - transform.position;
        offset.y = 0f;
        if (offset.sqrMagnitude < 0.01f) return;

        m_AimDirection = offset.normalized;
        m_CurrentAimDistance = Mathf.Max(offset.magnitude, MIN_AIM_DISTANCE);
    }

    private void AimWithStick()
    {
        Vector2 look = m_PlayerInputController.LookInput;
        Quaternion viewRotation = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f);
        m_AimDirection = viewRotation * new Vector3(look.x, 0f, look.y).normalized;
    }

    private void StopAiming()
    {
        m_IsAiming = false;
        m_PlayerMovement.FacingOverride = null;
    }
}

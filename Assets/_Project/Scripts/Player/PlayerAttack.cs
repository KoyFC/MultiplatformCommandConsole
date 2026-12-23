using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController))]
public class PlayerAttack : MonoBehaviour
{
    private static readonly int THROW_HASH = Animator.StringToHash("Throw");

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
    private bool m_IsAttacking;

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
    }

    private void OnEnable()
    {
        m_PlayerInputController.OnAttackInput += TryAttack;
    }

    private void OnDisable()
    {
        m_PlayerInputController.OnAttackInput -= TryAttack;

        StopAllCoroutines();
        m_HeldDart.SetActive(true);
        m_IsAttacking = false;
    }

    private void TryAttack()
    {
        if (m_IsAttacking) return;

        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        m_IsAttacking = true;
        m_Animator.SetTrigger(THROW_HASH);

        yield return new WaitForSeconds(m_ReleaseDelay);
        ReleaseDart();

        yield return new WaitForSeconds(m_Cooldown - m_ReleaseDelay);
        m_HeldDart.SetActive(true);
        m_IsAttacking = false;
    }

    private void ReleaseDart()
    {
        Vector3 origin = m_HeldDart.transform.position;
        Vector3 direction = transform.position + transform.forward * m_AimDistance - origin;
        direction.y = 0f;

        // TODO: Use a pool for the projectiles instead of Instantiate and Destroy
        DartProjectile dart = Instantiate(m_DartPrefab, origin, Quaternion.LookRotation(direction));
        dart.Launch(m_CharacterController);

        m_HeldDart.SetActive(false);
    }
}

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerAnimator : MonoBehaviour
{
    private static readonly int SPEED_HASH = Animator.StringToHash("Speed");

    [SerializeField] private Animator m_Animator;
    [SerializeField] private float m_SpeedDampTime = 0.1f;

    private CharacterController m_CharacterController;

    private void Awake() => m_CharacterController = GetComponent<CharacterController>();

    // The real velocity instead of the input, so the monkey doesn't run in place against a wall
    private void LateUpdate()
    {
        Vector3 velocity = m_CharacterController.velocity;
        velocity.y = 0f;

        m_Animator.SetFloat(SPEED_HASH, velocity.magnitude, m_SpeedDampTime, Time.deltaTime);
    }
}

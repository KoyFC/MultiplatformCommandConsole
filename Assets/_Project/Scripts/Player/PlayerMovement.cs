using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController), typeof(PlayerDoomMode))]
[RequireComponent(typeof(PlayerBoost))]
public class PlayerMovement : MonoBehaviour
{
    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerBoost m_PlayerBoost;

    [SerializeField] private float m_MoveSpeed = 5f;
    [SerializeField] private float m_TurnSpeed = 720f; // Degrees per second
    [SerializeField] private float m_Gravity = 2f; // Constant, not acceleration

    public float MoveSpeed
    {
        get => m_MoveSpeed;
        set => m_MoveSpeed = value;
    }

    public Vector3? FacingOverride { get; set; }
    public float Slowdown { get; set; } = 1f; // For both moving and turning

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerBoost = GetComponent<PlayerBoost>();
    }

    private void Update()
    {
        Vector2 moveInput = m_PlayerInputController.MoveInput;
        Vector3 localDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        // Move relative to the view's Y rotation
        float viewYaw = m_PlayerDoomMode.IsActive ? transform.eulerAngles.y : Camera.main.transform.eulerAngles.y;
        Vector3 moveDirection = Quaternion.Euler(0f, viewYaw, 0f) * localDirection;
        Vector3 velocity = moveDirection * (m_MoveSpeed * m_PlayerBoost.MoveSpeedMultiplier * Slowdown) + Vector3.down * m_Gravity;
        m_CharacterController.Move(velocity * Time.deltaTime);

        // The doom camera turns with the player, so strafing would spin forever
        if (m_PlayerDoomMode.IsActive) return;

        Vector3 facing = FacingOverride ?? moveDirection;
        if (facing.sqrMagnitude > 0f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(facing);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, m_TurnSpeed * Slowdown * Time.deltaTime);
        }
    }
}

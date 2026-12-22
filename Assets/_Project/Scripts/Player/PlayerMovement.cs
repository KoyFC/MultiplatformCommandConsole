using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerInputController))]
public class PlayerMovement : MonoBehaviour
{
    private CharacterController m_CharacterController;
    private PlayerInputController m_PlayerInputController;

    [SerializeField] private float m_MoveSpeed = 5f;

    public float MoveSpeed
    {
        get => m_MoveSpeed;
        set => m_MoveSpeed = value;
    }

    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_PlayerInputController = GetComponent<PlayerInputController>();
    }

    private void Update()
    {
        Vector2 moveInput = m_PlayerInputController.MoveInput;
        Vector3 localDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        // Move relative to the camera's Y rotation
        Vector3 moveDirection = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * localDirection;
        m_CharacterController.Move(moveDirection * m_MoveSpeed * Time.deltaTime);

        // Face the direction of movement if there is any input
        if (moveDirection.sqrMagnitude > 0f)
        {
            transform.forward = moveDirection.normalized;
        }
    }
}

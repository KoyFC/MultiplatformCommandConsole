using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    private bool m_InputActive = false;

    [SerializeField] private InputActionReference m_MoveActionReference;
    public Vector2 MoveInput { get; private set; }
    public event Action<Vector2> OnMoveInputChanged;

    [SerializeField] private InputActionReference m_AttackActionReference;
    private InputDevice m_AttackDevice;
    // A touch tap is pressed and released in the same frame
    public bool IsAttackHeld => m_InputActive
        && (m_AttackActionReference.action.IsPressed() || m_AttackActionReference.action.WasPerformedThisFrame())
        && !IsAttackOverUI;
    public bool IsAttackFromCursor => AttackDevice is Pointer or Keyboard;
    // activeControl is already null after a tap
    private InputDevice AttackDevice => m_AttackActionReference.action.activeControl?.device ?? m_AttackDevice;
    // Clicking a UI button shouldn't also throw a dart
    private bool IsAttackOverUI => AttackDevice is Pointer
        && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

    [SerializeField] private InputActionReference m_BoostActionReference;
    public event Action OnBoostInput;

    [SerializeField] private InputActionReference m_ParryActionReference;
    public event Action OnParryInput;

    [SerializeField] private InputActionReference m_PreviousActionReference;
    public event Action OnPreviousInput;

    [SerializeField] private InputActionReference m_NextActionReference;
    public event Action OnNextInput;

    [SerializeField] private InputActionReference m_LookActionReference;
    public Vector2 LookInput => m_InputActive ? m_LookActionReference.action.ReadValue<Vector2>() : Vector2.zero;
    public bool IsLookFromPointer => m_LookActionReference.action.activeControl?.device is Pointer;

    [SerializeField] private InputActionReference m_ZoomActionReference;
    public float ZoomInput => m_InputActive ? m_ZoomActionReference.action.ReadValue<float>() : 0f;
    public bool IsZoomFromPointer => m_ZoomActionReference.action.activeControl?.device is Pointer;

    public Vector2 PointerPosition => Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;

    private void OnEnable()
    {
        TryEnableInput();
        GamePause.OnPausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        TryDisableInput();
        GamePause.OnPausedChanged -= OnPausedChanged;
    }

    private void TryEnableInput()
    {
        if (m_InputActive) return;

        SetActionEnabled(m_MoveActionReference, true, OnMovePerformed, OnMoveCanceled);
        SetActionEnabled(m_AttackActionReference, true, OnAttackPerformed);
        SetActionEnabled(m_BoostActionReference, true, OnBoostPerformed);
        SetActionEnabled(m_ParryActionReference, true, OnParryPerformed);
        SetActionEnabled(m_PreviousActionReference, true, OnPreviousPerformed);
        SetActionEnabled(m_NextActionReference, true, OnNextPerformed);
        SetActionEnabled(m_LookActionReference, true);
        SetActionEnabled(m_ZoomActionReference, true);

        m_InputActive = true;
    }

    private void TryDisableInput()
    {
        if (!m_InputActive) return;

        SetActionEnabled(m_MoveActionReference, false, OnMovePerformed, OnMoveCanceled);
        SetActionEnabled(m_AttackActionReference, false, OnAttackPerformed);
        SetActionEnabled(m_BoostActionReference, false, OnBoostPerformed);
        SetActionEnabled(m_ParryActionReference, false, OnParryPerformed);
        SetActionEnabled(m_PreviousActionReference, false, OnPreviousPerformed);
        SetActionEnabled(m_NextActionReference, false, OnNextPerformed);
        SetActionEnabled(m_LookActionReference, false);
        SetActionEnabled(m_ZoomActionReference, false);

        m_InputActive = false;

        MoveInput = Vector2.zero;
    }

    public void SetInputActive(bool active)
    {
        if (active) TryEnableInput();
        else TryDisableInput();
    }

    #region Helpers
    private void SetActionEnabled(InputActionReference actionReference, bool enable, Action<InputAction.CallbackContext> performedCallback = null, Action<InputAction.CallbackContext> canceledCallback = null)
    {
        if (actionReference != null && actionReference.action != null)
        {
            if (enable)
            {
                if (performedCallback != null) actionReference.action.performed += performedCallback;
                if (canceledCallback != null) actionReference.action.canceled += canceledCallback;

                actionReference.action.Enable();
            }
            else
            {
                if (performedCallback != null) actionReference.action.performed -= performedCallback;
                if (canceledCallback != null) actionReference.action.canceled -= canceledCallback;

                actionReference.action.Disable();
            }
        }
    }
    #endregion

    #region Input Callbacks
    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
        OnMoveInputChanged?.Invoke(MoveInput);
    }

    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero;
        OnMoveInputChanged?.Invoke(MoveInput);
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        m_AttackDevice = context.control.device;
    }

    private void OnBoostPerformed(InputAction.CallbackContext context)
    {
        OnBoostInput?.Invoke();
    }

    private void OnParryPerformed(InputAction.CallbackContext context)
    {
        OnParryInput?.Invoke();
    }

    private void OnPreviousPerformed(InputAction.CallbackContext context)
    {
        OnPreviousInput?.Invoke();
    }

    private void OnNextPerformed(InputAction.CallbackContext context)
    {
        OnNextInput?.Invoke();
    }

    // Typing in the console shouldn't move the player
    private void OnPausedChanged()
    {
        SetInputActive(!GamePause.IsPaused);
    }
    #endregion
}
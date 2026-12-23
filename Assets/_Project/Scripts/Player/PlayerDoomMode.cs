using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(PlayerInputController))]
public class PlayerDoomMode : MonoBehaviour
{
    [SerializeField] private CinemachineCamera m_DoomCamera;
    [SerializeField] private GameObject m_Model;
    [SerializeField] private GameObject m_Hud;
    [Tooltip("Degrees per pixel.")]
    [SerializeField] private float m_MouseSensitivity = 0.15f;
    [Tooltip("Degrees per second.")]
    [SerializeField] private float m_StickSensitivity = 180f;

    private PlayerInputController m_PlayerInputController;
    private Renderer[] m_Renderers;
    private bool m_IsConsoleOpen;

    public bool IsActive { get; private set; }
    public bool IsConsoleOpen => m_IsConsoleOpen;
    public event Action<bool> OnActiveChanged;

    private void Awake()
    {
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_Renderers = m_Model.GetComponentsInChildren<Renderer>(true);
        m_DoomCamera.gameObject.SetActive(false);
        if (m_Hud != null) m_Hud.SetActive(false);
    }

    private void OnEnable()
    {
        KommandConsole.OnOpenChanged += OnKommandConsoleOpenChanged;
    }

    private void OnDisable()
    {
        KommandConsole.OnOpenChanged -= OnKommandConsoleOpenChanged;
        SetActive(false);
    }

    private void Update()
    {
        if (!IsActive) return;

        // The Editor releases the cursor with Escape, which also closes the console
        if (Cursor.lockState != CursorLockMode.Locked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            UpdateCursor();

        // A mouse delta is already per frame, the stick isn't
        float sensitivity = m_PlayerInputController.IsLookFromPointer ? m_MouseSensitivity : m_StickSensitivity * Time.unscaledDeltaTime;
        transform.Rotate(0f, m_PlayerInputController.LookInput.x * sensitivity, 0f);
    }

    public void SetActive(bool active)
    {
        if (IsActive == active) return;
        IsActive = active;

        if (m_DoomCamera != null) m_DoomCamera.gameObject.SetActive(active);
        if (m_Hud != null) m_Hud.SetActive(active);

        // The model stays active because the darts leave from its hand
        foreach (Renderer modelRenderer in m_Renderers)
        {
            if (modelRenderer != null)
                modelRenderer.shadowCastingMode = active ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        }

        UpdateCursor();
        OnActiveChanged?.Invoke(active);
    }

    private void OnKommandConsoleOpenChanged(bool open)
    {
        m_IsConsoleOpen = open;
        UpdateCursor();
    }

    // The doom command runs with the console open, so the cursor isn't locked until it closes
    private void UpdateCursor()
    {
        bool locked = IsActive && !m_IsConsoleOpen;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

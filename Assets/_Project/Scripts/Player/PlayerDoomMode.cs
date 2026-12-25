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
    [SerializeField] private LayerMask m_DoomOnlyLayers;
    [Tooltip("Degrees per pixel.")]
    [SerializeField] private float m_MouseSensitivity = 0.15f;
    [Tooltip("Degrees per second.")]
    [SerializeField] private float m_StickSensitivity = 180f;

    private PlayerInputController m_PlayerInputController;
    private PlayerAura m_PlayerAura;
    private Renderer[] m_Renderers;

    public bool IsActive { get; private set; }
    public event Action<bool> OnActiveChanged;

    private void Awake()
    {
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerAura = GetComponent<PlayerAura>();
        m_Renderers = m_Model.GetComponentsInChildren<Renderer>(true);
        m_DoomCamera.gameObject.SetActive(false);
        if (m_Hud != null) m_Hud.SetActive(false);
    }

    private void Start()
    {
        RefreshVisibleLayers();
    }

    private void OnEnable()
    {
        GamePause.OnPausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        GamePause.OnPausedChanged -= OnPausedChanged;
        SetActive(false);
    }

    private void Update()
    {
        if (!IsActive || GamePause.IsPaused) return;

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
        // The aura is fully gone before anything changes here
        if (active && m_PlayerAura != null) m_PlayerAura.SetActive(false, true);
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
        RefreshVisibleLayers();
        OnActiveChanged?.Invoke(active);
    }

    private void RefreshVisibleLayers()
    {
        // Gone already while the scene closes
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;

        if (IsActive) mainCamera.cullingMask |= m_DoomOnlyLayers;
        else mainCamera.cullingMask &= ~m_DoomOnlyLayers;
    }

    private void OnPausedChanged()
    {
        // Otherwise it would free the cursor that the aura locked
        if (IsActive) UpdateCursor();
    }

    // The doom command runs with the console open, so the cursor isn't locked until it closes
    private void UpdateCursor()
    {
        bool locked = IsActive && !GamePause.IsPaused;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

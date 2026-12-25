using System;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(PlayerInputController), typeof(PlayerHealth), typeof(PlayerDoomMode))]
[RequireComponent(typeof(PlayerMovement), typeof(PlayerAttack))]
public class PlayerAura : MonoBehaviour
{
    private const string AURA_LAYER = "Aura";
    private const float ZOOM_SHARPNESS = 10f;

    [SerializeField] private CinemachineOrbitalFollow m_Camera;
    [SerializeField] private Animator m_Animator;
    [SerializeField] private GameObject m_HeldDart;
    [SerializeField] private GameObject m_Cape;
    [SerializeField] private GameObject m_Pole;

    [Header("Pose")]
    [SerializeField, Min(0f)] private float m_PoleHeight = 1.2f;
    [SerializeField, Min(0.01f)] private float m_TransitionTime = 0.35f;

    [Header("Floating")]
    [SerializeField, Range(0f, 1f)] private float m_MoveSlowdown = 0.25f;
    [Tooltip("Seconds that it floats still before a new pole comes out.")]
    [SerializeField, Min(0f)] private float m_PoleDelay = 0.5f;
    [SerializeField, Min(0f)] private float m_BobHeight = 0.06f;
    [SerializeField, Min(0f)] private float m_BobSpeed = 2.5f;

    [Header("Enemies")]
    [SerializeField, Min(0f)] private float m_BarrierRadius = 5f;
    [SerializeField, Min(0f)] private float m_ReactionRadius = 8f;

    [Header("Camera")]
    [Tooltip("Degrees per pixel.")]
    [SerializeField] private float m_MouseSensitivity = 0.15f;
    [Tooltip("Degrees per second.")]
    [SerializeField] private float m_StickSensitivity = 150f;
    [SerializeField] private float m_StartPitch = 8f;
    [SerializeField, Min(0.1f)] private float m_MinDistance = 4f;
    [SerializeField, Min(0.1f)] private float m_MaxDistance = 14f;
    [Tooltip("Meters per notch of the wheel.")]
    [SerializeField, Min(0f)] private float m_WheelZoom = 1f;
    [Tooltip("Meters per second with the shoulder buttons.")]
    [SerializeField, Min(0f)] private float m_ButtonZoom = 8f;

    private PlayerInputController m_PlayerInputController;
    private PlayerHealth m_PlayerHealth;
    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerMovement m_PlayerMovement;
    private PlayerAttack m_PlayerAttack;
    private Transform m_Model;
    private float m_ModelHeight;
    private int m_AuraLayer;
    private float m_Blend; // 0 on the ground, 1 posing in the air
    private float m_PoleBlend; // 0 underground, 1 under the feet
    private Vector3 m_PolePosition; // Stays behind when the player moves
    private Quaternion m_PoleRotation;
    private float m_PoleTime; // When the next pole can come out
    private bool m_IsListening;
    private float m_Distance; // Where the camera is zooming to

    public bool IsActive { get; private set; }
    public float BarrierRadius => m_BarrierRadius;
    public float ReactionRadius => m_ReactionRadius;
    public event Action<bool> OnActiveChanged;

    private void Awake()
    {
        m_PlayerInputController = GetComponent<PlayerInputController>();
        m_PlayerHealth = GetComponent<PlayerHealth>();
        m_PlayerDoomMode = GetComponent<PlayerDoomMode>();
        m_PlayerMovement = GetComponent<PlayerMovement>();
        m_PlayerAttack = GetComponent<PlayerAttack>();
        m_Model = m_Animator.transform;
        m_ModelHeight = m_Model.localPosition.y;
        m_Distance = m_Camera.Radius;
        m_Camera.gameObject.SetActive(false);
        if (m_Cape != null) m_Cape.SetActive(false);
        m_Pole.SetActive(false);
    }

    private void Start()
    {
        m_AuraLayer = m_Animator.GetLayerIndex(AURA_LAYER);
    }

    private void OnEnable()
    {
        m_PlayerHealth.OnDied += OnDied;
        GamePause.OnPausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        m_PlayerHealth.OnDied -= OnDied;
        GamePause.OnPausedChanged -= OnPausedChanged;
        SetActive(false, true);
        SetBlend(0f, 0f);
    }

    private void Update()
    {
        if (!IsActive || GamePause.IsPaused) return;

        // The Enter that sends the command also attacks, so it has to be released first
        bool isLeaving = m_PlayerInputController.IsAttackHeld;
        if (!m_IsListening) m_IsListening = !isLeaving;
        else if (isLeaving)
        {
            SetActive(false);
            return;
        }

        Orbit();
        Zoom();
    }

    private void LateUpdate()
    {
        if (!IsActive && m_Blend == 0f && m_PoleBlend == 0f) return;

        if (m_PlayerInputController.MoveInput != Vector2.zero) m_PoleTime = Time.time + m_PoleDelay;
        bool isPoleUp = IsActive && Time.time >= m_PoleTime;
        if (isPoleUp && m_PoleBlend == 0f) PlacePole();
        // One left behind goes down before the next one comes out
        else if (Vector3.Distance(m_PolePosition, GetFeet()) > 0.1f) isPoleUp = false;

        float step = Time.deltaTime / m_TransitionTime;
        SetBlend(Mathf.MoveTowards(m_Blend, IsActive ? 1f : 0f, step), Mathf.MoveTowards(m_PoleBlend, isPoleUp ? 1f : 0f, step));
    }

    // Immediate skips the way down from the pole
    public void SetActive(bool active, bool isImmediate = false)
    {
        if (IsActive == active)
        {
            if (!active && isImmediate) SetBlend(0f, 0f);
            return;
        }

        // Doom is fully gone before anything changes here
        if (active) m_PlayerDoomMode.SetActive(false);
        IsActive = active;
        m_IsListening = false;

        if (m_PlayerMovement != null) m_PlayerMovement.Slowdown = active ? m_MoveSlowdown : 1f;
        if (m_PlayerAttack != null) m_PlayerAttack.enabled = !active;
        // After disabling the attack, which shows the dart again
        if (m_HeldDart != null) m_HeldDart.SetActive(!active);
        if (m_Cape != null) m_Cape.SetActive(active);

        if (active)
        {
            m_PoleTime = Time.time;
            FaceCamera();
            EnemyChase.PushAllAway(transform.position, m_BarrierRadius, true);
        }

        if (m_Camera != null) m_Camera.gameObject.SetActive(active);
        if (isImmediate) SetBlend(active ? 1f : 0f, 0f);

        UpdateCursor();
        OnActiveChanged?.Invoke(active);
    }

    private void OnDied()
    {
        SetActive(false, true);
    }

    // The camera starts in front of the monkey, wherever the previous one was
    private void FaceCamera()
    {
        Camera mainCamera = Camera.main;
        Vector3 forward = mainCamera != null ? Vector3.ProjectOnPlane(-mainCamera.transform.forward, Vector3.up) : Vector3.zero;
        if (forward.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(forward);

        m_Camera.HorizontalAxis.Value = Mathf.DeltaAngle(0f, transform.eulerAngles.y + 180f);
        m_Camera.VerticalAxis.Value = m_StartPitch;
        m_Camera.GetComponent<CinemachineCamera>().PreviousStateIsValid = false;
    }

    // Unscaled, the timescale command shouldn't change how fast the camera turns
    private void Orbit()
    {
        // A mouse delta is already per frame, the stick isn't
        float sensitivity = m_PlayerInputController.IsLookFromPointer ? m_MouseSensitivity : m_StickSensitivity * Time.unscaledDeltaTime;
        Vector2 look = m_PlayerInputController.LookInput * sensitivity;

        InputAxis horizontal = m_Camera.HorizontalAxis;
        horizontal.Value = horizontal.ClampValue(horizontal.Value + look.x);
        m_Camera.HorizontalAxis = horizontal;

        InputAxis vertical = m_Camera.VerticalAxis;
        vertical.Value = vertical.ClampValue(vertical.Value - look.y);
        m_Camera.VerticalAxis = vertical;
    }

    private void Zoom()
    {
        // Some mice report a notch as 120
        float zoom = m_PlayerInputController.IsZoomFromPointer
            ? Mathf.Clamp(m_PlayerInputController.ZoomInput, -1f, 1f) * m_WheelZoom
            : m_PlayerInputController.ZoomInput * m_ButtonZoom * Time.unscaledDeltaTime;
        m_Distance = Mathf.Clamp(m_Distance - zoom, m_MinDistance, m_MaxDistance);
        m_Camera.Radius = Mathf.Lerp(m_Camera.Radius, m_Distance, 1f - Mathf.Exp(-ZOOM_SHARPNESS * Time.unscaledDeltaTime));
    }

    private Vector3 GetFeet()
    {
        return transform.position + Vector3.up * m_ModelHeight;
    }

    private void PlacePole()
    {
        m_PolePosition = GetFeet();
        m_PoleRotation = transform.rotation;
    }

    private void SetBlend(float blend, float poleBlend)
    {
        m_Blend = blend;
        m_PoleBlend = poleBlend;

        // Gone already while the scene closes
        if (m_Model == null) return;

        float smooth = Mathf.SmoothStep(0f, 1f, blend);
        float poleSmooth = Mathf.SmoothStep(0f, 1f, poleBlend);
        // Still when the pole arrives
        float bob = Mathf.Sin(Time.time * m_BobSpeed) * m_BobHeight * smooth * (1f - poleSmooth);
        Vector3 position = m_Model.localPosition;
        position.y = m_ModelHeight + m_PoleHeight * smooth + bob;
        m_Model.localPosition = position;

        if (m_Animator.isActiveAndEnabled) m_Animator.SetLayerWeight(m_AuraLayer, smooth);
        if (m_Pole == null) return;
        m_Pole.SetActive(poleBlend > 0f);
        m_Pole.transform.SetPositionAndRotation(m_PolePosition + Vector3.up * (m_PoleHeight * poleSmooth), m_PoleRotation);
    }

    private void OnPausedChanged()
    {
        // Otherwise it would free the cursor that doom locked
        if (IsActive) UpdateCursor();
    }

    private void UpdateCursor()
    {
        bool locked = IsActive && !GamePause.IsPaused;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

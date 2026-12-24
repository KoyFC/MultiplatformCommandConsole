using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerHurtEffect : MonoBehaviour
{
    private const float BLINK_STEP_TIME = 0.1f;
    private const float BLINK_ALPHA = 0.5f;
    private const float SQUASH_TIME = 0.25f;
    private const float SQUASH = 0.3f;

    [SerializeField] private Transform m_Model;

    private PlayerHealth m_PlayerHealth;
    private Renderer[] m_Renderers;
    private float m_HurtTime;

    public float Alpha { get; private set; } = 1f;

    private void Awake()
    {
        m_PlayerHealth = GetComponent<PlayerHealth>();
        m_Renderers = m_Model.GetComponentsInChildren<Renderer>(true);
    }

    private void OnEnable()
    {
        m_PlayerHealth.OnDamaged += OnDamaged;
    }

    private void OnDisable()
    {
        m_PlayerHealth.OnDamaged -= OnDamaged;
        SetAlpha(1f);
        m_Model.localScale = Vector3.one;
    }

    private void LateUpdate()
    {
        float time = Time.time - m_HurtTime;
        // Paused in the middle of a blink, the player would stay invisible
        bool isHurt = m_PlayerHealth.IsHurt && !GamePause.IsPaused;

        // No in-between values, so it snaps
        float alpha = !isHurt ? 1f : Mathf.FloorToInt(time / BLINK_STEP_TIME) % 2 == 0 ? BLINK_ALPHA : 0f;
        if (alpha != Alpha) SetAlpha(alpha);

        float squash = isHurt ? SQUASH * Mathf.Clamp01(1f - time / SQUASH_TIME) : 0f;
        m_Model.localScale = new Vector3(1f + squash * 0.5f, 1f - squash, 1f + squash * 0.5f);
    }

    private void OnDamaged()
    {
        m_HurtTime = Time.time;
        ImpactAudio.Play(ImpactSound.Hurt);
    }

    // The high byte of the value that Toon.shader unpacks, over a white tint
    private void SetAlpha(float alpha)
    {
        Alpha = alpha;
        uint value = 0x00FFFFFF | (uint)Mathf.RoundToInt(alpha * 255f) << 24;
        foreach (Renderer modelRenderer in m_Renderers)
        {
            if (modelRenderer is SkinnedMeshRenderer skinned) skinned.SetShaderUserValue(value);
            else if (modelRenderer is MeshRenderer mesh) mesh.SetShaderUserValue(value);
        }
    }
}

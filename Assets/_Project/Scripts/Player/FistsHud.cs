using UnityEngine;
using UnityEngine.UI;

public class FistsHud : MonoBehaviour
{
    private const float GUARD_OUT = 75f; // Leaves the middle of the screen clear
    private const float PUNCH_TIME = 0.14f;
    private const float WAVE_TIME = 0.4f;
    private const float PUNCH_RISE = 14f; // More would show the cut off arm above the bar
    private const float KICK_TIME = 0.2f;
    private const float KICK_THRUST_TIME = 0.04f;
    private const float KICK_DROP = 40f; // Only from below, above its place the cut off leg would show

    [SerializeField] private PlayerFists m_PlayerFists;
    [SerializeField] private PlayerParry m_PlayerParry;
    [SerializeField] private Image m_LeftHand;
    [SerializeField] private Image m_RightHand;
    [SerializeField] private Image m_Kick;
    [SerializeField] private Sprite m_GuardSprite;
    [SerializeField] private Sprite m_PunchSprite;
    [SerializeField] private Sprite m_WaveSprite;
    [SerializeField] private Sprite m_ParrySprite;

    private float m_PunchDuration = PUNCH_TIME;
    private float m_PunchEndTime;
    private bool m_IsRightPunch;
    private bool m_IsWave;
    private float m_KickEndTime;

    private void OnEnable()
    {
        m_PlayerFists.OnPunch += OnPunch;
        m_PlayerParry.OnParried += OnParried;
        m_PunchEndTime = 0f;
        m_LeftHand.enabled = true;
        m_RightHand.enabled = true;
        HideKick();
    }

    private void OnDisable()
    {
        m_PlayerFists.OnPunch -= OnPunch;
        m_PlayerParry.OnParried -= OnParried;
        HideKick();
    }

    private void Update()
    {
        bool isKicking = Time.time < m_KickEndTime && m_PlayerParry.IsKicking;
        bool isPunching = Time.time < m_PunchEndTime && !isKicking;
        SetPose(m_LeftHand, -1f, isPunching && !m_IsRightPunch);
        SetPose(m_RightHand, 1f, isPunching && m_IsRightPunch);
        // Nothing competes with the leg
        m_LeftHand.enabled = !isKicking;
        m_RightHand.enabled = !isKicking;

        m_Kick.enabled = isKicking;
        float thrust = Mathf.Clamp01((Time.time - m_KickEndTime + KICK_TIME) / KICK_THRUST_TIME);
        m_Kick.rectTransform.anchoredPosition = new Vector2(0f, (thrust - 1f) * KICK_DROP);
    }

    private void OnPunch(bool isRightHand, bool isWave)
    {
        m_IsRightPunch = isRightHand;
        m_IsWave = isWave;
        m_PunchDuration = isWave ? WAVE_TIME : PUNCH_TIME;
        m_PunchEndTime = Time.time + m_PunchDuration;
    }

    private void OnParried()
    {
        m_KickEndTime = Time.time + KICK_TIME;
    }

    private void HideKick()
    {
        m_KickEndTime = 0f;
        m_Kick.enabled = false;
    }

    // No in-between frames, so it snaps like the face
    private void SetPose(Image hand, float side, bool isPunching)
    {
        // The arms stay crossed only until the parry connects
        bool isParrying = m_PlayerParry.IsParrying && !m_PlayerParry.HasConnected;
        hand.sprite = isParrying ? m_ParrySprite : isPunching ? (m_IsWave ? m_WaveSprite : m_PunchSprite) : m_GuardSprite;

        float rise = isPunching && !isParrying ? PUNCH_RISE * (m_PunchEndTime - Time.time) / m_PunchDuration : 0f;
        float sideways = isPunching || isParrying ? 0f : side * GUARD_OUT;
        hand.rectTransform.anchoredPosition = new Vector2(sideways, rise);
    }
}

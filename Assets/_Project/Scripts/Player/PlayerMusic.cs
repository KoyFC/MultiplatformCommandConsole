using UnityEngine;

public class PlayerMusic : MonoBehaviour
{
    [SerializeField] private AudioSource m_NormalMusic; // Plays on awake
    [SerializeField] private AudioSource m_DoomMusic;
    [SerializeField] private AudioSource m_AuraMusic;
    [SerializeField, Range(0f, 1f)] private float m_MenuVolume = 0.3f;

    private PlayerDoomMode m_PlayerDoomMode;
    private PlayerAura m_PlayerAura;
    private AudioSource m_Current;
    private float m_NormalVolume;
    private float m_DoomVolume;
    private float m_AuraVolume;

    private void Awake()
    {
        m_PlayerDoomMode = GetComponentInParent<PlayerDoomMode>();
        m_NormalVolume = m_NormalMusic.volume;
        m_DoomVolume = m_DoomMusic.volume;
        m_PlayerAura = GetComponentInParent<PlayerAura>();
        m_AuraVolume = m_AuraMusic.volume;
        m_Current = m_NormalMusic;
    }

    private void OnEnable()
    {
        m_PlayerDoomMode.OnActiveChanged += OnModeChanged;
        m_PlayerAura.OnActiveChanged += OnModeChanged;
        GamePause.OnPausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        m_PlayerDoomMode.OnActiveChanged -= OnModeChanged;
        m_PlayerAura.OnActiveChanged -= OnModeChanged;
        GamePause.OnPausedChanged -= OnPausedChanged;
    }

    private void OnPausedChanged()
    {
        float factor = GamePause.IsMenuOpen ? m_MenuVolume : 1f;
        m_NormalMusic.volume = m_NormalVolume * factor;
        m_DoomMusic.volume = m_DoomVolume * factor;
        m_AuraMusic.volume = m_AuraVolume * factor;
    }

    // The only place that picks the track, so two never play at once
    private void OnModeChanged(bool active)
    {
        AudioSource next = m_PlayerAura.IsActive ? m_AuraMusic : m_PlayerDoomMode.IsActive ? m_DoomMusic : m_NormalMusic;
        if (next == m_Current) return;

        // The aura song always starts over, the others continue where they were
        if (m_Current == m_AuraMusic) m_Current.Stop();
        else m_Current.Pause();

        next.Play();
        m_Current = next;
    }
}

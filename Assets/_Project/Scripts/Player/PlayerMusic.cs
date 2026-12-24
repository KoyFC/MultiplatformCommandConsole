using UnityEngine;

public class PlayerMusic : MonoBehaviour
{
    [SerializeField] private AudioSource m_NormalMusic; // Plays on awake
    [SerializeField] private AudioSource m_DoomMusic;
    [SerializeField, Range(0f, 1f)] private float m_MenuVolume = 0.3f;

    private PlayerDoomMode m_PlayerDoomMode;
    private float m_NormalVolume;
    private float m_DoomVolume;

    private void Awake()
    {
        m_PlayerDoomMode = GetComponentInParent<PlayerDoomMode>();
        m_NormalVolume = m_NormalMusic.volume;
        m_DoomVolume = m_DoomMusic.volume;
    }

    private void OnEnable()
    {
        m_PlayerDoomMode.OnActiveChanged += OnDoomModeChanged;
        GamePause.OnPausedChanged += OnPausedChanged;
    }

    private void OnDisable()
    {
        m_PlayerDoomMode.OnActiveChanged -= OnDoomModeChanged;
        GamePause.OnPausedChanged -= OnPausedChanged;
    }

    private void OnPausedChanged()
    {
        float factor = GamePause.IsMenuOpen ? m_MenuVolume : 1f;
        m_NormalMusic.volume = m_NormalVolume * factor;
        m_DoomMusic.volume = m_DoomVolume * factor;
    }

    // Play continues a paused source where it was
    private void OnDoomModeChanged(bool active)
    {
        (active ? m_NormalMusic : m_DoomMusic).Pause();
        (active ? m_DoomMusic : m_NormalMusic).Play();
    }
}

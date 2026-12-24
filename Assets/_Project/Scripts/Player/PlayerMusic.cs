using UnityEngine;

public class PlayerMusic : MonoBehaviour
{
    [SerializeField] private AudioSource m_NormalMusic; // Plays on awake
    [SerializeField] private AudioSource m_DoomMusic;

    private PlayerDoomMode m_PlayerDoomMode;

    private void Awake()
    {
        m_PlayerDoomMode = GetComponentInParent<PlayerDoomMode>();
    }

    private void OnEnable()
    {
        m_PlayerDoomMode.OnActiveChanged += OnDoomModeChanged;
    }

    private void OnDisable()
    {
        m_PlayerDoomMode.OnActiveChanged -= OnDoomModeChanged;
    }

    // Play continues a paused source where it was
    private void OnDoomModeChanged(bool active)
    {
        (active ? m_NormalMusic : m_DoomMusic).Pause();
        (active ? m_DoomMusic : m_NormalMusic).Play();
    }
}

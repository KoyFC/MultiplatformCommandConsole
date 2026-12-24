using System;
using UnityEngine;

// The only one that writes Time.timeScale, so the pauses and the timescale command don't fight
public class GamePause : Singleton<GamePause>
{
    private bool m_IsConsoleOpen;
    private bool m_IsGameOver;
    private bool m_IsMenuOpen;
    private float m_TimeScale = 1f;

    public static bool IsPaused => Instance != null && (Instance.m_IsConsoleOpen || Instance.m_IsGameOver || Instance.m_IsMenuOpen);
    public static bool IsMenuOpen => Instance != null && Instance.m_IsMenuOpen;
    public static event Action OnPausedChanged;

    // The one used while the game isn't paused
    public float TimeScale
    {
        get => m_TimeScale;
        set
        {
            m_TimeScale = value;
            Refresh();
        }
    }

    private void OnEnable()
    {
        KommandConsole.OnOpenChanged += OnConsoleOpenChanged;
    }

    private void OnDisable()
    {
        KommandConsole.OnOpenChanged -= OnConsoleOpenChanged;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        Time.timeScale = 1f;
    }

    public void SetGameOver(bool isGameOver)
    {
        m_IsGameOver = isGameOver;
        Refresh();
    }

    public void SetMenuOpen(bool isMenuOpen)
    {
        m_IsMenuOpen = isMenuOpen;
        Refresh();
    }

    private void OnConsoleOpenChanged(bool open)
    {
        m_IsConsoleOpen = open;
        Refresh();
    }

    private void Refresh()
    {
        Time.timeScale = IsPaused ? 0f : m_TimeScale;
        OnPausedChanged?.Invoke();
    }
}

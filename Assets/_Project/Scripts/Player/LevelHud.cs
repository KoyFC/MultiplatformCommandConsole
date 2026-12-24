using TMPro;
using UnityEngine;

public class LevelHud : MonoBehaviour
{
    [SerializeField] private PlayerLevel m_PlayerLevel;
    [SerializeField] private TMP_Text m_LevelText;
    [SerializeField] private RectTransform m_XpFill;
    [SerializeField] private TMP_Text m_ModeText;

    private EnemySpawner m_Spawner;

    private void OnEnable()
    {
        m_PlayerLevel.OnChanged += RefreshLevel;
        RefreshLevel();
    }

    // Not in OnEnable, the spawner may not be registered yet
    private void Start()
    {
        m_Spawner = EnemySpawner.Instance;
        if (m_Spawner == null)
        {
            m_ModeText.text = string.Empty;
            return;
        }

        m_Spawner.OnModeChanged += RefreshMode;
        RefreshMode();
    }

    private void OnDisable()
    {
        m_PlayerLevel.OnChanged -= RefreshLevel;
    }

    private void OnDestroy()
    {
        if (m_Spawner != null) m_Spawner.OnModeChanged -= RefreshMode;
    }

    private void RefreshLevel()
    {
        m_LevelText.text = $"LEVEL {m_PlayerLevel.Level}";

        float progress = m_PlayerLevel.Level >= PlayerLevel.MAX_LEVEL ? 1f : (float)m_PlayerLevel.Xp / m_PlayerLevel.XpToNextLevel;
        m_XpFill.anchorMax = new Vector2(progress, 1f);
    }

    private void RefreshMode()
    {
        m_ModeText.text = m_Spawner.Mode == SpawnMode.Rounds ? $"ROUND {m_Spawner.Round}" : "INFINITE";
    }
}

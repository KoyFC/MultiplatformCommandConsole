using System.Collections;
using TMPro;
using UnityEngine;

public class RoundBanner : MonoBehaviour
{
    [SerializeField] private TMP_Text m_Text;
    [SerializeField] private float m_Duration = 1.5f;
    [SerializeField] private float m_FadeDuration = 0.5f;

    private EnemySpawner m_Spawner;

    // Not in OnEnable, the spawner may not be registered yet
    private void Start()
    {
        m_Text.alpha = 0f;
        m_Spawner = EnemySpawner.Instance;
        if (m_Spawner == null) return;

        m_Spawner.OnModeChanged += Show;
        Show();
    }

    private void OnDestroy()
    {
        if (m_Spawner != null) m_Spawner.OnModeChanged -= Show;
    }

    private void Show()
    {
        StopAllCoroutines();
        m_Text.alpha = 0f;
        if (m_Spawner.Mode == SpawnMode.Rounds) StartCoroutine(ShowRound());
    }

    private IEnumerator ShowRound()
    {
        m_Text.text = $"ROUND {m_Spawner.Round}";
        m_Text.alpha = 1f;
        yield return new WaitForSeconds(m_Duration);

        while (m_Text.alpha > 0f)
        {
            m_Text.alpha -= Time.deltaTime / m_FadeDuration;
            yield return null;
        }
    }
}

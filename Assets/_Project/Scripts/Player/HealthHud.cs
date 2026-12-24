using TMPro;
using UnityEngine;

public class HealthHud : MonoBehaviour
{
    [SerializeField] private PlayerHealth m_PlayerHealth;
    [SerializeField] private PlayerDoomMode m_PlayerDoomMode;
    [SerializeField] private CanvasGroup m_CanvasGroup;
    [SerializeField] private TMP_Text m_Text;

    private void OnEnable()
    {
        m_PlayerHealth.OnHealthChanged += RefreshHealth;
        m_PlayerDoomMode.OnActiveChanged += RefreshVisibility;
        RefreshHealth();
        RefreshVisibility(m_PlayerDoomMode.IsActive);
    }

    // PlayerHealth may not have been awake in OnEnable
    private void Start()
    {
        RefreshHealth();
    }

    private void OnDisable()
    {
        m_PlayerHealth.OnHealthChanged -= RefreshHealth;
        m_PlayerDoomMode.OnActiveChanged -= RefreshVisibility;
    }

    private void RefreshHealth()
    {
        m_Text.text = m_PlayerHealth.Health.ToString();
    }

    // The Doom HUD already shows it
    private void RefreshVisibility(bool isDoom)
    {
        m_CanvasGroup.alpha = isDoom ? 0f : 1f;
    }
}

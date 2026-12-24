using TMPro;
using UnityEngine;

public class BoostHud : MonoBehaviour
{
    [SerializeField] private PlayerBoost m_PlayerBoost;
    [SerializeField] private TMP_Text m_Text;
    [SerializeField] private RectTransform m_Fill;

    private void OnEnable()
    {
        m_PlayerBoost.OnChargeChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        m_PlayerBoost.OnChargeChanged -= Refresh;
    }

    private void Refresh()
    {
        m_Text.text = m_PlayerBoost.Charge >= 1f ? "BOOST READY" : "BOOST";
        m_Fill.anchorMax = new Vector2(m_PlayerBoost.Charge, 1f);
    }
}

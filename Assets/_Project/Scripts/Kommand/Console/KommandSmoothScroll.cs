using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The mouse wheel pushes the ScrollRect with its inertia instead of jumping
[RequireComponent(typeof(ScrollRect))]
public sealed class KommandSmoothScroll : MonoBehaviour, IScrollHandler
{
    [SerializeField] private float m_Sensitivity = 40f; // Pixels per wheel step

    private ScrollRect m_ScrollRect;

    private void Awake()
    {
        m_ScrollRect = GetComponent<ScrollRect>();
        m_ScrollRect.scrollSensitivity = 0f;
        m_ScrollRect.inertia = true;
    }

    public void OnScroll(PointerEventData eventData)
    {
        // The inertia moves velocity / -ln(decelerationRate) pixels in total
        float push = eventData.scrollDelta.y * m_Sensitivity * Mathf.Log(m_ScrollRect.decelerationRate);
        float velocity = m_ScrollRect.velocity.y * push > 0f ? m_ScrollRect.velocity.y : 0f; // Changing direction stops it first

        m_ScrollRect.velocity = new Vector2(0f, velocity + push);
    }
}

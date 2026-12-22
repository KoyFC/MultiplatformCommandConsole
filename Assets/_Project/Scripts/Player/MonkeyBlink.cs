using System.Collections;
using UnityEngine;

public class MonkeyBlink : MonoBehaviour
{
    private const float CLOSED_OFFSET = 0.08f;

    [SerializeField] private Transform m_Eyelids;
    [SerializeField] private Vector2 m_Interval = new(2f, 5f);
    [SerializeField] private float m_Duration = 0.12f;

    private Vector3 m_OpenPosition;

    private void Awake() => m_OpenPosition = m_Eyelids.localPosition;

    private void OnEnable() => StartCoroutine(Blink());

    private void OnDisable() => m_Eyelids.localPosition = m_OpenPosition;

    private IEnumerator Blink()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(m_Interval.x, m_Interval.y));
            m_Eyelids.localPosition = m_OpenPosition + Vector3.forward * CLOSED_OFFSET;
            yield return new WaitForSeconds(m_Duration);
            m_Eyelids.localPosition = m_OpenPosition;
        }
    }
}
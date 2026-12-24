using System.Collections;
using UnityEngine;

public class LevelUpEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem m_Particles; // Its children play with it
    [SerializeField, Min(0f)] private float m_MinEnemyDistance = 6f;
    [SerializeField] private LayerMask m_EnemyLayers;

    private readonly Collider[] m_Hits = new Collider[256];

    private PlayerLevel m_PlayerLevel;

    private void Awake()
    {
        m_PlayerLevel = GetComponentInParent<PlayerLevel>();
    }

    private void OnEnable()
    {
        m_PlayerLevel.OnLevelUp += OnLevelUp;
    }

    private void OnDisable()
    {
        m_PlayerLevel.OnLevelUp -= OnLevelUp;
        StopAllCoroutines();
    }

    private void OnLevelUp()
    {
        // Several levels at once play a single effect
        StopAllCoroutines();
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
        // The balloon that gave the level is still popping, its children come out after this event
        yield return new WaitForFixedUpdate();

        m_Particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        m_Particles.Play();

        int count = Physics.OverlapSphereNonAlloc(transform.position, m_MinEnemyDistance, m_Hits, m_EnemyLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Rigidbody body = m_Hits[i].attachedRigidbody;
            if (body != null && body.TryGetComponent(out EnemyChase enemy))
                enemy.PushAway(transform.position, m_MinEnemyDistance);
        }
    }
}

using System.Collections;
using UnityEngine;

public class LevelUpEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem m_Particles; // Its children play with it
    [SerializeField, Min(0f)] private float m_MinEnemyDistance = 6f;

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

        EnemyChase.PushAllAway(transform.position, m_MinEnemyDistance);
    }
}

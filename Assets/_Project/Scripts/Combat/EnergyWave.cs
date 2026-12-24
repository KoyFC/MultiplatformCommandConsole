using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnergyWave : MonoBehaviour
{
    private const float GROW_TIME = 0.08f;
    private const float START_SIZE = 0.1f;
    private const float FADE_DISTANCE = 3.5f; // The end of the range, where it still hits

    private static readonly int BASE_COLOR_ID = Shader.PropertyToID("_BaseColor");

    [SerializeField] private LayerMask m_EnemyLayers;
    [SerializeField] private float m_Speed = 14f;
    [SerializeField] private float m_Range = 7f;
    [SerializeField] private float m_Radius = 0.5f;
    [Header("Only visual, the hits stay on the path of the wave")]
    [SerializeField] private Transform m_Visuals;
    [SerializeField] private Renderer[] m_Renderers;
    [SerializeField] private ParticleSystem m_Trail;
    [Tooltip("Where the right palm is seen, mirrored for the left one.")]
    [SerializeField] private Vector3 m_PalmOffset;
    [SerializeField, Min(0.1f)] private float m_MergeDistance = 1.75f;

    private readonly Collider[] m_Overlaps = new Collider[32];
    private readonly HashSet<IDamageable> m_Hits = new HashSet<IDamageable>();

    private MaterialPropertyBlock m_PropertyBlock;
    private Rigidbody m_Rigidbody;
    private float m_HalfHeight;
    private float m_Distance;
    private float m_MaxDistance;
    private int m_Damage;
    private Vector3 m_StartOffset;
    private float m_LaunchTime;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_PropertyBlock = new MaterialPropertyBlock();
    }

    public void Launch(int damage, float rangeMultiplier, float halfHeight, bool isRightHand)
    {
        m_Damage = damage;
        m_HalfHeight = halfHeight;
        m_Distance = 0f;
        m_MaxDistance = m_Range * rangeMultiplier;
        m_Hits.Clear();

        m_StartOffset = m_PalmOffset;
        if (!isRightHand) m_StartOffset.x = -m_StartOffset.x;
        m_LaunchTime = Time.time;
        MoveVisuals();
        Fade();
        // The pool keeps what the trail left the last time
        m_Trail.Clear();
        m_Trail.Play();
    }

    private void Update()
    {
        MoveVisuals();
        Fade();
    }

    // Born small in the palm, then it joins the path that hits
    private void MoveVisuals()
    {
        float age = Time.time - m_LaunchTime;
        float merge = Mathf.SmoothStep(0f, 1f, age * m_Speed / m_MergeDistance);
        m_Visuals.localPosition = m_StartOffset * (1f - merge);
        m_Visuals.localScale = Vector3.one * Mathf.Lerp(START_SIZE, 1f, age / GROW_TIME);
    }

    private void Fade()
    {
        float distanceLeft = m_MaxDistance - (Time.time - m_LaunchTime) * m_Speed;
        float alpha = Mathf.Clamp01(distanceLeft / FADE_DISTANCE);
        foreach (Renderer visual in m_Renderers)
        {
            Color color = visual.sharedMaterial.GetColor(BASE_COLOR_ID);
            color.a *= alpha;
            m_PropertyBlock.SetColor(BASE_COLOR_ID, color);
            visual.SetPropertyBlock(m_PropertyBlock);
        }

        // What it already left dies out on its own
        if (alpha < 1f && m_Trail.isEmitting) m_Trail.Stop();
    }

    private void FixedUpdate()
    {
        HitEnemies();
        if (m_Distance >= m_MaxDistance)
        {
            PrefabPool.Release(this);
            return;
        }

        float step = m_Speed * Time.fixedDeltaTime;
        m_Distance += step;
        m_Rigidbody.MovePosition(m_Rigidbody.position + transform.forward * step);
    }

    // As tall as the player, the view can't tilt to aim at the enemies that float
    private void HitEnemies()
    {
        Vector3 offset = Vector3.up * Mathf.Max(0f, m_HalfHeight - m_Radius);
        Vector3 position = m_Rigidbody.position;
        int count = Physics.OverlapCapsuleNonAlloc(position - offset, position + offset, m_Radius, m_Overlaps, m_EnemyLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            // Once each, or it would pop a layer per physics step
            IDamageable target = m_Overlaps[i].GetComponentInParent<IDamageable>();
            if (target != null && m_Hits.Add(target)) target.TakeDamage(m_Damage);
        }
    }
}

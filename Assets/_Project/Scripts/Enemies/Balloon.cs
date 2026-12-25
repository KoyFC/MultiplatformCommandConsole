using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyChase), typeof(AmmoDrop))]
public class Balloon : MonoBehaviour, IDamageable
{
    private const float MIN_HIT_DISTANCE = 1.2f;

    [SerializeField] private BalloonTypeSO m_Type;
    [SerializeField] private MeshRenderer m_Body;
    [SerializeField] private float m_ReleaseRadius = 1.2f;
    [Tooltip("The right one, facing out of the surface. Only the blimps have a face.")]
    [SerializeField] private Transform m_Cheek;

    private static readonly List<Balloon> s_Active = new List<Balloon>();

    private EnemyChase m_EnemyChase;
    private AmmoDrop m_AmmoDrop;
    private Collider m_Collider;
    private int m_Health;
    private int m_LastPopFrame = -1;

    public BalloonTypeSO Type => m_Type;
    public Bounds BodyBounds => m_Body.bounds;
    public Collider Collider => m_Collider;
    public Transform Cheek => m_Cheek;
    public BalloonReaction Reaction { get; set; } // Kept by the children that take over this object
    public float NextSweatTime { get; set; }
    public static IReadOnlyList<Balloon> Active => s_Active;
    public static event Action<BalloonTypeSO> OnPopped;

    private void Awake()
    {
        m_EnemyChase = GetComponent<EnemyChase>();
        m_AmmoDrop = GetComponent<AmmoDrop>();
        m_Collider = GetComponent<Collider>();
        SetType(m_Type);
    }

    private void OnEnable()
    {
        s_Active.Add(this);
    }

    private void OnDisable()
    {
        s_Active.Remove(this);
        Reaction = BalloonReaction.None; // A reused one reacts again
    }

    // Shows the color in the editor too
    private void OnValidate()
    {
        if (m_Type != null && m_Body != null) ApplyColor();
    }

    public void SetType(BalloonTypeSO type)
    {
        m_Type = type;
        name = type.name;
        m_Health = type.Health;
        // Only the blimps get tougher, the other balloons stay at one hit per layer
        if (type.IsBlimp && EnemySpawner.Instance != null)
            m_Health = Mathf.CeilToInt(type.Health * EnemySpawner.Instance.HealthMultiplier);
        m_EnemyChase.SetStats(type.Speed, type.Damage, type.JumpDistance);
        ApplyColor();
    }

    public void TakeDamage(int amount)
    {
        // Two hits in the same physics step would pop it twice
        if (m_Health <= 0) return;

        m_Health -= amount;
        if (m_Health <= 0)
        {
            Pop(-m_Health);
        }
        else if (amount > 0) // A layer that pops with no damage left over doesn't hit the next one
        {
            ImpactAudio.Play(ImpactSound.BlimpHit);
            ImpactEffects.PlayHit(m_Collider, GetHitPoint());
        }
    }

    // The damage left over goes on to the children, so a strong hit pops several layers. The blimps absorb it
    private void Pop(int extraDamage)
    {
        ImpactAudio.Play(ImpactSound.Pop);
        PlayPopEffect();
        if (m_Type.IsBlimp) extraDamage = 0;

        OnPopped?.Invoke(m_Type); // Before SetType changes it
        List<BalloonTypeSO> children = GetChildren();
        if (children.Count == 0) m_AmmoDrop.TryDrop();

        // A child with the same prefab takes over this object instead of replacing it
        BalloonTypeSO successor = children.Find(child => child.Prefab == m_Type.Prefab);
        if (successor != null) children.Remove(successor);

        for (int i = 0; i < children.Count; i++)
        {
            Vector3 offset = Quaternion.Euler(0f, 360f / children.Count * i, 0f) * Vector3.forward * m_ReleaseRadius;
            children[i].Spawn(transform.position + offset).TakeDamage(extraDamage);
        }

        if (successor == null)
        {
            // After the children, or one of them could reuse this object while it still pops
            PrefabPool.Release(this);
            return;
        }

        SetType(successor);
        TakeDamage(extraDamage);
    }

    // Once per frame, a strong hit pops several layers of the same balloon at once
    private void PlayPopEffect()
    {
        if (m_LastPopFrame == Time.frameCount) return;

        m_LastPopFrame = Time.frameCount;
        Bounds bounds = m_Body.bounds;
        ImpactEffects.PlayPop(bounds.center, (bounds.extents.x + bounds.extents.y + bounds.extents.z) / 3f);
    }

    // The collider of a big blimp can reach into the player, and the hit would show on the player
    private Vector3 GetHitPoint()
    {
        Vector3 player = m_EnemyChase.PlayerPosition;
        Vector3 point = m_Collider.ClosestPoint(player);
        if (Vector3.Distance(player, point) >= MIN_HIT_DISTANCE) return point;

        return Vector3.MoveTowards(player, m_Body.bounds.center, MIN_HIT_DISTANCE);
    }

    private List<BalloonTypeSO> GetChildren()
    {
        List<BalloonTypeSO> children = new List<BalloonTypeSO>();
        foreach (BalloonTypeSO.Child child in m_Type.Children)
        {
            for (int i = 0; i < child.Count; i++)
                children.Add(child.Type);
        }

        return children;
    }

    // One number per renderer that the shader unpacks, so all of them share a material and the SRP Batcher still works
    private void ApplyColor()
    {
        Color32 color = m_Type.Color;
        m_Body.SetShaderUserValue(color.r | (uint)color.g << 8 | (uint)color.b << 16 | 0xFF000000);
    }
}

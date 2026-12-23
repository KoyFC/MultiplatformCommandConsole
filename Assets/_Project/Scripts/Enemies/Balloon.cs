using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyChase), typeof(AmmoDrop))]
public class Balloon : MonoBehaviour, IDamageable
{
    [SerializeField] private BalloonTypeSO m_Type;
    [SerializeField] private MeshRenderer m_Body;
    [SerializeField] private float m_ReleaseRadius = 1.2f;

    private EnemyChase m_EnemyChase;
    private AmmoDrop m_AmmoDrop;
    private int m_Health;

    public BalloonTypeSO Type => m_Type;

    private void Awake()
    {
        m_EnemyChase = GetComponent<EnemyChase>();
        m_AmmoDrop = GetComponent<AmmoDrop>();
        SetType(m_Type);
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
        m_EnemyChase.SetStats(type.Speed, type.Damage);
        ApplyColor();
    }

    public void TakeDamage(int amount)
    {
        // Destroy waits until the end of the frame, and a second hit would pop it again
        if (m_Health <= 0) return;

        m_Health -= amount;
        if (m_Health <= 0) Pop(-m_Health);
    }

    // The damage left over goes on to the children, so a strong hit pops several layers
    private void Pop(int extraDamage)
    {
        List<BalloonTypeSO> children = GetChildren();

        // A child with the same prefab takes over this object instead of replacing it
        BalloonTypeSO successor = children.Find(child => child.Prefab == m_Type.Prefab);
        if (successor != null)
        {
            children.Remove(successor);
        }
        else
        {
            if (children.Count == 0) m_AmmoDrop.TryDrop();

            // Its collider would push the children away
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        for (int i = 0; i < children.Count; i++)
        {
            Vector3 offset = Quaternion.Euler(0f, 360f / children.Count * i, 0f) * Vector3.forward * m_ReleaseRadius;
            children[i].Spawn(transform.position + offset).TakeDamage(extraDamage);
        }

        if (successor == null) return;
        SetType(successor);
        TakeDamage(extraDamage);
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
